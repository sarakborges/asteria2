using Asteria.Core;
using Asteria.World.LevelGen;

namespace Asteria.World.Ticks;

/// <summary>
/// Implemented by blocks with executable scheduled-tick behavior.
/// </summary>
public interface IBlockTickHandler
{
    bool ExecuteScheduledTick(WorldGenLevel level, BlockPos position);
}
