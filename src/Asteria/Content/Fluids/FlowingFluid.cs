using Asteria.Content.Blocks;
using BuiltInBlocks = Asteria.Content.Blocks.Blocks;
using Asteria.Content.Blocks.StateProperties;
using Asteria.Core;
using Asteria.Core.Shapes;
using Asteria.World;
using Asteria.World.LevelGen;
using Asteria.World.Ticks;

namespace Asteria.Content.Fluids;

/// <summary>
/// Shared fluid-state model, source regeneration and slope-aware spreading for liquid fluids.
/// </summary>
public abstract class FlowingFluid : Fluid, IFluidTickHandler
{
    private const int MAX_SLOPE_DISTANCE = 1000;

    public static readonly BooleanProperty FALLING = BlockStateProperties.FALLING;
    public static readonly IntegerProperty LEVEL = BlockStateProperties.LEVEL_FLOWING;

    protected FlowingFluid()
    {
        RegisterDefaultState(DefaultFluidState.SetValue(FALLING, false));
    }

    protected override void CreateFluidStateDefinition(StateDefinitionBuilder<Fluid, FluidState> builder) =>
        builder.Add(FALLING);

    public abstract Fluid GetFlowing();

    public abstract Fluid GetSource();

    public abstract int GetDropOff(BlockGetter level);

    public abstract int GetSlopeFindDistance(BlockGetter level);

    public abstract BlockState CreateLegacyBlock(FluidState state);

    protected virtual bool CanConvertToSource(BlockGetter level) => false;

    protected virtual BlockState? GetReactionState(
        BlockGetter level,
        BlockPos targetPosition,
        BlockState targetBlock,
        FluidState targetFluid,
        Direction direction) => null;

    public FluidState GetFlowing(int amount, bool falling)
    {
        if (amount is < 1 or > FluidState.AmountFull)
            throw new ArgumentOutOfRangeException(nameof(amount), amount, "Flowing fluid amount must be between one and eight.");

        return GetFlowing().DefaultFluidState
            .SetValue(LEVEL, amount)
            .SetValue(FALLING, falling);
    }

    public FluidState GetSource(bool falling = false) =>
        GetSource().DefaultFluidState.SetValue(FALLING, falling);

    public override bool IsSame(Fluid other)
    {
        ArgumentNullException.ThrowIfNull(other);
        return ReferenceEquals(other, GetFlowing()) || ReferenceEquals(other, GetSource());
    }

    public override float GetHeight(FluidState state, BlockGetter level, BlockPos position)
    {
        FluidState above = level.GetFluidState(position.Above());
        return above.Fluid.IsSame(this) ? 1.0f : GetOwnHeight(state);
    }

    public override float GetOwnHeight(FluidState state) =>
        GetAmount(state) / 9.0f;

    public override VoxelShape GetShape(FluidState state, BlockGetter level, BlockPos position)
    {
        float height = GetHeight(state, level, position);
        return height >= 1.0f
            ? Shapes.Block()
            : Shapes.Box(0.0, 0.0, 0.0, 1.0, height, 1.0);
    }

    public override Vec3 GetFlow(BlockGetter level, BlockPos position, FluidState fluidState)
    {
        ArgumentNullException.ThrowIfNull(level);
        ArgumentNullException.ThrowIfNull(position);
        ArgumentNullException.ThrowIfNull(fluidState);

        double flowX = 0.0;
        double flowZ = 0.0;
        foreach (Direction direction in Direction.Plane.HORIZONTAL.GetDirections())
        {
            BlockPos neighbourPosition = position.Relative(direction);
            FluidState neighbourFluid = level.GetFluidState(neighbourPosition);
            if (!AffectsFlow(neighbourFluid))
                continue;

            float neighbourHeight = neighbourFluid.GetOwnHeight();
            float distance = 0.0f;
            if (neighbourHeight == 0.0f)
            {
                if (!level.GetBlockState(neighbourPosition).Is(BlockTags.BlocksFluidFlow))
                {
                    FluidState belowNeighbour = level.GetFluidState(neighbourPosition.Below());
                    if (AffectsFlow(belowNeighbour))
                    {
                        neighbourHeight = belowNeighbour.GetOwnHeight();
                        if (neighbourHeight > 0.0f)
                        {
                            distance = fluidState.GetOwnHeight() -
                                (neighbourHeight - 0.8888889f);
                        }
                    }
                }
            }
            else
            {
                distance = fluidState.GetOwnHeight() - neighbourHeight;
            }

            if (distance != 0.0f)
            {
                flowX += direction.GetStepX() * distance;
                flowZ += direction.GetStepZ() * distance;
            }
        }

        Vec3 flow = new(flowX, 0.0, flowZ);
        if (fluidState.GetValue(FALLING))
        {
            foreach (Direction direction in Direction.Plane.HORIZONTAL.GetDirections())
            {
                BlockPos neighbourPosition = position.Relative(direction);
                if (IsSolidFace(level, neighbourPosition, direction) ||
                    IsSolidFace(level, neighbourPosition.Above(), direction))
                {
                    flow = flow.Normalize().Add(0.0, -6.0, 0.0);
                    break;
                }
            }
        }

        return flow.Normalize();
    }

    private bool AffectsFlow(FluidState fluidState) =>
        fluidState.IsEmpty() || fluidState.Fluid.IsSame(this);

    private bool IsSolidFace(BlockGetter level, BlockPos position, Direction direction)
    {
        BlockState state = level.GetBlockState(position);
        FluidState fluidState = level.GetFluidState(position);
        if (fluidState.Fluid.IsSame(this))
            return false;
        if (ReferenceEquals(direction, Direction.UP))
            return true;
        if (state.Block is IceBlock)
            return false;

        return state.IsFaceSturdy(level, position, direction);
    }

    public static int GetLegacyLevel(FluidState state) =>
        state.IsSource()
            ? 0
            : 8 - Math.Min(state.GetAmount(), 8) + (state.GetValue(FALLING) ? 8 : 0);

    public bool ExecuteScheduledTick(WorldGenLevel level, BlockPos position)
    {
        ArgumentNullException.ThrowIfNull(level);
        ArgumentNullException.ThrowIfNull(position);

        BlockState blockState = level.GetBlockState(position);
        FluidState fluidState = blockState.GetFluidState();
        if (fluidState.IsEmpty() || !fluidState.Fluid.IsSame(this))
            return false;

        bool changed = false;
        if (!fluidState.IsSource())
        {
            FluidState updatedFluid = GetNewLiquid(level, position, blockState);
            if (updatedFluid.IsEmpty())
                return level.SetBlock(position, BuiltInBlocks.AIR.DefaultState, updateFlags: 3);

            if (!ReferenceEquals(updatedFluid, fluidState))
            {
                if (!level.SetBlock(position, CreateLegacyBlock(updatedFluid), updateFlags: 3))
                    return false;

                fluidState = updatedFluid;
                level.ScheduleFluidTick(
                    position,
                    fluidState.Fluid,
                    fluidState.Fluid.GetTickDelay(level));
                changed = true;
            }
        }

        BlockPos belowPosition = position.Below();
        BlockState belowState = level.GetBlockState(belowPosition);
        FluidState belowFluid = belowState.GetFluidState();
        BlockState? reactionState = GetReactionState(
            level,
            belowPosition,
            belowState,
            belowFluid,
            Direction.DOWN);
        if (reactionState is not null)
            return level.SetBlock(belowPosition, reactionState, updateFlags: 3);

        if (CanMaybePassThrough(
                level,
                position,
                blockState,
                Direction.DOWN,
                belowPosition,
                belowState,
                belowFluid))
        {
            FluidState newBelowFluid = GetNewLiquid(level, belowPosition, belowState);
            if (CanSpreadInto(level, belowPosition, belowState, belowFluid, newBelowFluid.Fluid, Direction.DOWN) &&
                PlaceFlowing(level, belowPosition, newBelowFluid, Direction.DOWN))
            {
                if (SourceNeighbourCount(level, position, blockState) >= 3)
                    changed |= SpreadToSides(level, position, blockState, fluidState);

                return true;
            }
        }

        if (fluidState.IsSource() ||
            !IsWaterHole(level, position, blockState, belowPosition, belowState))
        {
            changed |= SpreadToSides(level, position, blockState, fluidState);
        }

        return changed;
    }

    private FluidState GetNewLiquid(WorldGenLevel level, BlockPos position, BlockState blockState)
    {
        int highestAmount = 0;
        int sourceNeighbours = 0;
        foreach (Direction direction in Direction.Plane.HORIZONTAL.GetDirections())
        {
            BlockPos neighbourPosition = position.Relative(direction);
            BlockState neighbourBlock = level.GetBlockState(neighbourPosition);
            FluidState neighbourFluid = neighbourBlock.GetFluidState();
            if (!neighbourFluid.IsEmpty() &&
                neighbourFluid.Fluid.IsSame(this) &&
                CanPassThroughWall(
                    level,
                    position,
                    blockState,
                    direction,
                    neighbourPosition,
                    neighbourBlock))
            {
                if (neighbourFluid.IsSource())
                    sourceNeighbours++;

                highestAmount = Math.Max(highestAmount, neighbourFluid.GetAmount());
            }
        }

        if (sourceNeighbours >= 2 && CanConvertToSource(level))
        {
            BlockPos belowPosition = position.Below();
            BlockState belowState = level.GetBlockState(belowPosition);
            FluidState belowFluid = belowState.GetFluidState();
            if (belowState.IsSolid || IsSourceBlockOfThisType(belowFluid))
                return GetSource().DefaultFluidState;
        }

        BlockPos abovePosition = position.Above();
        BlockState aboveBlock = level.GetBlockState(abovePosition);
        FluidState aboveFluid = aboveBlock.GetFluidState();
        if (!aboveFluid.IsEmpty() &&
            aboveFluid.Fluid.IsSame(this) &&
            CanPassThroughWall(
                level,
                position,
                blockState,
                Direction.UP,
                abovePosition,
                aboveBlock))
        {
            return GetFlowing(FluidState.AmountFull, falling: true);
        }

        int amount = highestAmount - GetDropOff(level);
        return amount <= 0
            ? Fluids.EMPTY.DefaultFluidState
            : GetFlowing(amount, falling: false);
    }

    private bool SpreadToSides(
        WorldGenLevel level,
        BlockPos position,
        BlockState blockState,
        FluidState fluidState)
    {
        int horizontalAmount = fluidState.GetValue(FALLING)
            ? 7
            : fluidState.GetAmount() - GetDropOff(level);
        if (horizontalAmount <= 0)
            return false;

        IReadOnlyDictionary<Direction, FluidState> spread = GetSpread(
            level,
            position,
            blockState);
        bool changed = false;
        foreach ((Direction direction, FluidState newFluid) in spread)
        {
            BlockPos neighbourPosition = position.Relative(direction);
            BlockState neighbourState = level.GetBlockState(neighbourPosition);
            FluidState neighbourFluid = neighbourState.GetFluidState();
            changed |= PlaceFlowing(level, neighbourPosition, neighbourState, neighbourFluid, newFluid, direction);
        }

        return changed;
    }

    private IReadOnlyDictionary<Direction, FluidState> GetSpread(
        WorldGenLevel level,
        BlockPos position,
        BlockState blockState)
    {
        int lowestDistance = MAX_SLOPE_DISTANCE;
        var spread = new Dictionary<Direction, FluidState>();

        foreach (Direction direction in Direction.Plane.HORIZONTAL.GetDirections())
        {
            BlockPos neighbourPosition = position.Relative(direction);
            BlockState neighbourState = level.GetBlockState(neighbourPosition);
            FluidState neighbourFluid = neighbourState.GetFluidState();
            if (!CanMaybePassThrough(
                    level,
                    position,
                    blockState,
                    direction,
                    neighbourPosition,
                    neighbourState,
                    neighbourFluid))
            {
                continue;
            }

            FluidState newFluid = GetNewLiquid(level, neighbourPosition, neighbourState);
            if (newFluid.IsEmpty() ||
                !CanSpreadInto(level, neighbourPosition, neighbourState, neighbourFluid, newFluid.Fluid, direction))
            {
                continue;
            }

            if (neighbourFluid.Fluid.IsSame(this) &&
                !neighbourFluid.IsSource() &&
                newFluid.GetAmount() <= neighbourFluid.GetAmount())
            {
                continue;
            }

            int distance = IsWaterHole(
                level,
                neighbourPosition,
                neighbourState,
                neighbourPosition.Below(),
                level.GetBlockState(neighbourPosition.Below()))
                ? 0
                : GetSlopeDistance(level, neighbourPosition, 1, direction.GetOpposite());

            if (distance < lowestDistance)
                spread.Clear();

            if (distance <= lowestDistance)
            {
                spread[direction] = newFluid;
                lowestDistance = distance;
            }
        }

        return spread;
    }

    private int GetSlopeDistance(
        WorldGenLevel level,
        BlockPos position,
        int pass,
        Direction from)
    {
        int maxDistance = GetSlopeFindDistance(level);
        int lowest = MAX_SLOPE_DISTANCE;
        BlockState blockState = level.GetBlockState(position);
        foreach (Direction direction in Direction.Plane.HORIZONTAL.GetDirections())
        {
            if (ReferenceEquals(direction, from))
                continue;

            BlockPos neighbourPosition = position.Relative(direction);
            BlockState neighbourState = level.GetBlockState(neighbourPosition);
            FluidState neighbourFluid = neighbourState.GetFluidState();
            if (!CanMaybePassThrough(
                    level,
                    position,
                    blockState,
                    direction,
                    neighbourPosition,
                    neighbourState,
                    neighbourFluid))
            {
                continue;
            }

            BlockPos belowPosition = neighbourPosition.Below();
            BlockState belowState = level.GetBlockState(belowPosition);
            if (IsWaterHole(level, neighbourPosition, neighbourState, belowPosition, belowState))
                return pass;

            if (pass < maxDistance)
            {
                int distance = GetSlopeDistance(
                    level,
                    neighbourPosition,
                    pass + 1,
                    direction.GetOpposite());
                lowest = Math.Min(lowest, distance);
            }
        }

        return lowest;
    }

    private bool IsWaterHole(
        WorldGenLevel level,
        BlockPos position,
        BlockState blockState,
        BlockPos belowPosition,
        BlockState belowState)
    {
        if (!CanPassThroughWall(
                level,
                position,
                blockState,
                Direction.DOWN,
                belowPosition,
                belowState))
        {
            return false;
        }

        FluidState belowFluid = belowState.GetFluidState();
        return belowFluid.Fluid.IsSame(this) ||
               CanSpreadInto(
                   level,
                   belowPosition,
                   belowState,
                   belowFluid,
                   this,
                   Direction.DOWN);
    }

    private bool CanMaybePassThrough(
        WorldGenLevel level,
        BlockPos sourcePosition,
        BlockState sourceState,
        Direction direction,
        BlockPos targetPosition,
        BlockState targetState,
        FluidState targetFluid) =>
        !IsSourceBlockOfThisType(targetFluid) &&
        CanSpreadInto(level, targetPosition, targetState, targetFluid, this, direction) &&
        CanPassThroughWall(
            level,
            sourcePosition,
            sourceState,
            direction,
            targetPosition,
            targetState);

    private bool CanSpreadInto(
        WorldGenLevel level,
        BlockPos position,
        BlockState blockState,
        FluidState existingFluid,
        Fluid newFluid,
        Direction direction)
    {
        if (!level.EnsureCanWrite(position))
            return false;

        if (blockState.Block.HasFluidContainer(blockState))
            return blockState.Block.CanPlaceLiquid(level, position, blockState, newFluid);

        if (!existingFluid.IsEmpty())
        {
            return existingFluid.Fluid.IsSame(this)
                ? !existingFluid.IsSource()
                : existingFluid.CanBeReplacedWith(
                    level,
                    position,
                    newFluid,
                    direction);
        }

        return blockState.IsAir || blockState.CanBeReplaced(newFluid);
    }

    private static bool CanPassThroughWall(
        BlockGetter level,
        BlockPos sourcePosition,
        BlockState sourceState,
        Direction direction,
        BlockPos targetPosition,
        BlockState targetState)
    {
        VoxelShape sourceShape = sourceState.GetCollisionShape(level, sourcePosition);
        VoxelShape targetShape = targetState.GetCollisionShape(level, targetPosition);
        if (ReferenceEquals(sourceShape, Shapes.Block()) ||
            ReferenceEquals(targetShape, Shapes.Block()))
        {
            return false;
        }

        if (sourceShape.IsEmpty() && targetShape.IsEmpty())
            return true;

        return !Shapes.MergedFaceOccludes(sourceShape, targetShape, direction);
    }

    private bool PlaceFlowing(
        WorldGenLevel level,
        BlockPos position,
        FluidState fluidState,
        Direction direction) =>
        PlaceFlowing(
            level,
            position,
            level.GetBlockState(position),
            level.GetFluidState(position),
            fluidState,
            direction);

    private bool PlaceFlowing(
        WorldGenLevel level,
        BlockPos position,
        BlockState blockState,
        FluidState existingFluid,
        FluidState newFluid,
        Direction direction)
    {
        if (!CanSpreadInto(level, position, blockState, existingFluid, newFluid.Fluid, direction))
            return false;

        BlockState placementState = blockState.Block.HasFluidContainer(blockState)
            ? blockState.Block.PlaceLiquid(level, position, blockState, newFluid)
            : CreateLegacyBlock(newFluid);
        if (!level.SetBlock(position, placementState, updateFlags: 3))
            return false;

        FluidState placedFluid = level.GetFluidState(position);
        if (!placedFluid.IsEmpty())
        {
            level.ScheduleFluidTick(
                position,
                placedFluid.Fluid,
                placedFluid.Fluid.GetTickDelay(level));
        }

        return true;
    }

    private int SourceNeighbourCount(WorldGenLevel level, BlockPos position, BlockState blockState)
    {
        int count = 0;
        foreach (Direction direction in Direction.Plane.HORIZONTAL.GetDirections())
        {
            BlockPos neighbourPosition = position.Relative(direction);
            BlockState neighbourState = level.GetBlockState(neighbourPosition);
            FluidState neighbourFluid = neighbourState.GetFluidState();
            if (IsSourceBlockOfThisType(neighbourFluid) &&
                CanPassThroughWall(
                    level,
                    position,
                    blockState,
                    direction,
                    neighbourPosition,
                    neighbourState))
            {
                count++;
            }
        }

        return count;
    }

    private bool IsSourceBlockOfThisType(FluidState state) =>
        !state.IsEmpty() && state.Fluid.IsSame(this) && state.IsSource();
}
