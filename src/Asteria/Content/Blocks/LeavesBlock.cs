using Asteria.Content.Blocks.StateProperties;
using Asteria.Content.Fluids;
using Asteria.Core;
using Asteria.Core.Shapes;
using Asteria.World;
using Asteria.World.LevelGen;
using Asteria.World.Ticks;

namespace Asteria.Content.Blocks;

/// <summary>
/// Leaf distance, persistence, waterlogging and decay classification.
/// Random ticks execute through the local dispatcher; item drops are excluded.
/// </summary>
public sealed class LeavesBlock : Block, IBlockTickHandler, IRandomBlockTickHandler
{
    public static readonly IntegerProperty DISTANCE = BlockStateProperties.DISTANCE;
    public static readonly BooleanProperty PERSISTENT = BlockStateProperties.PERSISTENT;
    public static readonly BooleanProperty WATERLOGGED = BlockStateProperties.WATERLOGGED;

    private static readonly Direction[] DISTANCE_DIRECTIONS =
    [
        Direction.DOWN,
        Direction.UP,
        Direction.NORTH,
        Direction.SOUTH,
        Direction.WEST,
        Direction.EAST
    ];

    public LeavesBlock(BlockProperties properties)
        : this(properties, createIntrusiveRegistryHolder: true)
    {
    }

    internal LeavesBlock(BlockProperties properties, bool createIntrusiveRegistryHolder)
        : base(properties, createIntrusiveRegistryHolder)
    {
        RegisterDefaultState(
            DefaultState
                .SetValue(DISTANCE, 7)
                .SetValue(PERSISTENT, false)
                .SetValue(WATERLOGGED, false));
    }

    protected override void CreateBlockStateDefinition(StateDefinitionBuilder builder)
    {
        builder.Add(DISTANCE);
        builder.Add(PERSISTENT);
        builder.Add(WATERLOGGED);
    }

    public override VoxelShape GetBlockSupportShape(
        BlockState state,
        BlockGetter level,
        BlockPos position) =>
        Shapes.Empty();

    public override int GetLightDampening(BlockState state) => 1;

    public BlockState CreatePlacementState(bool persistent, bool waterlogged) =>
        DefaultState
            .SetValue(DISTANCE, 7)
            .SetValue(PERSISTENT, persistent)
            .SetValue(WATERLOGGED, waterlogged);

    public override bool IsRandomlyTickingState(BlockState state) =>
        ShouldDecay(state);

    public bool ShouldDecay(BlockState state) =>
        state.GetValue(DISTANCE) == 7 && !state.GetValue(PERSISTENT);

    public bool ShouldScheduleDistanceUpdate(BlockState state, BlockState neighbourState)
    {
        int distanceFromNeighbour = GetDistanceAt(neighbourState) + 1;
        return distanceFromNeighbour != 1 ||
               state.GetValue(DISTANCE) != distanceFromNeighbour;
    }

    public BlockState UpdateShape(
        BlockState state,
        WorldGenLevel level,
        BlockPos position,
        BlockState neighbourState)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(level);
        ArgumentNullException.ThrowIfNull(position);
        ArgumentNullException.ThrowIfNull(neighbourState);
        BlockFluidTicks.ScheduleWaterTickIfNeeded(state, level, position);
        ScheduleDistanceUpdate(level, position, state, neighbourState);
        return state;
    }

    public override BlockState UpdateShape(
        BlockState state,
        WorldGenLevel level,
        BlockPos position,
        Direction directionToNeighbour,
        BlockState neighbourState)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(level);
        ArgumentNullException.ThrowIfNull(position);
        ArgumentNullException.ThrowIfNull(directionToNeighbour);
        ArgumentNullException.ThrowIfNull(neighbourState);
        return UpdateShape(state, level, position, neighbourState);
    }

    public void ScheduleDistanceUpdate(
        WorldGenLevel level,
        BlockPos position,
        BlockState state,
        BlockState neighbourState)
    {
        ArgumentNullException.ThrowIfNull(level);
        ArgumentNullException.ThrowIfNull(position);
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(neighbourState);

        if (ShouldScheduleDistanceUpdate(state, neighbourState))
            level.ScheduleBlockTick(position, this, delay: 1);
    }

    public bool ExecuteRandomTick(WorldGenLevel level, RandomBlockTick tick)
    {
        BlockState state = level.GetBlockState(tick.Position);
        if (!ReferenceEquals(state.Block, this) || !ShouldDecay(state))
            return false;

        return level.SetBlock(tick.Position, Blocks.AIR.DefaultState, updateFlags: 3);
    }

    public bool ExecuteScheduledTick(WorldGenLevel level, BlockPos position)
    {
        ArgumentNullException.ThrowIfNull(level);
        ArgumentNullException.ThrowIfNull(position);

        BlockState state = level.GetBlockState(position);
        if (!ReferenceEquals(state.Block, this))
            return false;

        BlockState updated = UpdateDistance(state, level, position);
        if (updated.GetValue(DISTANCE) == state.GetValue(DISTANCE))
            return false;

        return level.SetBlock(position, updated, updateFlags: 3);
    }

    public BlockState UpdateDistance(BlockState state, BlockGetter level, BlockPos position)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(level);
        ArgumentNullException.ThrowIfNull(position);

        int newDistance = 7;
        foreach (Direction direction in DISTANCE_DIRECTIONS)
        {
            newDistance = Math.Min(
                newDistance,
                GetDistanceAt(level.GetBlockState(position.Relative(direction))) + 1);
            if (newDistance == 1)
                break;
        }

        return state.SetValue(DISTANCE, newDistance);
    }

    public static int? GetOptionalDistanceAt(BlockState state)
    {
        ArgumentNullException.ThrowIfNull(state);

        if (state.Is(BlockTags.PreventsNearbyLeafDecay))
            return 0;

        return state.Definition.Properties.Contains(DISTANCE)
            ? state.GetValue(DISTANCE)
            : null;
    }

    public static int GetDistanceAt(BlockState state) =>
        GetOptionalDistanceAt(state) ?? 7;
}
