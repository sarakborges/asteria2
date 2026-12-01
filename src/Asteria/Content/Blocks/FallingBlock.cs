using Asteria.Core;
using Asteria.World;
using Asteria.World.LevelGen;
using Asteria.World.Ticks;

namespace Asteria.Content.Blocks;

/// <summary>
/// Shared gravity-block classification and settlement behavior. SimpleBlockFeature persists
/// a scheduled tick for unsupported states; OverworldWorld dispatches those ticks to TryFall.
/// </summary>
public abstract class FallingBlock : Block, IBlockTickHandler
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

        return ReferenceEquals(level.GetBlockState(position).Block, this) &&
               GravitySupport.ShouldFall(level, position);
    }

    public virtual int GetDelayAfterPlace() => 2;

    public bool ExecuteScheduledTick(WorldGenLevel level, BlockPos position) =>
        TryFall(level, position);

    public bool TryFall(WorldGenLevel level, BlockPos position)
    {
        ArgumentNullException.ThrowIfNull(level);
        ArgumentNullException.ThrowIfNull(position);

        if (!ShouldFall(level, position))
            return false;

        BlockPos landingPosition = GravitySupport.FindLandingPosition(level, position);
        if (landingPosition.Equals(position) ||
            !level.EnsureCanWrite(position) ||
            !level.EnsureCanWrite(landingPosition))
        {
            return false;
        }

        BlockState fallingState = level.GetBlockState(position);
        if (!level.SetBlock(landingPosition, fallingState, updateFlags: 2))
            return false;

        return level.SetBlock(position, Blocks.AIR.DefaultState, updateFlags: 2);
    }

    public abstract int GetDustColor(BlockState state, BlockGetter level, BlockPos position);
}
