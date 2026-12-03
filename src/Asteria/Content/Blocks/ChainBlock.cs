using Asteria.Content.Blocks.StateProperties;
using Asteria.Content.Fluids;
using Asteria.Core;
using Asteria.Core.Shapes;
using Asteria.World;
using Asteria.World.Pathfinding;

namespace Asteria.Content.Blocks;

/// <summary>
/// Axis-oriented, waterloggable chain with Minecraft Java 26.3 geometry and pathfinding behavior.
/// </summary>
public sealed class ChainBlock : RotatedPillarBlock
{
    public static readonly BooleanProperty WATERLOGGED = BlockStateProperties.WATERLOGGED;

    private static readonly IReadOnlyDictionary<Direction.Axis, VoxelShape> SHAPES =
        Shapes.RotateAllAxis(
            Shapes.Box(
                6.5 / 16.0, 6.5 / 16.0, 0.0,
                9.5 / 16.0, 9.5 / 16.0, 1.0));

    public ChainBlock(BlockProperties properties)
        : base(properties)
    {
        RegisterDefaultState(
            DefaultState
                .SetValue(WATERLOGGED, false)
                .SetValue(AXIS, Direction.Axis.Y));
    }

    protected override void CreateBlockStateDefinition(StateDefinitionBuilder builder)
    {
        builder.Add(WATERLOGGED);
        base.CreateBlockStateDefinition(builder);
    }

    public override VoxelShape GetShape(BlockState state, BlockGetter level, BlockPos position)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(level);
        ArgumentNullException.ThrowIfNull(position);

        return SHAPES[state.GetValue(AXIS)];
    }

    /// <summary>
    /// Placement adapter for the current runtime, which does not expose BlockPlaceContext.
    /// </summary>
    public BlockState CreatePlacementState(
        BlockGetter level,
        BlockPos position,
        Direction clickedFace)
    {
        ArgumentNullException.ThrowIfNull(level);
        ArgumentNullException.ThrowIfNull(position);
        ArgumentNullException.ThrowIfNull(clickedFace);

        bool waterlogged = level.GetFluidState(position).Fluid.IsSame(global::Asteria.Content.Fluids.Fluids.WATER);
        return base.CreatePlacementState(clickedFace).SetValue(WATERLOGGED, waterlogged);
    }

    public override bool IsPathfindable(BlockState state, PathComputationType type) => false;
}
