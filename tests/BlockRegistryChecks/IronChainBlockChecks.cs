using Asteria.Content.Blocks;
using Asteria.Core;
using Asteria.Core.Shapes;
using Asteria.World;

internal static class IronChainBlockChecks
{
    public static void Run()
    {
        ChainBlock chain = Blocks.IRON_CHAIN as ChainBlock ??
            throw new InvalidOperationException("Iron chain must reuse the shared chain block implementation.");

        Require(
            chain.StateDefinition.PossibleStates.Count == 6 &&
            chain.DefaultState.GetValue(ChainBlock.AXIS) == Direction.Axis.Y &&
            !chain.DefaultState.GetValue(ChainBlock.WATERLOGGED),
            "Iron chain must expose three axis states and waterlogging, defaulting to dry and vertical.");

        Require(
            chain.Properties.ForceSolidOnValue &&
            chain.Properties.RequiresCorrectToolForDropsValue &&
            chain.Properties.DestroyTimeValue == 5.0f &&
            chain.Properties.ExplosionResistanceValue == 6.0f &&
            !chain.Properties.CanOccludeValue,
            "Iron chain must use force-solid, correct-tool drops, 5/6 strength and no occlusion.");

        AABB bounds = chain.GetShape(
            chain.DefaultState.SetValue(ChainBlock.AXIS, Direction.Axis.Z),
            EmptyBlockGetter.Instance,
            BlockPos.Zero).Bounds();

        Require(
            Math.Abs(bounds.MinX - 6.5 / 16.0) < 1.0E-6 &&
            Math.Abs(bounds.MaxX - 9.5 / 16.0) < 1.0E-6 &&
            Math.Abs(bounds.MinY - 6.5 / 16.0) < 1.0E-6 &&
            Math.Abs(bounds.MaxY - 9.5 / 16.0) < 1.0E-6 &&
            bounds.MinZ == 0.0 &&
            bounds.MaxZ == 1.0,
            "Iron chain must reuse the shared three-sixteenths chain geometry.");
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
