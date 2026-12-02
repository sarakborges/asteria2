using Asteria.Content.Blocks.StateProperties;
using Asteria.Core;
using Asteria.Core.Shapes;
using Asteria.World;
using Asteria.World.Pathfinding;

namespace Asteria.Content.Blocks;

/// <summary>
/// Fence-gate state, geometry and wall integration. Redstone and player interaction
/// behavior are intentionally outside this block-system scope.
/// </summary>
public sealed class FenceGateBlock : Block
{
    public static readonly EnumProperty<Direction> FACING = BlockStateProperties.HORIZONTAL_FACING;
    public static readonly BooleanProperty OPEN = BlockStateProperties.OPEN;
    public static readonly BooleanProperty IN_WALL = BlockStateProperties.IN_WALL;

    private static readonly IReadOnlyDictionary<Direction.Axis, VoxelShape> SHAPES =
        Shapes.RotateHorizontalAxis(Shapes.Box(0.0, 0.0, 0.375, 1.0, 1.0, 0.625));

    private static readonly IReadOnlyDictionary<Direction.Axis, VoxelShape> SHAPES_WALL =
        CreateWallShapes(SHAPES);

    private static readonly IReadOnlyDictionary<Direction.Axis, VoxelShape> COLLISION_SHAPES =
        Shapes.RotateHorizontalAxis(Shapes.Box(0.0, 0.0, 0.375, 1.0, 1.5, 0.625));

    private static readonly IReadOnlyDictionary<Direction.Axis, VoxelShape> SUPPORT_SHAPES =
        Shapes.RotateHorizontalAxis(Shapes.Box(0.0, 0.3125, 0.375, 1.0, 1.5, 0.625));

    private static readonly IReadOnlyDictionary<Direction.Axis, VoxelShape> OCCLUSION_SHAPES =
        Shapes.RotateHorizontalAxis(
            Shapes.Or(
                Shapes.Box(0.0, 0.3125, 0.4375, 0.125, 1.0, 0.5625),
                Shapes.Box(0.875, 0.3125, 0.4375, 1.0, 1.0, 0.5625)));

    private static readonly IReadOnlyDictionary<Direction.Axis, VoxelShape> OCCLUSION_SHAPES_WALL =
        OCCLUSION_SHAPES.ToDictionary(
            static entry => entry.Key,
            static entry => entry.Value.Move(0.0, -0.1875, 0.0).Optimize());

    public FenceGateBlock(BlockProperties properties)
        : this(properties, createIntrusiveRegistryHolder: true)
    {
    }

    internal FenceGateBlock(BlockProperties properties, bool createIntrusiveRegistryHolder)
        : base(properties, createIntrusiveRegistryHolder)
    {
        RegisterDefaultState(
            DefaultState
                .SetValue(FACING, Direction.NORTH)
                .SetValue(OPEN, false)
                .SetValue(IN_WALL, false));
    }

    protected override void CreateBlockStateDefinition(StateDefinitionBuilder builder)
    {
        builder.Add(FACING);
        builder.Add(OPEN);
        builder.Add(IN_WALL);
    }

    public override VoxelShape GetShape(BlockState state, BlockGetter level, BlockPos position)
    {
        Direction.Axis axis = state.GetValue(FACING).GetAxis();
        return (state.GetValue(IN_WALL) ? SHAPES_WALL : SHAPES)[axis];
    }

    public override VoxelShape GetCollisionShape(BlockState state, BlockGetter level, BlockPos position)
    {
        if (state.GetValue(OPEN))
            return Shapes.Empty();

        return COLLISION_SHAPES[state.GetValue(FACING).GetAxis()];
    }

    public override VoxelShape GetBlockSupportShape(BlockState state, BlockGetter level, BlockPos position)
    {
        if (state.GetValue(OPEN))
            return Shapes.Empty();

        return SUPPORT_SHAPES[state.GetValue(FACING).GetAxis()];
    }

    public override VoxelShape GetOcclusionShape(BlockState state) =>
        (state.GetValue(IN_WALL) ? OCCLUSION_SHAPES_WALL : OCCLUSION_SHAPES)
            [state.GetValue(FACING).GetAxis()];

    public override bool IsPathfindable(BlockState state, PathComputationType type) =>
        type switch
        {
            PathComputationType.LAND => state.GetValue(OPEN),
            PathComputationType.WATER => false,
            PathComputationType.AIR => state.GetValue(OPEN),
            _ => false
        };

    public BlockState CreatePlacementState(Direction facing, bool inWall)
    {
        ArgumentNullException.ThrowIfNull(facing);
        if (!facing.GetAxis().IsHorizontal())
            throw new ArgumentException("Fence gates require horizontal facing.", nameof(facing));

        return DefaultState
            .SetValue(FACING, facing)
            .SetValue(IN_WALL, inWall);
    }

    public BlockState CreatePlacementState(BlockGetter level, BlockPos position, Direction facing)
    {
        ArgumentNullException.ThrowIfNull(level);
        ArgumentNullException.ThrowIfNull(position);
        ArgumentNullException.ThrowIfNull(facing);

        if (!facing.GetAxis().IsHorizontal())
            throw new ArgumentException("Fence gates require horizontal facing.", nameof(facing));

        bool inWall = facing.GetAxis() == Direction.Axis.Z
            ? IsWall(level.GetBlockState(position.West())) || IsWall(level.GetBlockState(position.East()))
            : IsWall(level.GetBlockState(position.North())) || IsWall(level.GetBlockState(position.South()));

        return CreatePlacementState(facing, inWall);
    }

    public override BlockState UpdateShape(
        BlockState state,
        BlockGetter level,
        BlockPos position,
        Direction directionToNeighbour,
        BlockState neighbourState)
    {
        ArgumentNullException.ThrowIfNull(level);
        ArgumentNullException.ThrowIfNull(position);
        ArgumentNullException.ThrowIfNull(directionToNeighbour);
        ArgumentNullException.ThrowIfNull(neighbourState);

        if (state.GetValue(FACING).GetClockWise().GetAxis() != directionToNeighbour.GetAxis())
            return state;

        bool inWall =
            IsWall(neighbourState) ||
            IsWall(level.GetBlockState(position.Relative(directionToNeighbour.GetOpposite())));

        return state.SetValue(IN_WALL, inWall);
    }

    public static bool ConnectsToDirection(BlockState state, Direction direction)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(direction);
        return state.GetValue(FACING).GetAxis() == direction.GetClockWise().GetAxis();
    }

    private static bool IsWall(BlockState state) => state.Is(BlockTags.Walls);

    private static IReadOnlyDictionary<Direction.Axis, VoxelShape> CreateWallShapes(
        IReadOnlyDictionary<Direction.Axis, VoxelShape> shapes)
    {
        VoxelShape top = Shapes.Box(0.0, 0.8125, 0.0, 1.0, 1.0, 1.0);
        return shapes.ToDictionary(
            static entry => entry.Key,
            entry => Shapes.Join(entry.Value, top, BooleanOp.ONLY_FIRST));
    }

    protected override BlockState Rotate(BlockState state, Rotation rotation) =>
        state.SetValue(FACING, rotation.Rotate(state.GetValue(FACING)));

    protected override BlockState Mirror(BlockState state, Mirror mirror) =>
        state.SetValue(FACING, mirror.MirrorDirection(state.GetValue(FACING)));
}
