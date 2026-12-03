namespace Asteria.Content.Blocks;

/// <summary>
/// Vanilla glow lichen's six-face attachment and waterlogging block.
/// Fertilizer spreading remains outside the generic block-state implementation.
/// </summary>
public sealed class GlowLichenBlock : MultifaceBlock
{
    public GlowLichenBlock(BlockProperties properties)
        : base(properties)
    {
    }
}
