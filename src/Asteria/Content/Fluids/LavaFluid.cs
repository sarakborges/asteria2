using Asteria.World;

namespace Asteria.Content.Fluids;

/// <summary>The still/source lava fluid type used by world generation.</summary>
public sealed class LavaFluid : SourceFluid
{
    public override int GetTickDelay(BlockGetter level) => 30;
}
