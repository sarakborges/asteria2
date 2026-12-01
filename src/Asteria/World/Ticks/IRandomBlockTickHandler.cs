using Asteria.Core;
using Asteria.World.LevelGen;

namespace Asteria.World.Ticks;

public readonly record struct RandomBlockTick(
    BlockPos Position,
    int BlockLight,
    bool WaterEvaporates);

/// <summary>
/// Implemented by blocks with executable random-tick behavior.
/// </summary>
public interface IRandomBlockTickHandler
{
    bool ExecuteRandomTick(WorldGenLevel level, RandomBlockTick tick);
}
