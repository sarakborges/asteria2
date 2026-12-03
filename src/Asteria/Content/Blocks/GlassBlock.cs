namespace Asteria.Content.Blocks;

/// <summary>
/// Vanilla glass block, using the shared transparent-block rendering and skylight behavior.
/// </summary>
public sealed class GlassBlock : TransparentBlock
{
    public GlassBlock(BlockProperties properties)
        : base(properties)
    {
    }
}
