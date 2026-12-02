using Asteria.Content.Blocks;

namespace Asteria.Content.Fluids;

/// <summary>Non-source water states with levels from one through eight.</summary>
public sealed class FlowingWaterFluid : WaterFluid
{
    protected override void CreateFluidStateDefinition(StateDefinitionBuilder<Fluid, FluidState> builder)
    {
        base.CreateFluidStateDefinition(builder);
        builder.Add(LEVEL);
    }

    public override bool IsSource(FluidState state) => false;

    public override int GetAmount(FluidState state) => state.GetValue(LEVEL);
}
