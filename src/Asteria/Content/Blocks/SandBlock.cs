namespace Asteria.Content.Blocks;

/// <summary>
/// Sand's colored falling-block type. Ambient sound behavior is excluded from Asteria.
/// </summary>
public sealed class SandBlock : ColoredFallingBlock
{
    public SandBlock(int dustColor, BlockProperties properties)
        : base(dustColor, properties)
    {
    }
}
