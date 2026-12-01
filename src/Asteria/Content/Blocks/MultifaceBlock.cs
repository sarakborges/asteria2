using Asteria.Content.Blocks.StateProperties;
using Asteria.Content.Fluids;
using Asteria.Core;
using Asteria.Core.Shapes;
using Asteria.World;
using Asteria.World.LevelGen;

namespace Asteria.Content.Blocks;

/// <summary>
/// Generic six-face attachment block with waterlogging, support validation and face updates.
/// Item-specific replacement and growth behavior are intentionally excluded.
/// </summary>
public class MultifaceBlock : Block
{
    public static readonly BooleanProperty WATERLOGGED = BlockStateProperties.WATERLOGGED;

    private static readonly Direction[] DIRECTIONS = Direction.GetValues();

    private static readonly IReadOnlyDictionary<Direction, BooleanProperty> PROPERTY_BY_DIRECTION =
        new Dictionary<Direction, BooleanProperty>
        {
            [Direction.DOWN] = BlockStateProperties.DOWN,
            [Direction.UP] = BlockStateProperties.UP,
            [Direction.NORTH] = BlockStateProperties.NORTH,
            [Direction.SOUTH] = BlockStateProperties.SOUTH,
            [Direction.WEST] = BlockStateProperties.WEST,
            [Direction.EAST] = BlockStateProperties.EAST
        };

    private readonly IReadOnlyDictionary<BlockState, VoxelShape> _shapes;
    private readonly bool _canRotate;
    private readonly bool _canMirrorX;
    private readonly bool _canMirrorZ;

    public MultifaceBlock(BlockProperties properties)
        : this(properties, createIntrusiveRegistryHolder: true)
    {
    }

    internal MultifaceBlock(BlockProperties properties, bool createIntrusiveRegistryHolder)
        : base(properties, createIntrusiveRegistryHolder)
    {
        RegisterDefaultState(DefaultState.SetValue(WATERLOGGED, false));
        _shapes = CreateShapes();

        Direction[] horizontal = Direction.Plane.HORIZONTAL.GetDirections();
        _canRotate = horizontal.All(IsFaceSupported);
        _canMirrorX = horizontal.Where(direction => direction.GetAxis() == Direction.Axis.X)
            .Count(IsFaceSupported) % 2 == 0;
        _canMirrorZ = horizontal.Where(direction => direction.GetAxis() == Direction.Axis.Z)
            .Count(IsFaceSupported) % 2 == 0;
    }

    protected virtual bool IsFaceSupported(Direction faceDirection) => true;

    protected override void CreateBlockStateDefinition(StateDefinitionBuilder builder)
    {
        foreach (Direction direction in DIRECTIONS)
        {
            if (IsFaceSupported(direction))
                builder.Add(GetFaceProperty(direction));
        }

        builder.Add(WATERLOGGED);
    }

    public static BooleanProperty GetFaceProperty(Direction faceDirection) =>
        PROPERTY_BY_DIRECTION[faceDirection];

    public static bool HasFace(BlockState state, Direction faceDirection)
    {
        BooleanProperty property = GetFaceProperty(faceDirection);
        return state.Definition.Properties.Contains(property) && state.GetValue(property);
    }

    public static IReadOnlySet<Direction> AvailableFaces(BlockState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        if (state.Block is not MultifaceBlock)
            return new HashSet<Direction>();

        var faces = new HashSet<Direction>();
        foreach (Direction direction in DIRECTIONS)
        {
            if (HasFace(state, direction))
                faces.Add(direction);
        }

        return faces;
    }

    public static byte Pack(IEnumerable<Direction> directions)
    {
        ArgumentNullException.ThrowIfNull(directions);

        byte packed = 0;
        foreach (Direction direction in directions)
            packed = (byte)(packed | 1 << direction.Get3DDataValue());

        return packed;
    }

    public static IReadOnlySet<Direction> Unpack(byte packed)
    {
        var directions = new HashSet<Direction>();
        foreach (Direction direction in DIRECTIONS)
        {
            if ((packed & (1 << direction.Get3DDataValue())) != 0)
                directions.Add(direction);
        }

        return directions;
    }

    public override FluidState GetFluidState(BlockState state) =>
        state.GetValue(WATERLOGGED)
            ? Fluids.WATER.DefaultFluidState
            : base.GetFluidState(state);

    public override bool PropagatesSkylightDown(BlockState state) =>
        !state.GetValue(WATERLOGGED);

    public override VoxelShape GetShape(BlockState state, BlockGetter level, BlockPos position) =>
        _shapes[state];

    public override bool CanSurvive(BlockState state, BlockGetter level, BlockPos position)
    {
        bool hasFace = false;
        foreach (Direction direction in DIRECTIONS)
        {
            if (!HasFace(state, direction))
                continue;

            if (!CanAttachTo(level, position, direction))
                return false;

            hasFace = true;
        }

        return hasFace;
    }

    public bool HasAnyVacantFace(BlockState state)
    {
        if (!state.Is(this))
            return false;

        foreach (Direction direction in DIRECTIONS)
        {
            if (IsFaceSupported(direction) && !HasFace(state, direction))
                return true;
        }

        return false;
    }

    public static bool CanAttachTo(BlockGetter level, BlockPos position, Direction directionTowardsNeighbour)
    {
        BlockPos neighbourPosition = position.Relative(directionTowardsNeighbour);
        BlockState neighbourState = level.GetBlockState(neighbourPosition);
        return CanAttachTo(level, directionTowardsNeighbour, neighbourPosition, neighbourState);
    }

    public static bool CanAttachTo(
        BlockGetter level,
        Direction directionTowardsNeighbour,
        BlockPos neighbourPosition,
        BlockState neighbourState)
    {
        Direction supportFace = directionTowardsNeighbour.GetOpposite();
        return Block.IsFaceFull(
                   neighbourState.GetBlockSupportShape(level, neighbourPosition),
                   supportFace) ||
               Block.IsFaceFull(
                   neighbourState.GetCollisionShape(level, neighbourPosition),
                   supportFace);
    }

    public bool IsValidStateForPlacement(
        BlockGetter level,
        BlockState oldState,
        BlockPos placementPosition,
        Direction placementDirection)
    {
        return IsFaceSupported(placementDirection) &&
               (!oldState.Is(this) || !HasFace(oldState, placementDirection)) &&
               CanAttachTo(level, placementPosition, placementDirection);
    }

    public BlockState? GetStateForPlacement(
        BlockState oldState,
        BlockGetter level,
        BlockPos placementPosition,
        Direction placementDirection)
    {
        if (!IsValidStateForPlacement(level, oldState, placementPosition, placementDirection))
            return null;

        BlockState newState;
        if (oldState.Is(this))
        {
            newState = oldState;
        }
        else if (oldState.GetFluidState().IsSourceOfType(Fluids.WATER))
        {
            newState = DefaultState.SetValue(WATERLOGGED, true);
        }
        else
        {
            newState = DefaultState;
        }

        return newState.SetValue(GetFaceProperty(placementDirection), true);
    }

    public BlockState UpdateShape(
        BlockState state,
        WorldGenLevel level,
        BlockPos position,
        Direction directionToNeighbour,
        BlockState neighbourState)
    {
        BlockFluidTicks.ScheduleWaterTickIfNeeded(state, level, position);

        if (!HasAnyFace(state))
            return Blocks.AIR.DefaultState;

        if (HasFace(state, directionToNeighbour) &&
            !CanAttachTo(
                level,
                directionToNeighbour,
                position.Relative(directionToNeighbour),
                neighbourState))
        {
            return RemoveFace(state, GetFaceProperty(directionToNeighbour));
        }

        return state;
    }

    protected override BlockState Rotate(BlockState state, Rotation rotation) =>
        !_canRotate
            ? state
            : MapDirections(state, rotation.Rotate);

    protected override BlockState Mirror(BlockState state, Mirror mirror)
    {
        if (ReferenceEquals(mirror, Asteria.Content.Blocks.Mirror.FRONT_BACK) && !_canMirrorX)
            return state;

        if (ReferenceEquals(mirror, Asteria.Content.Blocks.Mirror.LEFT_RIGHT) && !_canMirrorZ)
            return state;

        return MapDirections(state, mirror.MirrorDirection);
    }

    protected static bool HasAnyFace(BlockState state)
    {
        foreach (Direction direction in DIRECTIONS)
        {
            if (HasFace(state, direction))
                return true;
        }

        return false;
    }

    private BlockState RemoveFace(BlockState state, BooleanProperty property)
    {
        BlockState updated = state.SetValue(property, false);
        return HasAnyFace(updated) ? updated : Blocks.AIR.DefaultState;
    }

    private BlockState MapDirections(BlockState state, Func<Direction, Direction> mapping)
    {
        BlockState updated = state;
        foreach (Direction direction in DIRECTIONS)
        {
            if (!IsFaceSupported(direction))
                continue;

            updated = updated.SetValue(
                GetFaceProperty(mapping(direction)),
                state.GetValue(GetFaceProperty(direction)));
        }

        return updated;
    }

    private IReadOnlyDictionary<BlockState, VoxelShape> CreateShapes()
    {
        const double thickness = 1.0 / 16.0;
        var faceShapes = new Dictionary<Direction, VoxelShape>
        {
            [Direction.DOWN] = Shapes.Box(0.0, 0.0, 0.0, 1.0, thickness, 1.0),
            [Direction.UP] = Shapes.Box(0.0, 1.0 - thickness, 0.0, 1.0, 1.0, 1.0),
            [Direction.NORTH] = Shapes.Box(0.0, 0.0, 0.0, 1.0, 1.0, thickness),
            [Direction.SOUTH] = Shapes.Box(0.0, 0.0, 1.0 - thickness, 1.0, 1.0, 1.0),
            [Direction.WEST] = Shapes.Box(0.0, 0.0, 0.0, thickness, 1.0, 1.0),
            [Direction.EAST] = Shapes.Box(1.0 - thickness, 0.0, 0.0, 1.0, 1.0, 1.0)
        };

        return StateDefinition.PossibleStates.ToDictionary(
            static state => state,
            state =>
            {
                VoxelShape shape = Shapes.Empty();
                foreach (Direction direction in DIRECTIONS)
                {
                    if (HasFace(state, direction))
                        shape = Shapes.Or(shape, faceShapes[direction]);
                }

                return shape.IsEmpty() ? Shapes.Block() : shape;
            });
    }
}
