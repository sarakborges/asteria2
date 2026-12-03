using Asteria.Content.Blocks;
using Asteria.Content.Materials;
using Asteria.Core;
using Asteria.Core.Shapes;
using Asteria.World;

internal static class TransparentBlockChecks
{
    private sealed class ProbeTransparentBlock : TransparentBlock
    {
        public ProbeTransparentBlock()
            : base(BlockProperties.Of().NoOcclusion(), createIntrusiveRegistryHolder: false)
        {
        }
    }

    public static void Run()
    {
        var transparent = new ProbeTransparentBlock();
        BlockState state = transparent.DefaultState;

        Block glass = Blocks.GLASS;
        BlockState glassState = glass.DefaultState;
        Require(
            glass is GlassBlock && glass is TransparentBlock &&
            glass.StateDefinition.PossibleStates.Count == 1 &&
            ReferenceEquals(glass.GetDefaultMapColor(), MapColor.NONE) &&
            glassState.DestroySpeed == 0.3f &&
            glass.ExplosionResistance == 0.3f &&
            !glassState.RequiresCorrectToolForDrops &&
            !glass.Properties.IgnitedByLavaValue &&
            glass.Properties.HasCollisionValue &&
            !glass.Properties.CanOccludeValue,
            "Glass must remain a full-collision transparent block with map color NONE, 0.3 hardness/resistance and no tool requirement.");

        Require(
            glass.GetVisualShape(glassState, EmptyBlockGetter.Instance, BlockPos.Zero).IsEmpty() &&
            glass.GetShadeBrightness(glassState, EmptyBlockGetter.Instance, BlockPos.Zero) == 1.0f &&
            glass.PropagatesSkylightDown(glassState) &&
            glass.SkipRendering(glassState, glassState, Direction.NORTH),
            "Glass must preserve empty visual shape, full shade brightness, skylight propagation and same-block face suppression.");

        Require(
            transparent.GetVisualShape(state, EmptyBlockGetter.Instance, BlockPos.Zero).IsEmpty(),
            "Transparent blocks must contribute an empty visual shape.");

        Require(
            transparent.GetShadeBrightness(state, EmptyBlockGetter.Instance, BlockPos.Zero) == 1.0f &&
            transparent.PropagatesSkylightDown(state),
            "Transparent blocks must use full shade brightness and propagate skylight downward.");

        Require(
            transparent.SkipRendering(state, state, Direction.NORTH),
            "Transparent blocks must preserve same-block face suppression inherited from HalfTransparentBlock.");
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
