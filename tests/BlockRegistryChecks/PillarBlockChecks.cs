using Asteria.Content.Blocks;
using Asteria.Content.Blocks.StateProperties;
using Asteria.Content.Materials;
using Asteria.Core;

internal static class PillarBlockChecks
{
    public static void Run()
    {
        Block pillar = Blocks.QUARTZ_PILLAR;
        BlockState vertical = pillar.DefaultState;
        BlockState alongX = vertical.SetValue(PillarBlock.AXIS, Direction.Axis.X);
        BlockState alongZ = vertical.SetValue(PillarBlock.AXIS, Direction.Axis.Z);

        Require(
            pillar is PillarBlock &&
            pillar.StateDefinition.Properties.Count == 1 &&
            pillar.StateDefinition.PossibleStates.Count == 3 &&
            vertical.GetValue(PillarBlock.AXIS) == Direction.Axis.Y,
            "Pillar blocks must expose three axis states and default to the vertical Y axis.");

        Require(
            vertical.Rotate(Rotation.CLOCKWISE_90).GetValue(PillarBlock.AXIS) == Direction.Axis.Y &&
            alongX.Rotate(Rotation.CLOCKWISE_90).GetValue(PillarBlock.AXIS) == Direction.Axis.Z &&
            alongZ.Rotate(Rotation.CLOCKWISE_90).GetValue(PillarBlock.AXIS) == Direction.Axis.X &&
            alongX.Rotate(Rotation.CLOCKWISE_180).GetValue(PillarBlock.AXIS) == Direction.Axis.X,
            "Pillar rotation must preserve Y and swap the horizontal X/Z axes for quarter turns.");

        Require(
            alongX.Mirror(Mirror.FRONT_BACK).GetValue(PillarBlock.AXIS) == Direction.Axis.X &&
            alongZ.Mirror(Mirror.LEFT_RIGHT).GetValue(PillarBlock.AXIS) == Direction.Axis.Z,
            "Pillar mirroring must preserve the unoriented axis.");

        Require(
            ReferenceEquals(pillar.GetDefaultMapColor(), MapColor.QUARTZ) &&
            vertical.DestroySpeed == 0.8f &&
            vertical.RequiresCorrectToolForDrops &&
            pillar.ExplosionResistance == 0.8f,
            "Quartz pillar must retain quartz map color, 0.8 hardness/resistance and pickaxe drop requirement.");
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
