using Asteria.Content.Blocks;
using Asteria.Content.Materials;

internal static class PoplarPlanksChecks
{
    public static void Run()
    {
        Block planks = Blocks.POPLAR_PLANKS;
        Require(
            planks.StateDefinition.PossibleStates.Count == 1 &&
            ReferenceEquals(planks.GetDefaultMapColor(), MapColor.COLOR_LIGHT_GRAY) &&
            planks.GetDefaultDestroyTime() == 2.0f &&
            planks.Properties.ExplosionResistanceValue == 3.0f &&
            planks.Properties.IgnitedByLavaValue,
            "Poplar planks must use the light-gray map color, 2/3 strength and flammable wood properties.");
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
