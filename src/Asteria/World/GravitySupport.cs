using Asteria.Content.Blocks;
using Asteria.Core;

namespace Asteria.World;

/// <summary>
/// Read-only support and landing-position queries for gravity-affected blocks.
/// FallingBlock.TryFall applies the resulting move through WorldGenLevel.
/// </summary>
public static class GravitySupport
{
    public static bool ShouldFall(BlockGetter level, BlockPos position)
    {
        ArgumentNullException.ThrowIfNull(level);
        ArgumentNullException.ThrowIfNull(position);

        return position.GetY() >= level.GetMinY() &&
               FallingBlock.IsFree(level.GetBlockState(position.Below()));
    }

    public static BlockPos FindLandingPosition(BlockGetter level, BlockPos position)
    {
        ArgumentNullException.ThrowIfNull(level);
        ArgumentNullException.ThrowIfNull(position);

        BlockPos landingPosition = position;
        while (landingPosition.GetY() > level.GetMinY())
        {
            BlockPos below = landingPosition.Below();
            if (!FallingBlock.IsFree(level.GetBlockState(below)))
                break;

            landingPosition = below;
        }

        return landingPosition;
    }
}
