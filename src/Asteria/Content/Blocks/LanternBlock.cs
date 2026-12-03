using Asteria.Content.Blocks.StateProperties;
using Asteria.Content.Fluids;
using Asteria.Content.Materials;
using Asteria.Core;
using Asteria.Core.Shapes;
using Asteria.World;
using Asteria.World.Pathfinding;

namespace Asteria.Content.Blocks;

/// <summary>
/// Hanging or standing lantern behavior matching Minecraft Java 26.3.
/// </summary>
public class LanternBlock : Block
{
    public static readonly BooleanProperty HANGING = BlockStateProperties.HANGING;
    public static readonly BooleanProperty WATERLOGGED = BlockStateProperties.WATERLOGGED;

    private static readonly VoxelShape SHAPE_STANDING = Shapes.Or(
        Shapes.Box(4.0 / 16.0, 7.0 / 16.0, 4.0 / 16.0, 12.0 / 16.0, 9.0 / 16.0, 12.0 / 16.0),
        Shapes.Box(2.0 / 16.0, 0.0, 2.0 / 16.0, 14.0 / 16.0, 7.0 / 16.0, 14.0 / 16.0));

    private static readonly VoxelShape SHAPE_HANGING =
        SHAPE_STANDING.Move(0.0, 1.0 / 16.0, 0.0).Optimize();

    public LanternBlock(BlockProperties properties)
        : base(properties)
    {
        RegisterDefaultState(
            DefaultState
                .SetValue(HANGING, false)
                .SetValue(WATERLOGGED, false));
    }

    protected override void CreateBlockStateDefinition(StateDefinitionBuilder builder)
    {
        builder.Add(HANGING);
        builder.Add(WATERLOGGED);
    }

    public override VoxelShape GetShape(BlockState state, BlockGetter level, BlockPos position)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(level);
        ArgumentNullException.ThrowIfNull(position);

        return state.GetValue(HANGING) ? SHAPE_HANGING : SHAPE_STANDING;
    }

    public override bool CanSurvive(BlockState state, BlockGetter level, BlockPos position)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(level);
        ArgumentNullException.ThrowIfNull(position);

        Direction supportDirection = GetConnectedDirection(state).GetOpposite();
        BlockPos supportPosition = position.Relative(supportDirection);
        return level.GetBlockState(supportPosition).IsFaceSturdy(
            level,
            supportPosition,
            supportDirection.GetOpposite(),
            SupportType.Center);
    }

    /// <summary>
    /// Placement adapter for runtimes without BlockPlaceContext. Directions must be ordered
    /// from nearest to farthest, matching the vanilla placement-context contract.
    /// </summary>
    public BlockState? CreatePlacementState(
        BlockGetter level,
        BlockPos position,
        IEnumerable<Direction> nearestLookingDirections)
    {
        ArgumentNullException.ThrowIfNull(level);
        ArgumentNullException.ThrowIfNull(position);
        ArgumentNullException.ThrowIfNull(nearestLookingDirections);

        bool waterlogged = level.GetFluidState(position).Fluid.Is(FluidTags.Water);
        foreach (Direction direction in nearestLookingDirections)
        {
            ArgumentNullException.ThrowIfNull(direction);
            if (!ReferenceEquals(direction.GetAxis(), Direction.Axis.Y))
                continue;

            BlockState candidate = DefaultState
                .SetValue(HANGING, ReferenceEquals(direction, Direction.UP))
                .SetValue(WATERLOGGED, waterlogged);
            if (CanSurvive(candidate, level, position))
                return candidate;
        }

        return null;
    }

    public override BlockState UpdateShape(
        BlockState state,
        BlockGetter level,
        BlockPos position,
        Direction direction)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(level);
        ArgumentNullException.ThrowIfNull(position);
        ArgumentNullException.ThrowIfNull(direction);

        return ReferenceEquals(GetConnectedDirection(state).GetOpposite(), direction) &&
               !CanSurvive(state, level, position)
            ? Blocks.AIR.DefaultState
            : base.UpdateShape(state, level, position, direction);
    }

    public override FluidState GetFluidState(BlockState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        return state.GetValue(WATERLOGGED)
            ? global::Asteria.Content.Fluids.Fluids.WATER.GetSource(falling: false)
            : base.GetFluidState(state);
    }

    public override bool IsPathfindable(BlockState state, PathComputationType type) => false;

    private static Direction GetConnectedDirection(BlockState state) =>
        state.GetValue(HANGING) ? Direction.DOWN : Direction.UP;
}
