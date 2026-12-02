namespace Asteria.Content.Fluids;

/// <summary>
/// Common marker and source-state behavior for still water and lava fluid types.
/// </summary>
public abstract class SourceFluid : FlowingFluid
{
    protected SourceFluid()
    {
    }

    public override bool IsSource(FluidState state) => true;

    public override int GetAmount(FluidState state) => FluidState.AmountFull;
}
