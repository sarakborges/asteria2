using Asteria.Core;
using Asteria.World;

namespace Asteria.Content.Blocks;

/// <summary>
/// Falling block with a fixed dust-particle color.
/// </summary>
public class ColoredFallingBlock : FallingBlock
{
    private readonly int _dustColor;

    public ColoredFallingBlock(int dustColor, BlockProperties properties)
        : base(properties)
    {
        _dustColor = dustColor;
    }

    public override int GetDustColor(BlockState state, BlockGetter level, BlockPos position) =>
        _dustColor;
}
