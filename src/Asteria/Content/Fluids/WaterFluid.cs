using Asteria.Content.Blocks;
using Asteria.World;

namespace Asteria.Content.Fluids;

/// <summary>The source water fluid and shared behavior for flowing water.</summary>
public class WaterFluid : SourceFluid
{
    public override Fluid GetFlowing() => Fluids.FLOWING_WATER;

    public override Fluid GetSource() => Fluids.WATER;

    public override int GetTickDelay(BlockGetter level) => 5;

    protected override bool CanConvertToSource(BlockGetter level) => true;

    public override int GetDropOff(BlockGetter level) => 1;

    public override int GetSlopeFindDistance(BlockGetter level) => 4;

    public override BlockState CreateLegacyBlock(FluidState state) =>
        Blocks.WATER.DefaultState.SetValue(
            LiquidBlock.LEVEL,
            FlowingFluid.GetLegacyLevel(state));

    public override bool IsSame(Fluid other) =>
        other is WaterFluid;
}
