using Asteria.Content.Blocks;
using Asteria.World;

namespace Asteria.Content.Fluids;

/// <summary>The source lava fluid and shared behavior for flowing lava.</summary>
public class LavaFluid : SourceFluid
{
    public override Fluid GetFlowing() => Fluids.FLOWING_LAVA;

    public override Fluid GetSource() => Fluids.LAVA;

    public override int GetTickDelay(BlockGetter level) => 30;

    public override int GetDropOff(BlockGetter level) => 2;

    public override int GetSlopeFindDistance(BlockGetter level) => 2;

    public override BlockState CreateLegacyBlock(FluidState state) =>
        Blocks.LAVA.DefaultState.SetValue(
            LiquidBlock.LEVEL,
            FlowingFluid.GetLegacyLevel(state));

    public override bool IsSame(Fluid other) =>
        other is LavaFluid;
}
