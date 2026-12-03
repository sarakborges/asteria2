using Asteria.Content.Blocks;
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
