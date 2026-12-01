using Asteria.Content.Blocks.StateProperties;
using Asteria.Core;
using Asteria.Core.Shapes;
using Asteria.World;

namespace Asteria.Content.Blocks;

/// <summary>
/// Four-way fence connections, gate alignment and waterlogging.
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

    public FenceBlock(BlockProperties properties)
        : this(properties, createIntrusiveRegistryHolder: true)
    {
    }

    internal FenceBlock(BlockProperties properties, bool createIntrusiveRegistryHolder)
        : base(
            postWidth: 4.0f / 16.0f,
            postHeight: 24.0f / 16.0f,
            wallWidth: 3.0f / 16.0f,
            wallHeight: 24.0f / 16.0f,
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
        bool faceSolid = neighbourState.IsFaceSturdy(
            level,
            neighbourPosition,
            directionToNeighbour.GetOpposite());

        return state.SetValue(
            PROPERTY_BY_DIRECTION[directionToNeighbour],
            AttachesTo(neighbourState, faceSolid, directionToNeighbour));
    }

    public bool AttachesTo(
        BlockState neighbourState,
        bool faceSolid,
        Direction directionToNeighbour)
    {
        if (neighbourState.Block is FenceBlock)
            return true;

        if (neighbourState.Block is FenceGateBlock &&
            FenceGateBlock.ConnectsToDirection(
                neighbourState,
                directionToNeighbour.GetOpposite()))
        {
            return true;
        }

        return !neighbourState.Is(BlockTags.Leaves) && faceSolid;
    }

    public BlockState UpdateShape(
        BlockState state,
        BlockGetter level,
        BlockPos position,
        Direction directionToNeighbour)
    {
        if (directionToNeighbour.GetAxis() == Direction.Axis.Y)
            return state;

        return UpdateConnection(state, level, position, directionToNeighbour);
    }

    public override VoxelShape GetVisualShape(BlockState state, BlockGetter level, BlockPos position) =>
        Shapes.Empty;
}
