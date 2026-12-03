using Asteria.Content.Blocks;
using Asteria.Content.Materials;
using Asteria.Core;

internal static class CopperGrateChecks
{
    public static void Run()
    {
        WaterloggedTransparentBlock grate = Blocks.COPPER_GRATE as WaterloggedTransparentBlock ??
            throw new InvalidOperationException("Copper grate must use WaterloggedTransparentBlock.");

        Require(
            grate.StateDefinition.PossibleStates.Count == 2 &&
            !grate.DefaultState.GetValue(WaterloggedTransparentBlock.WATERLOGGED),
            "The copper grate must expose two waterlogging states and default to dry.");

        Require(
            ReferenceEquals(grate.GetDefaultMapColor(), MapColor.COLOR_ORANGE) &&
            grate.GetDefaultDestroyTime() == 3.0f &&
            grate.DefaultState.RequiresCorrectToolForDrops &&
            !grate.DefaultState.CanOcclude,
            "The base copper grate must use copper map color, 3/6 hardness/resistance, correct-tool drops and no occlusion.");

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
}
