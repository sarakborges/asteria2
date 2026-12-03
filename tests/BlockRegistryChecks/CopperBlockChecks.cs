using Asteria.Content.Blocks;
using Asteria.Content.Materials;

internal static class CopperBlockChecks
{
    public static void Run()
    {
        Block copperBlock = Blocks.COPPER_BLOCK;
        Block exposedCopper = Blocks.EXPOSED_COPPER;
        Block weatheredCopper = Blocks.WEATHERED_COPPER;
        Block oxidizedCopper = Blocks.OXIDIZED_COPPER;
        Block waxedCopper = Blocks.WAXED_COPPER_BLOCK;
        Block waxedExposedCopper = Blocks.WAXED_EXPOSED_COPPER;
        Block waxedWeatheredCopper = Blocks.WAXED_WEATHERED_COPPER;
        Block waxedOxidizedCopper = Blocks.WAXED_OXIDIZED_COPPER;
        Block[] registeredCopperBlocks = [copperBlock, exposedCopper, weatheredCopper, oxidizedCopper, waxedCopper, waxedExposedCopper, waxedWeatheredCopper, waxedOxidizedCopper];

        Require(
            registeredCopperBlocks.All(static block =>
                block.StateDefinition.PossibleStates.Count == 1 &&
                block.GetDefaultDestroyTime() == 3.0f &&
                block.DefaultState.RequiresCorrectToolForDrops &&
                block.DefaultState.CanOcclude),
            "Copper full blocks must preserve their single-state solid geometry and 3/6 tool-required mining properties.");

        Require(
            ReferenceEquals(copperBlock.GetDefaultMapColor(), MapColor.COLOR_ORANGE) &&
            ReferenceEquals(exposedCopper.GetDefaultMapColor(), MapColor.TERRACOTTA_LIGHT_GRAY) &&
            ReferenceEquals(weatheredCopper.GetDefaultMapColor(), MapColor.WARPED_STEM) &&
            ReferenceEquals(oxidizedCopper.GetDefaultMapColor(), MapColor.WARPED_NYLIUM) &&
            ReferenceEquals(waxedCopper.GetDefaultMapColor(), MapColor.COLOR_ORANGE) &&
            ReferenceEquals(waxedExposedCopper.GetDefaultMapColor(), MapColor.TERRACOTTA_LIGHT_GRAY) &&
            ReferenceEquals(waxedWeatheredCopper.GetDefaultMapColor(), MapColor.WARPED_STEM) &&
            ReferenceEquals(waxedOxidizedCopper.GetDefaultMapColor(), MapColor.WARPED_NYLIUM),
            "The exposed copper full block must use the exposed-stage map color.");
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
