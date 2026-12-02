using BuiltInFluids = Asteria.Content.Fluids.Fluids;
using Asteria.Content.Blocks.StateProperties;
using Asteria.Core;
using Asteria.World.LevelGen;

namespace Asteria.Content.Blocks;

/// <summary>
/// Shared fluid scheduling for waterlogged block neighbour updates.
/// </summary>
public static class BlockFluidTicks
{
    public static void ScheduleWaterTickIfNeeded(
        BlockState state,
        WorldGenLevel level,
        BlockPos position)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(level);
        ArgumentNullException.ThrowIfNull(position);

        if (state.Definition.Properties.Contains(BlockStateProperties.WATERLOGGED) &&
            state.GetValue(BlockStateProperties.WATERLOGGED))
        {
            level.ScheduleFluidTick(position, BuiltInFluids.WATER, delay: BuiltInFluids.WATER.GetTickDelay(level));
        }
    }
}
