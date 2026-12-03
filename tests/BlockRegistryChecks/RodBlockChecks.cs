using Asteria.Content.Blocks;
using Asteria.World;
using Asteria.Core.Shapes;
using Asteria.Content.Materials;
using Asteria.Core;
using Asteria.World.Pathfinding;

internal static class RodBlockChecks
{
    public static void Run()
    {
        EndRodBlock endRod = Blocks.END_ROD as EndRodBlock ??
            throw new InvalidOperationException("End rod must use the EndRodBlock implementation.");
        BlockState state = endRod.DefaultState;

        Require(
            endRod.StateDefinition.PossibleStates.Count == 6 &&
            ReferenceEquals(state.GetValue(RodBlock.FACING), Direction.UP),
            "End rod must expose all six facing states and default to UP.");

        Require(
            ReferenceEquals(endRod.GetDefaultMapColor(), MapColor.NONE) &&
            state.DestroySpeed == 0.0f &&
            endRod.ExplosionResistance == 0.0f &&
            state.GetLightEmission() == 14 &&
            !state.RequiresCorrectToolForDrops &&
            !endRod.Properties.IgnitedByLavaValue &&
            endRod.Properties.HasCollisionValue &&
            !endRod.Properties.CanOccludeValue,
            "End rod must preserve NONE map color, zero hardness/resistance, light level 14, partial collision and no tool/fire requirement.");

        foreach (Direction direction in Direction.GetValues())
        {
            BlockState placementState = endRod.CreatePlacementState(direction);
            Require(
                ReferenceEquals(placementState.GetValue(RodBlock.FACING), direction),
                $"End rod placement must point along the clicked face direction '{direction}'.");
        }

        VoxelShape eastShape = endRod.GetShape(
            endRod.CreatePlacementState(Direction.EAST),
            EmptyBlockGetter.Instance,
            BlockPos.Zero);
        VoxelShape westShape = endRod.GetShape(
            endRod.CreatePlacementState(Direction.WEST),
            EmptyBlockGetter.Instance,
            BlockPos.Zero);
        VoxelShape northShape = endRod.GetShape(
            endRod.CreatePlacementState(Direction.NORTH),
            EmptyBlockGetter.Instance,
            BlockPos.Zero);
        VoxelShape southShape = endRod.GetShape(
            endRod.CreatePlacementState(Direction.SOUTH),
            EmptyBlockGetter.Instance,
            BlockPos.Zero);
        VoxelShape upShape = endRod.GetShape(
            endRod.CreatePlacementState(Direction.UP),
            EmptyBlockGetter.Instance,
            BlockPos.Zero);
        VoxelShape downShape = endRod.GetShape(
            endRod.CreatePlacementState(Direction.DOWN),
            EmptyBlockGetter.Instance,
            BlockPos.Zero);

        Require(
            ReferenceEquals(eastShape, westShape) &&
            ReferenceEquals(northShape, southShape) &&
            ReferenceEquals(upShape, downShape) &&
            !ReferenceEquals(eastShape, upShape) &&
            !ReferenceEquals(northShape, upShape) &&
            !endRod.IsPathfindable(state, PathComputationType.LAND) &&
            !endRod.IsPathfindable(state, PathComputationType.WATER) &&
            !endRod.IsPathfindable(state, PathComputationType.AIR),
            "End rod must use one narrow shape per axis and remain non-pathfindable.");
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
