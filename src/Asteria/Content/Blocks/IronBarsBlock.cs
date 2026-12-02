using Asteria.Content.Blocks.StateProperties;
using Asteria.Core;
using Asteria.Core.Shapes;
using Asteria.World;
using Asteria.World.LevelGen;

namespace Asteria.Content.Blocks;

/// <summary>
/// Thin iron-bar cross block with vanilla directional connections and waterlogging.
/// </summary>
public sealed class IronBarsBlock : CrossCollisionBlock
{
    public IronBarsBlock(BlockProperties properties)
        : this(properties, createIntrusiveRegistryHolder: true)
    {
    }

    internal IronBarsBlock(BlockProperties properties, bool createIntrusiveRegistryHolder)
        : base(
            postWidth: 2.0f / 16.0f,
            postHeight: 1.0f,
            wallWidth: 2.0f / 16.0f,
            wallHeight: 1.0f,
            collisionHeight: 1.0f,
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
        ArgumentNullException.ThrowIfNull(level);
        ArgumentNullException.ThrowIfNull(position);

        BlockPos north = position.North();
        BlockPos east = position.East();
        BlockPos south = position.South();
        BlockPos west = position.West();

        BlockState northState = level.GetBlockState(north);
        BlockState eastState = level.GetBlockState(east);
        BlockState southState = level.GetBlockState(south);
        BlockState westState = level.GetBlockState(west);

        return DefaultState
            .SetValue(NORTH, AttachesTo(northState, northState.IsFaceSturdy(level, north, Direction.SOUTH)))
            .SetValue(EAST, AttachesTo(eastState, eastState.IsFaceSturdy(level, east, Direction.WEST)))
            .SetValue(SOUTH, AttachesTo(southState, southState.IsFaceSturdy(level, south, Direction.NORTH)))
            .SetValue(WEST, AttachesTo(westState, westState.IsFaceSturdy(level, west, Direction.EAST)))
            .SetValue(WATERLOGGED, waterlogged);
    }

    public BlockState UpdateConnection(
        BlockState state,
        BlockGetter level,
        BlockPos position,
        Direction direction)
    {
        ArgumentNullException.ThrowIfNull(level);
        ArgumentNullException.ThrowIfNull(position);
        ArgumentNullException.ThrowIfNull(direction);

        if (!direction.GetAxis().IsHorizontal())
            return state;

        BlockPos neighbourPosition = position.Relative(direction);
        BlockState neighbour = level.GetBlockState(neighbourPosition);
        bool faceSolid = neighbour.IsFaceSturdy(level, neighbourPosition, direction.GetOpposite());

        return state.SetValue(
            PROPERTY_BY_DIRECTION[direction],
            AttachesTo(neighbour, faceSolid));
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
        Direction directionToNeighbour) =>
        directionToNeighbour.GetAxis().IsHorizontal()
            ? UpdateConnection(state, level, position, directionToNeighbour)
            : state;

    public bool AttachesTo(BlockState state, bool faceSolid) =>
        (!Block.IsExceptionForConnection(state) && faceSolid) ||
        state.Block is IronBarsBlock ||
        state.Is(BlockTags.Walls);

    public override VoxelShape GetVisualShape(BlockState state, BlockGetter level, BlockPos position) =>
        Shapes.Empty();

    public override bool SkipRendering(
        BlockState state,
        BlockState neighbourState,
        Direction direction)
    {
        if (neighbourState.Is(this) ||
            neighbourState.Is(BlockTags.Bars) &&
            state.Is(BlockTags.Bars) &&
            neighbourState.Definition.Properties.Contains(PROPERTY_BY_DIRECTION[direction.GetOpposite()]))
        {
            if (!direction.GetAxis().IsHorizontal())
                return true;

            return state.GetValue(PROPERTY_BY_DIRECTION[direction]) &&
                   neighbourState.GetValue(PROPERTY_BY_DIRECTION[direction.GetOpposite()]);
        }

        return base.SkipRendering(state, neighbourState, direction);
    }
}
