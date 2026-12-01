using Asteria.Content.Materials;
using Asteria.World;

namespace Asteria.Content.Blocks;

public sealed class SandBlock : FallingBlock
{
    public SandBlock(BlockProperties properties)
        : base(properties)
    {
    }

    public override int GetDustColor(BlockState state, BlockGetter level, BlockPos position) =>
        MapColor.SAND.Col;
}
