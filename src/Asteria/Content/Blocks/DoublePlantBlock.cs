using Asteria.Content.Blocks.StateProperties;
using BuiltInFluids = Asteria.Content.Fluids.Fluids;
using Asteria.Core;
using Asteria.World;
using Asteria.World.LevelGen;

namespace Asteria.Content.Blocks;

/// <summary>
/// Generic two-block-tall vegetation placement and neighbour integrity.
/// Item drops and player interaction are intentionally excluded.
/// </summary>
public class DoublePlantBlock : VegetationBlock
{
    public static readonly EnumProperty<DoubleBlockHalf> HALF = BlockStateProperties.DOUBLE_BLOCK_HALF;

    public DoublePlantBlock(BlockProperties properties)
        : this(properties, createIntrusiveRegistryHolder: true)
    {
    }

    internal DoublePlantBlock(BlockProperties properties, bool createIntrusiveRegistryHolder)
        : base(properties, createIntrusiveRegistryHolder)
    {
        RegisterDefaultState(DefaultState.SetValue(HALF, DoubleBlockHalf.LOWER));
    }

    protected override void CreateBlockStateDefinition(StateDefinitionBuilder builder) =>
        builder.Add(HALF);

    public override bool CanSurvive(BlockState state, BlockGetter level, BlockPos position)
    {
        if (state.GetValue(HALF) != DoubleBlockHalf.UPPER)
            return base.CanSurvive(state, level, position);

        BlockState belowState = level.GetBlockState(position.Below());
        return ReferenceEquals(belowState.Block, this) &&
               belowState.GetValue(HALF) == DoubleBlockHalf.LOWER;
    }

    public override BlockState UpdateShape(
        BlockState state,
        WorldGenLevel level,
        BlockPos position,
        Direction directionToNeighbour,
        BlockState neighbourState)
    {
        BlockFluidTicks.ScheduleWaterTickIfNeeded(state, level, position);
        return UpdateShape(
            state,
            (BlockGetter)level,
            position,
            directionToNeighbour,
            neighbourState);
    }

    public override BlockState UpdateShape(
        BlockState state,
        BlockGetter level,
        BlockPos position,
        Direction directionToNeighbour,
        BlockState neighbourState)
    {
        DoubleBlockHalf half = state.GetValue(HALF);

        if (directionToNeighbour.GetAxis() == Direction.Axis.Y)
        {
            if (half == DoubleBlockHalf.LOWER && directionToNeighbour == Direction.UP)
            {
                return ReferenceEquals(neighbourState.Block, this) &&
                       neighbourState.GetValue(HALF) == DoubleBlockHalf.UPPER
                    ? state
                    : Blocks.AIR.DefaultState;
            }

            if (half == DoubleBlockHalf.UPPER && directionToNeighbour == Direction.DOWN)
            {
                return neighbourState.Block is DoublePlantBlock &&
                       neighbourState.GetValue(HALF) == DoubleBlockHalf.LOWER
                    ? state
                    : Blocks.AIR.DefaultState;
            }
        }

        return CanSurvive(state, level, position)
            ? state
            : Blocks.AIR.DefaultState;
    }

    public bool CanPlaceAt(BlockGetter level, BlockPos lowerPosition)
    {
        ArgumentNullException.ThrowIfNull(level);
        ArgumentNullException.ThrowIfNull(lowerPosition);

        int maxYExclusive = level.GetMinY() + level.GetHeight();
        if (lowerPosition.GetY() + 1 >= maxYExclusive)
            return false;

        return level.GetBlockState(lowerPosition).CanBeReplaced() &&
               level.GetBlockState(lowerPosition.Above()).CanBeReplaced() &&
               CanSurvive(DefaultState, level, lowerPosition);
    }

    public static bool PlaceAt(
        WorldGenLevel level,
        BlockState state,
        BlockPos lowerPosition,
        int updateFlags)
    {
        ArgumentNullException.ThrowIfNull(level);
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(lowerPosition);

        if (state.Block is not DoublePlantBlock doublePlant ||
            !doublePlant.CanPlaceAt(level, lowerPosition))
        {
            return false;
        }

        BlockPos upperPosition = lowerPosition.Above();
        if (!level.EnsureCanWrite(lowerPosition) || !level.EnsureCanWrite(upperPosition))
            return false;

        BlockState lowerState = CopyWaterloggedFrom(
            level,
            lowerPosition,
            state.SetValue(HALF, DoubleBlockHalf.LOWER));
        BlockState upperState = CopyWaterloggedFrom(
            level,
            upperPosition,
            state.SetValue(HALF, DoubleBlockHalf.UPPER));

        return level.SetBlock(lowerPosition, lowerState, updateFlags) &&
               level.SetBlock(upperPosition, upperState, updateFlags);
    }

    public static BlockState CopyWaterloggedFrom(
        BlockGetter level,
        BlockPos position,
        BlockState state)
    {
        if (!state.Definition.Properties.Contains(BlockStateProperties.WATERLOGGED))
            return state;

        return state.SetValue(
            BlockStateProperties.WATERLOGGED,
            level.GetFluidState(position).Fluid.IsSame(BuiltInFluids.WATER));
    }
}
