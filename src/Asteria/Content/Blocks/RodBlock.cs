using Asteria.Content.Blocks.StateProperties;
using Asteria.World;
using Asteria.Core;
using Asteria.Core.Shapes;
using Asteria.World.Pathfinding;

namespace Asteria.Content.Blocks;

/// <summary>
/// Six-way oriented rod behavior matching Minecraft Java 26.3 RodBlock.
/// </summary>
public class RodBlock : Block
{
    public static readonly EnumProperty<Direction> FACING =
        EnumProperty<Direction>.Create(
            "facing",
            Direction.GetValues(),
            static direction => direction.GetName());

    private static readonly IReadOnlyDictionary<Direction.Axis, VoxelShape> SHAPES =
        new Dictionary<Direction.Axis, VoxelShape>
        {
            [Direction.Axis.X] = Shapes.Box(0.0, 0.375, 0.375, 1.0, 0.625, 0.625),
            [Direction.Axis.Y] = Shapes.Box(0.375, 0.0, 0.375, 0.625, 1.0, 0.625),
            [Direction.Axis.Z] = Shapes.Box(0.375, 0.375, 0.0, 0.625, 0.625, 1.0)
        };

    public RodBlock(BlockProperties properties)
        : base(properties)
    {
        RegisterDefaultState(DefaultState.SetValue(FACING, Direction.UP));
    }

    protected override void CreateBlockStateDefinition(StateDefinitionBuilder builder) =>
        builder.Add(FACING);

    public override VoxelShape GetShape(BlockState state, BlockGetter level, BlockPos position) =>
        SHAPES[state.GetValue(FACING).GetAxis()];

    public override bool IsPathfindable(BlockState state, PathComputationType type) => false;

    protected override BlockState Rotate(BlockState state, Rotation rotation)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(rotation);
        return state.SetValue(FACING, rotation.Rotate(state.GetValue(FACING)));
    }

    protected override BlockState Mirror(BlockState state, Mirror mirror)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(mirror);
        return state.SetValue(FACING, mirror.MirrorDirection(state.GetValue(FACING)));
    }

    /// <summary>
    /// Placement adapter for the current world API, which does not expose BlockPlaceContext.
    /// The rod points away from the face clicked on the supporting block.
    /// </summary>
    public BlockState CreatePlacementState(Direction clickedFace)
    {
        ArgumentNullException.ThrowIfNull(clickedFace);
        return DefaultState.SetValue(FACING, clickedFace);
    }
}
