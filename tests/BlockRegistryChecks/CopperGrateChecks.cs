using Asteria.Content.Blocks;
using Asteria.Content.Materials;
using Asteria.Core;
using Asteria.World;

internal static class CopperGrateChecks
{
    public static void Run()
    {
        WaterloggedTransparentBlock grate = Blocks.COPPER_GRATE as WaterloggedTransparentBlock ??
            throw new InvalidOperationException("Copper grate must use WaterloggedTransparentBlock.");
        WaterloggedTransparentBlock exposedGrate = Blocks.EXPOSED_COPPER_GRATE as WaterloggedTransparentBlock ??
            throw new InvalidOperationException("Exposed copper grate must use WaterloggedTransparentBlock.");
        WaterloggedTransparentBlock weatheredGrate = Blocks.WEATHERED_COPPER_GRATE as WaterloggedTransparentBlock ??
            throw new InvalidOperationException("Weathered copper grate must use WaterloggedTransparentBlock.");
        WaterloggedTransparentBlock oxidizedGrate = Blocks.OXIDIZED_COPPER_GRATE as WaterloggedTransparentBlock ??
            throw new InvalidOperationException("Oxidized copper grate must use WaterloggedTransparentBlock.");
        WaterloggedTransparentBlock waxedGrate = Blocks.WAXED_COPPER_GRATE as WaterloggedTransparentBlock ??
            throw new InvalidOperationException("Waxed copper grate must use WaterloggedTransparentBlock.");
        WaterloggedTransparentBlock waxedExposedGrate = Blocks.WAXED_EXPOSED_COPPER_GRATE as WaterloggedTransparentBlock ??
            throw new InvalidOperationException("Waxed exposed copper grate must use WaterloggedTransparentBlock.");
        WaterloggedTransparentBlock waxedWeatheredGrate = Blocks.WAXED_WEATHERED_COPPER_GRATE as WaterloggedTransparentBlock ??
            throw new InvalidOperationException("Waxed weathered copper grate must use WaterloggedTransparentBlock.");
        WaterloggedTransparentBlock waxedOxidizedGrate = Blocks.WAXED_OXIDIZED_COPPER_GRATE as WaterloggedTransparentBlock ??
            throw new InvalidOperationException("Waxed oxidized copper grate must use WaterloggedTransparentBlock.");

        WaterloggedTransparentBlock[] registeredGrates = [grate, exposedGrate, weatheredGrate, oxidizedGrate, waxedGrate, waxedExposedGrate, waxedWeatheredGrate, waxedOxidizedGrate];
        Require(
            registeredGrates.All(static block =>
                block.StateDefinition.PossibleStates.Count == 2 &&
                !block.DefaultState.GetValue(WaterloggedTransparentBlock.WATERLOGGED)),
            "Every copper grate stage must expose dry and waterlogged states and default to dry.");

        Require(
            ReferenceEquals(grate.GetDefaultMapColor(), MapColor.COLOR_ORANGE) &&
            grate.GetDefaultDestroyTime() == 3.0f &&
            grate.DefaultState.RequiresCorrectToolForDrops &&
            !grate.DefaultState.CanOcclude &&
            ReferenceEquals(exposedGrate.GetDefaultMapColor(), MapColor.TERRACOTTA_LIGHT_GRAY) &&
            ReferenceEquals(weatheredGrate.GetDefaultMapColor(), MapColor.WARPED_STEM) &&
            ReferenceEquals(oxidizedGrate.GetDefaultMapColor(), MapColor.WARPED_NYLIUM) &&
            ReferenceEquals(waxedGrate.GetDefaultMapColor(), MapColor.COLOR_ORANGE) &&
            ReferenceEquals(waxedExposedGrate.GetDefaultMapColor(), MapColor.TERRACOTTA_LIGHT_GRAY) &&
            ReferenceEquals(waxedWeatheredGrate.GetDefaultMapColor(), MapColor.WARPED_STEM) &&
            ReferenceEquals(waxedOxidizedGrate.GetDefaultMapColor(), MapColor.WARPED_NYLIUM),
            "Copper grates must preserve 3/6 strength, correct-tool drops and no occlusion while using their stage map colors.");

        Require(
            !grate.DefaultState.IsRedstoneConductor(EmptyBlockGetter.Instance, BlockPos.Zero) &&
            !grate.DefaultState.IsSuffocating(EmptyBlockGetter.Instance, BlockPos.Zero) &&
            !grate.DefaultState.IsViewBlocking(
                EmptyBlockGetter.Instance,
                BlockPos.Zero,
                new AABB(0.0, 0.0, 0.0, 1.0, 1.0, 1.0)),
            "The copper grate must not conduct redstone, suffocate or block the view.");

        Require(
            grate.DefaultState.IsCollisionShapeFullBlock(EmptyBlockGetter.Instance, BlockPos.Zero) &&
            grate.GetVisualShape(grate.DefaultState, EmptyBlockGetter.Instance, BlockPos.Zero).IsEmpty(),
            "The grate must retain full collision while exposing an empty visual shape.");
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
