using Asteria.Core;
using Asteria.World.LevelGen;

namespace Asteria.World.Ticks;

/// <summary>
/// Implemented by fluids that can process their own scheduled world update.
/// </summary>
public interface IFluidTickHandler
{
    bool ExecuteScheduledTick(WorldGenLevel level, BlockPos position);
}
