using Asteria.Content.Blocks.StateProperties;
using Asteria.Content.Fluids;
using Asteria.Core;
using Asteria.Core.Shapes;
using Asteria.World;
using Asteria.World.LevelGen;
using Asteria.World.Pathfinding;

namespace Asteria.Content.Blocks;

/// <summary>
/// Minecraft Java 26.3 wall state and shape behavior. Neighbour-derived connections
/// are handled by the level update pipeline.
/// </summary>
public sealed class WallBlock : Block
{
    public static readonly EnumProperty<WallSide> EAST_WALL = BlockStateProperties.EAST_WALL;
    public static readonly EnumProperty<WallSide> NORTH_WALL = BlockStateProperties.NORTH_WALL;
    public static readonly EnumProperty<WallSide> SOUTH_WALL = BlockStateProperties.SOUTH_WALL;
    public static readonly EnumProperty<WallSide> WEST_WALL = BlockStateProperties.WEST_WALL;
    public static readonly BooleanProperty UP = BlockStateProperties.UP;
    public static readonly BooleanProperty WATERLOGGED = BlockStateProperties.WATERLOGGED;

    public static readonly IReadOnlyDictionary<Direction, EnumProperty<WallSide>> PROPERTY_BY_DIRECTION =
        new Dictionary<Direction, EnumProperty<WallSide>>
        {
            [Direction.EAST] = EAST_WALL,
            [Direction.NORTH] = NORTH_WALL,
            [Direction.SOUTH] = SOUTH_WALL,
            [Direction.WEST] = WEST_WALL
        };

    private static readonly VoxelShape POST = Shapes.Box(0.25, 0.0, 0.25, 0.75, 1.0, 0.75);
    private static readonly IReadOnlyDictionary<Direction, VoxelShape> LOW_SIDES =
        CreateSideShapes(0.875);
    private static readonly IReadOnlyDictionary<Direction, VoxelShape> TALL_SIDES =
        CreateSideShapes(1.0);
    private static readonly VoxelShape TEST_SHAPE_POST = Shapes.Box(0.4375, 0.0, 0.4375, 0.5625, 1.0, 0.5625);
    private static readonly IReadOnlyDictionary<Direction, VoxelShape> TEST_SHAPES_WALL =
        CreateSideTestShapes();

    private static readonly VoxelShape COLLISION_POST =
        Shapes.Box(0.25, 0.0, 0.25, 0.75, 1.5, 0.75);
    private static readonly IReadOnlyDictionary<Direction, VoxelShape> COLLISION_LOW_SIDES =
        CreateSideShapes(1.5);
    private static readonly IReadOnlyDictionary<Direction, VoxelShape> COLLISION_TALL_SIDES =
        CreateSideShapes(1.5);

    private readonly IReadOnlyDictionary<BlockState, VoxelShape> _shapes;
    private readonly IReadOnlyDictionary<BlockState, VoxelShape> _collisionShapes;

    public WallBlock(BlockProperties properties)
        : this(properties, createIntrusiveRegistryHolder: true)
    {
    }

    internal WallBlock(BlockProperties properties, bool createIntrusiveRegistryHolder)
        : base(properties, createIntrusiveRegistryHolder)
    {
        RegisterDefaultState(
            DefaultState
                .SetValue(UP, true)
                .SetValue(EAST_WALL, WallSide.NONE)
                .SetValue(NORTH_WALL, WallSide.NONE)
                .SetValue(SOUTH_WALL, WallSide.NONE)
                .SetValue(WEST_WALL, WallSide.NONE)
                .SetValue(WATERLOGGED, false));

        _shapes = StateDefinition.PossibleStates.ToDictionary(
            static state => state,
            static state => CreateShape(state, POST, LOW_SIDES, TALL_SIDES));
        _collisionShapes = StateDefinition.PossibleStates.ToDictionary(
            static state => state,
            static state => CreateShape(state, COLLISION_POST, COLLISION_LOW_SIDES, COLLISION_TALL_SIDES));
    }

    protected override void CreateBlockStateDefinition(StateDefinitionBuilder builder)
    {
        builder.Add(UP);
        builder.Add(NORTH_WALL);
        builder.Add(EAST_WALL);
        builder.Add(WEST_WALL);
        builder.Add(SOUTH_WALL);
        builder.Add(WATERLOGGED);
    }

    public static EnumProperty<WallSide> GetSideProperty(Direction direction) =>
        PROPERTY_BY_DIRECTION.TryGetValue(direction, out EnumProperty<WallSide>? property)
            ? property
            : throw new ArgumentException("Wall connections require a horizontal direction.", nameof(direction));

    public override FluidState GetFluidState(BlockState state) =>
        state.GetValue(WATERLOGGED)
            ? global::Asteria.Content.Fluids.Fluids.WATER.DefaultFluidState
            : base.GetFluidState(state);

    public override VoxelShape GetShape(BlockState state, BlockGetter level, BlockPos position) =>
        _shapes[state];

    public override VoxelShape GetCollisionShape(BlockState state, BlockGetter level, BlockPos position) =>
        _collisionShapes[state];

    public override bool IsPathfindable(BlockState state, PathComputationType type) => false;

    public override bool PropagatesSkylightDown(BlockState state) =>
        !state.GetValue(WATERLOGGED);

    public BlockState CreatePlacementState(
        BlockGetter level,
        BlockPos position,
        bool waterlogged)
    {
        ArgumentNullException.ThrowIfNull(level);
        ArgumentNullException.ThrowIfNull(position);

        BlockState state = DefaultState.SetValue(WATERLOGGED, waterlogged);
        return UpdateConnections(state, level, position);
    }

    public BlockState UpdateConnections(BlockState state, BlockGetter level, BlockPos position)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(level);
        ArgumentNullException.ThrowIfNull(position);

        BlockPos northPosition = position.North();
        BlockPos eastPosition = position.East();
        BlockPos southPosition = position.South();
        BlockPos westPosition = position.West();
        BlockPos abovePosition = position.Above();

        BlockState northState = level.GetBlockState(northPosition);
        BlockState eastState = level.GetBlockState(eastPosition);
        BlockState southState = level.GetBlockState(southPosition);
        BlockState westState = level.GetBlockState(westPosition);
        BlockState aboveState = level.GetBlockState(abovePosition);

        bool north = ConnectsTo(northState, level, northPosition, Direction.SOUTH);
        bool east = ConnectsTo(eastState, level, eastPosition, Direction.WEST);
        bool south = ConnectsTo(southState, level, southPosition, Direction.NORTH);
        bool west = ConnectsTo(westState, level, westPosition, Direction.EAST);

        return UpdateShapeFromConnections(state, level, abovePosition, aboveState, north, east, south, west);
    }

    public BlockState UpdateShape(
        BlockState state,
        WorldGenLevel level,
        BlockPos position,
        Direction directionToNeighbour)
    {
        BlockFluidTicks.ScheduleWaterTickIfNeeded(state, level, position);
        return UpdateShape(state, (BlockGetter)level, position, directionToNeighbour);
    }

    public BlockState UpdateShape(
        BlockState state,
        BlockGetter level,
        BlockPos position,
        Direction directionToNeighbour)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(level);
        ArgumentNullException.ThrowIfNull(position);
        ArgumentNullException.ThrowIfNull(directionToNeighbour);

        if (ReferenceEquals(directionToNeighbour, Direction.DOWN))
            return state;

        BlockPos abovePosition = position.Above();
        BlockState aboveState = level.GetBlockState(abovePosition);

        if (ReferenceEquals(directionToNeighbour, Direction.UP))
        {
            return UpdateShapeFromConnections(
                state,
                level,
                abovePosition,
                aboveState,
                IsConnected(state, NORTH_WALL),
                IsConnected(state, EAST_WALL),
                IsConnected(state, SOUTH_WALL),
                IsConnected(state, WEST_WALL));
        }

        BlockPos neighbourPosition = position.Relative(directionToNeighbour);
        BlockState neighbourState = level.GetBlockState(neighbourPosition);
        Direction opposite = directionToNeighbour.GetOpposite();
        bool connected = ConnectsTo(
            neighbourState,
            level,
            neighbourPosition,
            opposite);

        bool north = ReferenceEquals(directionToNeighbour, Direction.NORTH)
            ? connected
            : IsConnected(state, NORTH_WALL);
        bool east = ReferenceEquals(directionToNeighbour, Direction.EAST)
            ? connected
            : IsConnected(state, EAST_WALL);
        bool south = ReferenceEquals(directionToNeighbour, Direction.SOUTH)
            ? connected
            : IsConnected(state, SOUTH_WALL);
        bool west = ReferenceEquals(directionToNeighbour, Direction.WEST)
            ? connected
            : IsConnected(state, WEST_WALL);

        return UpdateShapeFromConnections(
            state,
            level,
            abovePosition,
            aboveState,
            north,
            east,
            south,
            west);
    }

    private static bool IsConnected(BlockState state, EnumProperty<WallSide> property) =>
        state.GetValue(property) != WallSide.NONE;

    private bool ConnectsTo(
        BlockState neighbour,
        BlockGetter level,
        BlockPos neighbourPosition,
        Direction faceTowardWall)
    {
        bool faceSolid = neighbour.IsFaceSturdy(level, neighbourPosition, faceTowardWall);
        bool connectedFenceGate =
            neighbour.Block is FenceGateBlock &&
            FenceGateBlock.ConnectsToDirection(neighbour, faceTowardWall);

        return neighbour.Block is WallBlock ||
               neighbour.Block is IronBarsBlock ||
               neighbour.Is(BlockTags.Walls) ||
               neighbour.Is(BlockTags.Bars) ||
               !neighbour.Is(BlockTags.Leaves) && faceSolid ||
               connectedFenceGate;
    }

    private BlockState UpdateShapeFromConnections(
        BlockState state,
        BlockGetter level,
        BlockPos abovePosition,
        BlockState aboveState,
        bool north,
        bool east,
        bool south,
        bool west)
    {
        VoxelShape aboveShape = aboveState.GetCollisionShape(level, abovePosition)
            .GetFaceShape(Direction.DOWN);

        BlockState updated = state
            .SetValue(NORTH_WALL, MakeWallState(north, aboveShape, TEST_SHAPES_WALL[Direction.NORTH]))
            .SetValue(EAST_WALL, MakeWallState(east, aboveShape, TEST_SHAPES_WALL[Direction.EAST]))
            .SetValue(SOUTH_WALL, MakeWallState(south, aboveShape, TEST_SHAPES_WALL[Direction.SOUTH]))
            .SetValue(WEST_WALL, MakeWallState(west, aboveShape, TEST_SHAPES_WALL[Direction.WEST]));

        return updated.SetValue(UP, ShouldRaisePost(updated, aboveState, aboveShape));
    }

    private static WallSide MakeWallState(
        bool connectsToSide,
        VoxelShape aboveShape,
        VoxelShape testShape)
    {
        if (!connectsToSide)
            return WallSide.NONE;

        return IsCovered(aboveShape, testShape) ? WallSide.TALL : WallSide.LOW;
    }

    private static bool IsCovered(VoxelShape aboveShape, VoxelShape testShape) =>
        !Shapes.JoinIsNotEmpty(testShape, aboveShape, BooleanOp.ONLY_FIRST);

    private static bool ShouldRaisePost(
        BlockState state,
        BlockState aboveState,
        VoxelShape aboveShape)
    {
        if (aboveState.Block is WallBlock && aboveState.GetValue(UP))
            return true;

        WallSide north = state.GetValue(NORTH_WALL);
        WallSide south = state.GetValue(SOUTH_WALL);
        WallSide east = state.GetValue(EAST_WALL);
        WallSide west = state.GetValue(WEST_WALL);

        bool northNone = north == WallSide.NONE;
        bool southNone = south == WallSide.NONE;
        bool eastNone = east == WallSide.NONE;
        bool westNone = west == WallSide.NONE;
        bool hasCorner =
            northNone && southNone && westNone && eastNone ||
            northNone != southNone ||
            westNone != eastNone;

        if (hasCorner)
            return true;

        bool hasHighWall =
            north == WallSide.TALL && south == WallSide.TALL ||
            east == WallSide.TALL && west == WallSide.TALL;

        return !hasHighWall &&
               (aboveState.Is(BlockTags.WallPostOverride) || IsCovered(aboveShape, TEST_SHAPE_POST));
    }

    protected override BlockState Rotate(BlockState state, Rotation rotation) =>
        TransformSides(state, rotation.Rotate);

    protected override BlockState Mirror(BlockState state, Mirror mirror) =>
        TransformSides(state, mirror.MirrorDirection);

    private static BlockState TransformSides(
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

    private static IReadOnlyDictionary<Direction, VoxelShape> CreateSideTestShapes() =>
        new Dictionary<Direction, VoxelShape>
        {
            [Direction.NORTH] = Shapes.Box(0.4375, 0.0, 0.0, 0.5625, 1.0, 0.5625),
            [Direction.EAST] = Shapes.Box(0.4375, 0.0, 0.4375, 1.0, 1.0, 0.5625),
            [Direction.SOUTH] = Shapes.Box(0.4375, 0.0, 0.4375, 0.5625, 1.0, 1.0),
            [Direction.WEST] = Shapes.Box(0.0, 0.0, 0.4375, 0.5625, 1.0, 0.5625)
        };

    private static IReadOnlyDictionary<Direction, VoxelShape> CreateSideShapes(double height) =>
        new Dictionary<Direction, VoxelShape>
        {
            [Direction.NORTH] = Shapes.Box(0.3125, 0.0, 0.0, 0.6875, height, 0.6875),
            [Direction.EAST] = Shapes.Box(0.3125, 0.0, 0.3125, 1.0, height, 0.6875),
            [Direction.SOUTH] = Shapes.Box(0.3125, 0.0, 0.3125, 0.6875, height, 1.0),
            [Direction.WEST] = Shapes.Box(0.0, 0.0, 0.3125, 0.6875, height, 0.6875)
        };

    private static VoxelShape CreateShape(
        BlockState state,
        VoxelShape post,
        IReadOnlyDictionary<Direction, VoxelShape> lowSides,
        IReadOnlyDictionary<Direction, VoxelShape> tallSides)
    {
        VoxelShape shape = state.GetValue(UP) ? post : Shapes.Empty();

        foreach (Direction direction in PROPERTY_BY_DIRECTION.Keys)
        {
            WallSide side = state.GetValue(PROPERTY_BY_DIRECTION[direction]);
            VoxelShape sideShape = side switch
            {
                WallSide.NONE => Shapes.Empty(),
                WallSide.LOW => lowSides[direction],
                WallSide.TALL => tallSides[direction],
                _ => throw new ArgumentOutOfRangeException(nameof(state))
            };

            shape = Shapes.Or(shape, sideShape);
        }

        return shape;
    }
}
