using Asteria.Content.Blocks;

namespace Asteria.Content.Fluids;

/// <summary>Non-source lava states with levels from one through eight.</summary>
public sealed class FlowingLavaFluid : LavaFluid
{
    protected override void CreateFluidStateDefinition(StateDefinitionBuilder<Fluid, FluidState> builder)
    {
        base.CreateFluidStateDefinition(builder);
        builder.Add(LEVEL);
    }

    public override bool IsSource(FluidState state) => false;

    public override int GetAmount(FluidState state) => state.GetValue(LEVEL);
}
