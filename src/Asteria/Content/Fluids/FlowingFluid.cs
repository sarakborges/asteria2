using Asteria.Content.Blocks;
using Asteria.Content.Blocks.StateProperties;
using Asteria.Core;
using Asteria.Core.Shapes;
using Asteria.World;
using Asteria.World.LevelGen;
using Asteria.World.Ticks;

namespace Asteria.Content.Fluids;

/// <summary>
/// Shared fluid-state model and legacy liquid-block conversion for source and flowing fluids.
/// </summary>
public abstract class FlowingFluid : Fluid, IFluidTickHandler
{
    public static readonly BooleanProperty FALLING = BlockStateProperties.FALLING;
    public static readonly IntegerProperty LEVEL = BlockStateProperties.LEVEL_FLOWING;

    protected FlowingFluid()
    {
    }

    protected override void CreateFluidStateDefinition(StateDefinitionBuilder<Fluid, FluidState> builder) =>
        builder.Add(FALLING);

    public abstract Fluid GetFlowing();

    public abstract Fluid GetSource();

    public abstract int GetDropOff(BlockGetter level);

    public abstract int GetSlopeFindDistance(BlockGetter level);

    public abstract BlockState CreateLegacyBlock(FluidState state);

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

    public static int GetLegacyLevel(FluidState state) =>
        state.IsSource()
            ? 0
            : 8 - Math.Min(state.GetAmount(), 8) + (state.GetValue(FALLING) ? 8 : 0);

    public bool ExecuteScheduledTick(WorldGenLevel level, BlockPos position)
    {
        ArgumentNullException.ThrowIfNull(level);
        ArgumentNullException.ThrowIfNull(position);

        BlockState currentBlock = level.GetBlockState(position);
        FluidState currentFluid = currentBlock.GetFluidState();
        if (currentFluid.IsEmpty() || !currentFluid.Fluid.IsSame(this))
            return false;

        BlockPos belowPosition = position.Below();
        BlockState belowBlock = level.GetBlockState(belowPosition);
        FluidState belowFluid = belowBlock.GetFluidState();

        if (CanSpreadInto(level, belowPosition, belowBlock, belowFluid))
            return PlaceFlowing(level, belowPosition, GetFlowing(FluidState.AmountFull, falling: true));

        bool changed = false;
        if (!currentFluid.IsSource())
        {
            int highestNeighbour = GetHighestNeighbourAmount(level, position);
            int nextAmount = highestNeighbour - GetDropOff(level);
            if (nextAmount <= 0)
                return level.SetBlock(position, Blocks.AIR.DefaultState, updateFlags: 3);

            if (nextAmount < currentFluid.GetAmount())
            {
                currentFluid = GetFlowing(nextAmount, falling: false);
                if (!level.SetBlock(position, CreateLegacyBlock(currentFluid), updateFlags: 3))
                    return false;
                changed = true;
            }
        }

        int horizontalAmount = currentFluid.GetAmount() - GetDropOff(level);
        if (horizontalAmount <= 0)
            return changed;

        foreach (Direction direction in Direction.Plane.HORIZONTAL.GetDirections())
        {
            BlockPos neighbourPosition = position.Relative(direction);
            BlockState neighbourBlock = level.GetBlockState(neighbourPosition);
            FluidState neighbourFluid = neighbourBlock.GetFluidState();
            if (CanSpreadInto(level, neighbourPosition, neighbourBlock, neighbourFluid))
            {
                changed |= PlaceFlowing(
                    level,
                    neighbourPosition,
                    GetFlowing(horizontalAmount, falling: false));
            }
        }

        return changed;
    }

    private int GetHighestNeighbourAmount(BlockGetter level, BlockPos position)
    {
        int highest = 0;
        foreach (Direction direction in Direction.Plane.HORIZONTAL.GetDirections())
        {
            FluidState neighbour = level.GetFluidState(position.Relative(direction));
            if (!neighbour.IsEmpty() && neighbour.Fluid.IsSame(this))
                highest = Math.Max(highest, neighbour.GetAmount());
        }

        return highest;
    }

    private bool CanSpreadInto(
        WorldGenLevel level,
        BlockPos position,
        BlockState blockState,
        FluidState fluidState)
    {
        if (!level.EnsureCanWrite(position) ||
            !fluidState.IsEmpty() ||
            !blockState.IsAir && !blockState.CanBeReplaced())
        {
            return false;
        }

        return true;
    }

    private bool PlaceFlowing(WorldGenLevel level, BlockPos position, FluidState fluidState)
    {
        if (!level.SetBlock(position, CreateLegacyBlock(fluidState), updateFlags: 3))
            return false;

        level.ScheduleFluidTick(position, fluidState.Fluid, fluidState.Fluid.GetTickDelay(level));
        return true;
    }
}
