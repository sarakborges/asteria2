using Asteria.Content.Blocks.StateProperties;
using Asteria.Content.Fluids;
using Asteria.Core;
using Asteria.Core.Shapes;
using Asteria.World;
using Asteria.World.Pathfinding;

namespace Asteria.Content.Blocks;

/// <summary>
/// Shared four-direction connection and waterlogging behavior for thin cross-shaped blocks.
/// </summary>
public abstract class CrossCollisionBlock : Block
{
    public static readonly BooleanProperty NORTH = BlockStateProperties.NORTH;
    public static readonly BooleanProperty EAST = BlockStateProperties.EAST;
    public static readonly BooleanProperty SOUTH = BlockStateProperties.SOUTH;
    public static readonly BooleanProperty WEST = BlockStateProperties.WEST;
    public static readonly BooleanProperty WATERLOGGED = BlockStateProperties.WATERLOGGED;

    public static readonly IReadOnlyDictionary<Direction, BooleanProperty> PROPERTY_BY_DIRECTION =
        new Dictionary<Direction, BooleanProperty>
        {
            [Direction.NORTH] = NORTH,
            [Direction.EAST] = EAST,
            [Direction.SOUTH] = SOUTH,
            [Direction.WEST] = WEST
        };

    private readonly IReadOnlyDictionary<BlockState, VoxelShape> _shapes;
    private readonly IReadOnlyDictionary<BlockState, VoxelShape> _collisionShapes;

    protected CrossCollisionBlock(
        float postWidth,
        float postHeight,
        float wallWidth,
        float wallHeight,
        float collisionHeight,
        BlockProperties properties,
        bool createIntrusiveRegistryHolder = true)
        : base(properties, createIntrusiveRegistryHolder)
    {
        _collisionShapes = CreateShapes(postWidth, collisionHeight, wallWidth, collisionHeight);
        _shapes = CreateShapes(postWidth, postHeight, wallWidth, wallHeight);
    }

    protected override void CreateBlockStateDefinition(StateDefinitionBuilder builder)
    {
        builder.Add(NORTH);
        builder.Add(EAST);
        builder.Add(WEST);
        builder.Add(SOUTH);
        builder.Add(WATERLOGGED);
    }

    public override VoxelShape GetShape(BlockState state, BlockGetter level, BlockPos position) =>
        _shapes[state];

    public override VoxelShape GetCollisionShape(BlockState state, BlockGetter level, BlockPos position) =>
        _collisionShapes[state];

    public override FluidState GetFluidState(BlockState state) =>
        state.GetValue(WATERLOGGED)
            ? Fluids.WATER.DefaultFluidState
            : base.GetFluidState(state);

    public override bool PropagatesSkylightDown(BlockState state) =>
        !state.GetValue(WATERLOGGED);

    public override bool IsPathfindable(BlockState state, PathComputationType type) => false;

    protected override BlockState Rotate(BlockState state, Rotation rotation) =>
        TransformDirections(state, rotation.Rotate);

    protected override BlockState Mirror(BlockState state, Mirror mirror) =>
        TransformDirections(state, mirror.MirrorDirection);

    private static BlockState TransformDirections(
        BlockState state,
        Func<Direction, Direction> transform)
    {
        BlockState result = state;
        foreach (Direction direction in PROPERTY_BY_DIRECTION.Keys)
        {
            result = result.SetValue(
                PROPERTY_BY_DIRECTION[transform(direction)],
                state.GetValue(PROPERTY_BY_DIRECTION[direction]));
        }

        return result;
    }

    private IReadOnlyDictionary<BlockState, VoxelShape> CreateShapes(
        float postWidth,
        float postHeight,
        float wallWidth,
        float wallHeight)
    {
        VoxelShape post = Shapes.Box(
            (1.0 - postWidth) / 2.0,
            0.0,
            (1.0 - postWidth) / 2.0,
            (1.0 + postWidth) / 2.0,
            postHeight,
            (1.0 + postWidth) / 2.0);

        IReadOnlyDictionary<Direction, VoxelShape> arms = CreateArmShapes(wallWidth, wallHeight);
        return StateDefinition.PossibleStates.ToDictionary(
            static state => state,
            state =>
            {
                VoxelShape shape = post;
                foreach (Direction direction in PROPERTY_BY_DIRECTION.Keys)
                {
                    if (state.GetValue(PROPERTY_BY_DIRECTION[direction]))
                        shape = Shapes.Or(shape, arms[direction]);
                }

                return shape;
            });
    }

    private static IReadOnlyDictionary<Direction, VoxelShape> CreateArmShapes(float width, float height)
    {
        double halfWidth = width / 2.0;
        double min = 0.5 - halfWidth;
        double max = 0.5 + halfWidth;

        return new Dictionary<Direction, VoxelShape>
        {
            [Direction.NORTH] = Shapes.Box(min, 0.0, 0.0, max, height, 0.5),
            [Direction.EAST] = Shapes.Box(0.5, 0.0, min, 1.0, height, max),
            [Direction.SOUTH] = Shapes.Box(min, 0.0, 0.5, max, height, 1.0),
            [Direction.WEST] = Shapes.Box(0.0, 0.0, min, 0.5, height, max)
        };
    }
}
