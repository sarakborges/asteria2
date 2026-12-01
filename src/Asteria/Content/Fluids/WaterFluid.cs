using Asteria.World;

namespace Asteria.Content.Fluids;

/// <summary>The still/source water fluid type used by world generation.</summary>
public sealed class WaterFluid : SourceFluid
{
    public override int GetTickDelay(BlockGetter level) => 5;
}
