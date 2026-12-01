using Asteria.Core;
using Asteria.World;

namespace Asteria.Content.Blocks;

/// <summary>
/// Shared gravity-block classification and fall-space rules. Entity spawning and scheduled
/// world ticks are handled by the local-server simulation layer.
/// </summary>
public abstract class FallingBlock : Block
{
    protected FallingBlock(BlockProperties properties)
        : base(properties)
    {
    }

    public static bool IsFree(BlockState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        return state.IsAir ||
               state.Is(BlockTags.Fire) ||
               state.IsLiquid ||
               state.CanBeReplaced();
    }

    public bool ShouldFall(BlockGetter level, BlockPos position)
    {
        ArgumentNullException.ThrowIfNull(level);
        ArgumentNullException.ThrowIfNull(position);

        return position.GetY() >= level.GetMinY() &&
               IsFree(level.GetBlockState(position.Below()));
    }

    public virtual int GetDelayAfterPlace() => 2;

    public abstract int GetDustColor(BlockState state, BlockGetter level, BlockPos position);
}
