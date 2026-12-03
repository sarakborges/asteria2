using Asteria.Content.Blocks;
using Asteria.Content.Materials;

internal static class CopperChiseledBlockChecks
{
    public static void Run()
    {
        Block chiseledCopper = Blocks.CHISELED_COPPER;
        Require(
            chiseledCopper.StateDefinition.PossibleStates.Count == 1 &&
            ReferenceEquals(chiseledCopper.GetDefaultMapColor(), MapColor.COLOR_ORANGE) &&
            chiseledCopper.GetDefaultDestroyTime() == Blocks.COPPER_BLOCK.GetDefaultDestroyTime() &&
            chiseledCopper.DefaultState.RequiresCorrectToolForDrops &&
            chiseledCopper.DefaultState.CanOcclude,
            "Chiseled copper must be a single-state solid block with copied copper-block mining properties and map color.");
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
