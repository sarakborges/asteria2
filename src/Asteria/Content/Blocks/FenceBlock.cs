using Asteria.Core;
using Asteria.Core.Shapes;
using Asteria.World;
using Asteria.World.LevelGen;

namespace Asteria.Content.Blocks;

/// <summary>
/// Four-way fence connections, gate alignment, collision and waterlogging.
/// Wood-specific sounds and item interactions are excluded.
/// </summary>
public sealed class FenceBlock : CrossCollisionBlock
{
    private static readonly Direction[] HORIZONTAL_DIRECTIONS =
    [
        Direction.NORTH,
        Direction.EAST,
        Direction.SOUTH,
        Direction.WEST
    ];

    private readonly IReadOnlyDictionary<BlockState, VoxelShape> _occlusionShapes;

    public FenceBlock(BlockProperties properties)
        : this(properties, createIntrusiveRegistryHolder: true)
    {
    }

    internal FenceBlock(BlockProperties properties, bool createIntrusiveRegistryHolder)
        : base(
            postWidth: 4.0f / 16.0f,
            postHeight: 16.0f / 16.0f,
            wallWidth: 4.0f / 16.0f,
            wallHeight: 16.0f / 16.0f,
            collisionHeight: 24.0f / 16.0f,
            properties,
            createIntrusiveRegistryHolder)
    {
        RegisterDefaultState(
            DefaultState
                .SetValue(NORTH, false)
                .SetValue(EAST, false)
                .SetValue(SOUTH, false)
                .SetValue(WEST, false)
                .SetValue(WATERLOGGED, false));

        _occlusionShapes = CreateOcclusionShapes();
    }

    public BlockState CreatePlacementState(BlockGetter level, BlockPos position, bool waterlogged)
    {
        BlockState state = DefaultState.SetValue(WATERLOGGED, waterlogged);
        foreach (Direction direction in HORIZONTAL_DIRECTIONS)
            state = UpdateConnection(state, level, position, direction);

        return state;
    }

    public BlockState UpdateConnection(
        BlockState state,
        BlockGetter level,
        BlockPos position,
        Direction directionToNeighbour)
    {
        if (directionToNeighbour.GetAxis() == Direction.Axis.Y)
            return state;

        BlockPos neighbourPosition = position.Relative(directionToNeighbour);
        BlockState neighbourState = level.GetBlockState(neighbourPosition);
        Direction faceTowardFence = directionToNeighbour.GetOpposite();
        bool faceSolid = neighbourState.IsFaceSturdy(
            level,
            neighbourPosition,
            faceTowardFence);

        return state.SetValue(
            PROPERTY_BY_DIRECTION[directionToNeighbour],
            AttachesTo(neighbourState, faceSolid, faceTowardFence));
    }

    public bool AttachesTo(
        BlockState neighbourState,
        bool faceSolid,
        Direction faceTowardFence)
    {
        bool sameFence = neighbourState.Is(BlockTags.Fences) &&
                         neighbourState.Is(BlockTags.WoodenFences) == DefaultState.Is(BlockTags.WoodenFences);
        bool gate = neighbourState.Block is FenceGateBlock &&
                    FenceGateBlock.ConnectsToDirection(neighbourState, faceTowardFence);

        return (!Block.IsExceptionForConnection(neighbourState) && faceSolid) ||
               sameFence ||
               gate;
    }

    public override BlockState UpdateShape(
        BlockState state,
        WorldGenLevel level,
        BlockPos position,
        Direction directionToNeighbour)
    {
        BlockFluidTicks.ScheduleWaterTickIfNeeded(state, level, position);
        return UpdateShape(state, (BlockGetter)level, position, directionToNeighbour);
    }

    public override BlockState UpdateShape(
        BlockState state,
        BlockGetter level,
        BlockPos position,
        Direction directionToNeighbour)
    {
        if (directionToNeighbour.GetAxis() == Direction.Axis.Y)
            return state;

        return UpdateConnection(state, level, position, directionToNeighbour);
    }

    public override VoxelShape GetOcclusionShape(BlockState state) =>
        _occlusionShapes[state];

    public override VoxelShape GetVisualShape(BlockState state, BlockGetter level, BlockPos position) =>
        GetShape(state, level, position);

    private IReadOnlyDictionary<BlockState, VoxelShape> CreateOcclusionShapes()
    {
        const double postWidth = 4.0 / 16.0;
        const double armWidth = 2.0 / 16.0;
        const double armBottom = 6.0 / 16.0;
        const double armTop = 15.0 / 16.0;
        double postMin = (1.0 - postWidth) / 2.0;
        double postMax = (1.0 + postWidth) / 2.0;
        double armMin = 0.5 - armWidth / 2.0;
        double armMax = 0.5 + armWidth / 2.0;

        VoxelShape post = Shapes.Box(postMin, 0.0, postMin, postMax, 1.0, postMax);
        IReadOnlyDictionary<Direction, VoxelShape> arms = new Dictionary<Direction, VoxelShape>
        {
            [Direction.NORTH] = Shapes.Box(armMin, armBottom, 0.0, armMax, armTop, 0.5),
            [Direction.EAST] = Shapes.Box(0.5, armBottom, armMin, 1.0, armTop, armMax),
            [Direction.SOUTH] = Shapes.Box(armMin, armBottom, 0.5, armMax, armTop, 1.0),
            [Direction.WEST] = Shapes.Box(0.0, armBottom, armMin, 0.5, armTop, armMax)
        };

        return StateDefinition.PossibleStates.ToDictionary(
            static state => state,
            state =>
            {
                VoxelShape shape = post;
                foreach (Direction direction in HORIZONTAL_DIRECTIONS)
                {
                    if (state.GetValue(PROPERTY_BY_DIRECTION[direction]))
                        shape = Shapes.Or(shape, arms[direction]);
                }

                return shape;
            });
    }
}
