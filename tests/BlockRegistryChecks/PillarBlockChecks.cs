using Asteria.Content.Blocks;
using Asteria.Content.Blocks.StateProperties;
using Asteria.Content.Materials;
using Asteria.Core;

internal static class PillarBlockChecks
{
    public static void Run()
    {
        Block[] pillars = [Blocks.QUARTZ_PILLAR, Blocks.PURPUR_PILLAR];
        foreach (Block registeredPillar in pillars)
        {
            Require(
                registeredPillar is PillarBlock &&
                registeredPillar.StateDefinition.PossibleStates.Count == 3 &&
                registeredPillar.DefaultState.GetValue(PillarBlock.AXIS) == Direction.Axis.Y,
                "Every axis-oriented pillar block must expose three states and default to Y.");
        }

        Block pillar = Blocks.QUARTZ_PILLAR;
        BlockState vertical = pillar.DefaultState;
        BlockState alongX = vertical.SetValue(PillarBlock.AXIS, Direction.Axis.X);
        BlockState alongZ = vertical.SetValue(PillarBlock.AXIS, Direction.Axis.Z);

        Require(
            pillar is PillarBlock &&
            pillar is RotatedPillarBlock &&
            pillar.StateDefinition.Properties.Count == 1 &&
            pillar.StateDefinition.PossibleStates.Count == 3 &&
            vertical.GetValue(PillarBlock.AXIS) == Direction.Axis.Y,
            "Pillar blocks must use the rotated-pillar base, expose three axis states and default to Y.");

        Require(
            vertical.Rotate(Rotation.CLOCKWISE_90).GetValue(PillarBlock.AXIS) == Direction.Axis.Y &&
            alongX.Rotate(Rotation.CLOCKWISE_90).GetValue(PillarBlock.AXIS) == Direction.Axis.Z &&
            alongZ.Rotate(Rotation.CLOCKWISE_90).GetValue(PillarBlock.AXIS) == Direction.Axis.X &&
            alongX.Rotate(Rotation.CLOCKWISE_180).GetValue(PillarBlock.AXIS) == Direction.Axis.X &&
            RotatedPillarBlock.RotatePillar(alongX, Rotation.COUNTERCLOCKWISE_90).GetValue(RotatedPillarBlock.AXIS) == Direction.Axis.Z,
            "Rotated pillars must preserve Y and swap horizontal X/Z axes for quarter turns.");

        RotatedPillarBlock rotatedPillar = (RotatedPillarBlock)pillar;
        Require(
            rotatedPillar.CreatePlacementState(Direction.WEST).GetValue(RotatedPillarBlock.AXIS) == Direction.Axis.X &&
            rotatedPillar.CreatePlacementState(Direction.UP).GetValue(RotatedPillarBlock.AXIS) == Direction.Axis.Y &&
            rotatedPillar.CreatePlacementState(Direction.NORTH).GetValue(RotatedPillarBlock.AXIS) == Direction.Axis.Z,
            "Rotated-pillar placement state must use the clicked face axis.");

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

        RotatedPillarBlock boneBlock = Blocks.BONE_BLOCK as RotatedPillarBlock ??
            throw new InvalidOperationException("Bone block must use RotatedPillarBlock.");
        Direction.Axis[] boneAxes = [Direction.Axis.X, Direction.Axis.Y, Direction.Axis.Z];
        Require(
            boneBlock.StateDefinition.PossibleStates.Count == 3 &&
            boneBlock.DefaultState.GetValue(RotatedPillarBlock.AXIS) == Direction.Axis.Y &&
            boneAxes.All(axis => ReferenceEquals(
                boneBlock.Properties.MapColorValue(
                    boneBlock.DefaultState.SetValue(RotatedPillarBlock.AXIS, axis)),
                MapColor.SAND)) &&
            boneBlock.DefaultState.DestroySpeed == 2.0f &&
            boneBlock.ExplosionResistance == 2.0f &&
            boneBlock.DefaultState.RequiresCorrectToolForDrops &&
            !boneBlock.Properties.IgnitedByLavaValue,
            "Bone block must preserve its three axis states, sand map color, 2.0 hardness/resistance and pickaxe drops.");

        BlockState purpurPillar = Blocks.PURPUR_PILLAR.DefaultState;
        Require(
            ReferenceEquals(Blocks.PURPUR_PILLAR.GetDefaultMapColor(), MapColor.COLOR_MAGENTA) &&
            purpurPillar.DestroySpeed == 1.5f &&
            purpurPillar.RequiresCorrectToolForDrops &&
            Blocks.PURPUR_PILLAR.ExplosionResistance == 6.0f,
            "Purpur pillar must retain magenta map color, 1.5 hardness, 6.0 resistance and pickaxe drop requirement.");
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
