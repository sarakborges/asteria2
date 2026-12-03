using Asteria.Core;

namespace Asteria.Content.Blocks;

/// <summary>
/// Axis-oriented full-cube block behavior shared by quartz pillars and other column blocks.
/// </summary>
public sealed class PillarBlock : RotatedPillarBlock
{
    public PillarBlock(BlockProperties properties)
        : base(properties)
    {
    }
}
