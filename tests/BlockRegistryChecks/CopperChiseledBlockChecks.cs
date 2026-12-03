using Asteria.Content.Blocks;
using Asteria.Content.Materials;

internal static class CopperChiseledBlockChecks
{
    public static void Run()
    {
        Block chiseledCopper = Blocks.CHISELED_COPPER;
        Block exposedChiseledCopper = Blocks.EXPOSED_CHISELED_COPPER;
        Block weatheredChiseledCopper = Blocks.WEATHERED_CHISELED_COPPER;
        Block oxidizedChiseledCopper = Blocks.OXIDIZED_CHISELED_COPPER;
        Block waxedChiseledCopper = Blocks.WAXED_CHISELED_COPPER;
        Block waxedExposedChiseledCopper = Blocks.WAXED_EXPOSED_CHISELED_COPPER;
        Block waxedWeatheredChiseledCopper = Blocks.WAXED_WEATHERED_CHISELED_COPPER;
        Block waxedOxidizedChiseledCopper = Blocks.WAXED_OXIDIZED_CHISELED_COPPER;
        Block[] registeredChiseledCopper = [chiseledCopper, exposedChiseledCopper, weatheredChiseledCopper, oxidizedChiseledCopper, waxedChiseledCopper, waxedExposedChiseledCopper, waxedWeatheredChiseledCopper, waxedOxidizedChiseledCopper];
        Require(
            chiseledCopper.StateDefinition.PossibleStates.Count == 1 &&
            ReferenceEquals(chiseledCopper.GetDefaultMapColor(), MapColor.COLOR_ORANGE) &&
            registeredChiseledCopper.All(static block =>
                block.StateDefinition.PossibleStates.Count == 1 &&
                block.GetDefaultDestroyTime() == Blocks.COPPER_BLOCK.GetDefaultDestroyTime() &&
                block.DefaultState.RequiresCorrectToolForDrops &&
                block.DefaultState.CanOcclude) &&
            ReferenceEquals(exposedChiseledCopper.GetDefaultMapColor(), MapColor.TERRACOTTA_LIGHT_GRAY) &&
            ReferenceEquals(weatheredChiseledCopper.GetDefaultMapColor(), MapColor.WARPED_STEM) &&
            ReferenceEquals(oxidizedChiseledCopper.GetDefaultMapColor(), MapColor.WARPED_NYLIUM) &&
            ReferenceEquals(waxedChiseledCopper.GetDefaultMapColor(), MapColor.COLOR_ORANGE) &&
            ReferenceEquals(waxedExposedChiseledCopper.GetDefaultMapColor(), MapColor.TERRACOTTA_LIGHT_GRAY) &&
            ReferenceEquals(waxedWeatheredChiseledCopper.GetDefaultMapColor(), MapColor.WARPED_STEM) &&
            ReferenceEquals(waxedOxidizedChiseledCopper.GetDefaultMapColor(), MapColor.WARPED_NYLIUM),
            "Chiseled copper must be a single-state solid block with copied copper-block mining properties and map color.");
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
