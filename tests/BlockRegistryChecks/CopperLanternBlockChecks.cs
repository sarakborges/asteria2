using Asteria.Content.Blocks;
using Asteria.Content.Materials;
using Asteria.Core;

internal static class CopperLanternBlockChecks
{
    public static void Run()
    {
        Block[] registeredLanterns = [Blocks.COPPER_LANTERN, Blocks.EXPOSED_COPPER_LANTERN, Blocks.WEATHERED_COPPER_LANTERN, Blocks.OXIDIZED_COPPER_LANTERN, Blocks.WAXED_COPPER_LANTERN, Blocks.WAXED_EXPOSED_COPPER_LANTERN, Blocks.WAXED_WEATHERED_COPPER_LANTERN, Blocks.WAXED_OXIDIZED_COPPER_LANTERN];

        Require(
            registeredLanterns.Length == 8 &&
            registeredLanterns.Distinct().Count() == 8,
            "All eight copper lantern variants must register as distinct block instances.");

        Require(
            registeredLanterns.All(static block =>
                block is LanternBlock &&
                block.StateDefinition.PossibleStates.Count == 4 &&
                !block.DefaultState.GetValue(LanternBlock.HANGING) &&
                !block.DefaultState.GetValue(LanternBlock.WATERLOGGED) &&
                ReferenceEquals(block.GetDefaultMapColor(), MapColor.METAL) &&
                block.Properties.ForceSolidOnValue &&
                block.Properties.DestroyTimeValue == 3.5f &&
                block.Properties.ExplosionResistanceValue == 3.5f &&
                block.Properties.LightEmissionValue(block.DefaultState) == 15 &&
                block.Properties.PushReactionValue == PushReaction.DESTROY &&
                !block.DefaultState.CanOcclude),
            "Copper lantern variants must keep the four vanilla states, metal map color, 3.5 strength, level-15 light and destroy push reaction.");
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
