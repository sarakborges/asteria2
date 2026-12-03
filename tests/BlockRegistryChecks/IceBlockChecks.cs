using Asteria.Content.Blocks;
using Asteria.Core;

internal static class IceBlockChecks
{
    public static void Run()
    {
        Require(
            Blocks.ICE is IceBlock && Blocks.ICE.IsRandomlyTicking,
            "The registered ice block must use IceBlock and enable random ticks.");

        var ice = (IceBlock)Blocks.ICE;
        Require(
            ice.UseShapeForLightOcclusion(ice.DefaultState),
            "Ice must use its actual shape for light occlusion.");

        Require(
            ice.SkipRendering(ice.DefaultState, ice.DefaultState, Direction.UP) &&
            !ice.SkipRendering(ice.DefaultState, Blocks.STONE.DefaultState, Direction.UP),
            "Half-transparent blocks must hide shared faces against the same block only.");

        Require(
            !ice.ShouldMelt(blockLight: 11, lightDampening: 0) &&
            ice.ShouldMelt(blockLight: 12, lightDampening: 0) &&
            !ice.ShouldMelt(blockLight: 10, lightDampening: 1) &&
            ice.ShouldMelt(blockLight: 11, lightDampening: 1),
            "Ice must melt only when block light exceeds eleven minus light dampening.");

        Require(
            ice.GetMeltResult(waterEvaporates: false).Block == Blocks.WATER &&
            ice.GetMeltResult(waterEvaporates: true).IsAir,
            "Ice must melt into water unless the dimension evaporates water.");
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
