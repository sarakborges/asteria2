using Asteria.Content.Blocks;
using Asteria.Content.Blocks.StateProperties;
using Asteria.Content.Fluids;
using Asteria.Core;
using Asteria.Core.Shapes;
using Asteria.World;
using Asteria.World.Pathfinding;

internal static class StairBlockChecks
{
    public static void Run()
    {
        _ = Blocks.AIR;
        StairBlock stairs = new(
            Blocks.STONE.DefaultState,
            BlockProperties.Of(),
            createIntrusiveRegistryHolder: false);
        stairs.InitializeStateCaches();

        Require(
            stairs.StateDefinition.PossibleStates.Count == 80,
            "Stair states must cover four facings, two halves, five shapes and waterlogged true/false.");
        Require(
            stairs.DefaultState.GetValue(StairBlock.FACING) == Direction.NORTH &&
            stairs.DefaultState.GetValue(StairBlock.HALF) == StairHalf.BOTTOM &&
            stairs.DefaultState.GetValue(StairBlock.SHAPE) == StairsShape.STRAIGHT &&
            !stairs.DefaultState.GetValue(StairBlock.WATERLOGGED),
            "The default stair state must be north-facing, bottom-half, straight and dry.");

        foreach (StairHalf half in BlockStateProperties.HALF.PossibleValues)
        {
            BlockState state = stairs.DefaultState.SetValue(StairBlock.HALF, half);
            Require(
                NearlyEqual(Volume(stairs.GetShape(state, EmptyBlockGetter.Instance, BlockPos.Zero)), 0.75),
                "Straight stairs must occupy three quarters of a block for either half.");
        }

        foreach (Direction facing in BlockStateProperties.HORIZONTAL_FACING.PossibleValues)
        {
            foreach (StairHalf half in BlockStateProperties.HALF.PossibleValues)
            {
                BlockState state = stairs.DefaultState
                    .SetValue(StairBlock.FACING, facing)
                    .SetValue(StairBlock.HALF, half);

                Require(
                    NearlyEqual(Volume(stairs.GetShape(state, EmptyBlockGetter.Instance, BlockPos.Zero)), 0.75),
                    "Rotating or flipping straight stairs must preserve their volume.");
            }
        }

        RequireShapeVolume(stairs, StairsShape.OUTER_LEFT, 0.625);
        RequireShapeVolume(stairs, StairsShape.OUTER_RIGHT, 0.625);
        RequireShapeVolume(stairs, StairsShape.INNER_LEFT, 0.875);
        RequireShapeVolume(stairs, StairsShape.INNER_RIGHT, 0.875);

        BlockState wetState = stairs.DefaultState.SetValue(StairBlock.WATERLOGGED, true);
        Require(
            ReferenceEquals(wetState.GetFluidState(), Fluids.WATER.DefaultFluidState),
            "Waterlogged stairs must expose the water source fluid state.");
        Require(
            !stairs.IsPathfindable(stairs.DefaultState, PathComputationType.LAND) &&
            !stairs.IsPathfindable(stairs.DefaultState, PathComputationType.WATER) &&
            !stairs.IsPathfindable(stairs.DefaultState, PathComputationType.AIR),
            "Stairs must not be pathfindable through land, water or air navigation.");

        BlockState placementState = stairs.CreatePlacementState(
            Direction.EAST,
            StairHalf.TOP,
            true,
            EmptyBlockGetter.Instance,
            BlockPos.Zero);
        Require(
            placementState.GetValue(StairBlock.FACING) == Direction.EAST &&
            placementState.GetValue(StairBlock.HALF) == StairHalf.TOP &&
            placementState.GetValue(StairBlock.SHAPE) == StairsShape.STRAIGHT &&
            placementState.GetValue(StairBlock.WATERLOGGED),
            "Placement state must retain facing, half and fluid state and derive a straight shape without stair neighbours.");

        BlockState shapedState = stairs.DefaultState.SetValue(StairBlock.SHAPE, StairsShape.OUTER_LEFT);
        BlockState mirrored = shapedState.Mirror(Mirror.LEFT_RIGHT);
        Require(
            mirrored.GetValue(StairBlock.FACING) == Direction.SOUTH &&
            mirrored.GetValue(StairBlock.SHAPE) == StairsShape.OUTER_RIGHT,
            "Left-right mirroring must rotate Z-facing stairs and exchange left/right outer corners.");

        BlockState frontBackMirrored = shapedState
            .SetValue(StairBlock.FACING, Direction.EAST)
            .SetValue(StairBlock.SHAPE, StairsShape.INNER_LEFT)
            .Mirror(Mirror.FRONT_BACK);
        Require(
            frontBackMirrored.GetValue(StairBlock.FACING) == Direction.WEST &&
            frontBackMirrored.GetValue(StairBlock.SHAPE) == StairsShape.INNER_LEFT,
            "Front-back mirroring must rotate X-facing stairs and preserve inner corner handedness.");

        BlockState rotated = stairs.DefaultState.Rotate(Rotation.CLOCKWISE_90);
        Require(
            rotated.GetValue(StairBlock.FACING) == Direction.EAST,
            "Clockwise rotation must rotate stair facing without changing the other state properties.");

        BlockState updated = stairs.UpdateShape(
            shapedState,
            EmptyBlockGetter.Instance,
            BlockPos.Zero,
            Direction.NORTH);
        Require(
            updated.GetValue(StairBlock.SHAPE) == StairsShape.STRAIGHT,
            "A horizontal neighbour update must recalculate the corner shape.");
        Require(
            stairs.UpdateShape(shapedState, EmptyBlockGetter.Instance, BlockPos.Zero, Direction.UP)
                .GetValue(StairBlock.SHAPE) == StairsShape.OUTER_LEFT,
            "A vertical neighbour update must not recalculate the stair corner shape.");
    }

    private static void RequireShapeVolume(StairBlock stairs, StairsShape shape, double expected)
    {
        foreach (StairHalf half in BlockStateProperties.HALF.PossibleValues)
        {
            BlockState state = stairs.DefaultState
                .SetValue(StairBlock.HALF, half)
                .SetValue(StairBlock.SHAPE, shape);
            Require(
                NearlyEqual(Volume(stairs.GetShape(state, EmptyBlockGetter.Instance, BlockPos.Zero)), expected),
                $"The {shape} stair shape must occupy the expected volume for either half.");
        }
    }

    private static double Volume(VoxelShape shape)
    {
        double volume = 0.0;
        shape.ForAllBoxes((minX, minY, minZ, maxX, maxY, maxZ) =>
            volume += (maxX - minX) * (maxY - minY) * (maxZ - minZ));
        return volume;
    }

    private static bool NearlyEqual(double actual, double expected) =>
        Math.Abs(actual - expected) < 1.0E-7;

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
