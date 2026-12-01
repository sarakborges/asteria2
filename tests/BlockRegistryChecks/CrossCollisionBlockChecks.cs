using Asteria.Content.Blocks;
using Asteria.Content.Fluids;
using Asteria.Core;
using Asteria.World.Pathfinding;

internal static class CrossCollisionBlockChecks
{
    private sealed class TestCrossCollisionBlock : CrossCollisionBlock
    {
        public TestCrossCollisionBlock(bool createIntrusiveRegistryHolder)
            : base(2.0f / 16.0f, 1.0f, 2.0f / 16.0f, 1.0f, 1.0f,
                BlockProperties.Of(), createIntrusiveRegistryHolder)
        {
            RegisterDefaultState(
                DefaultState
                    .SetValue(NORTH, false)
                    .SetValue(EAST, false)
                    .SetValue(SOUTH, false)
                    .SetValue(WEST, false)
                    .SetValue(WATERLOGGED, false));
        }
    }

    public static void Run()
    {
        var block = new TestCrossCollisionBlock(createIntrusiveRegistryHolder: false);
        block.InitializeStateCaches();

        Require(
            block.StateDefinition.PossibleStates.Count == 32,
            "Cross-collision blocks must expose four directional booleans and waterlogging.");

        BlockState state = block.DefaultState;
        Require(
            !state.GetValue(CrossCollisionBlock.NORTH) &&
            !state.GetValue(CrossCollisionBlock.EAST) &&
            !state.GetValue(CrossCollisionBlock.SOUTH) &&
            !state.GetValue(CrossCollisionBlock.WEST) &&
            !state.GetValue(CrossCollisionBlock.WATERLOGGED),
            "Cross-collision default state must have all arms disconnected and be dry.");

        BlockState connected = state
            .SetValue(CrossCollisionBlock.NORTH, true)
            .SetValue(CrossCollisionBlock.EAST, true);
        BlockState rotated = connected.Rotate(Rotation.CLOCKWISE_90);
        Require(
            rotated.GetValue(CrossCollisionBlock.EAST) &&
            rotated.GetValue(CrossCollisionBlock.SOUTH) &&
            !rotated.GetValue(CrossCollisionBlock.NORTH) &&
            !rotated.GetValue(CrossCollisionBlock.WEST),
            "Cross-collision directional properties must rotate with the block.");

        BlockState leftRightMirrored = connected.Mirror(Mirror.LEFT_RIGHT);
        Require(
            leftRightMirrored.GetValue(CrossCollisionBlock.SOUTH) &&
            leftRightMirrored.GetValue(CrossCollisionBlock.EAST) &&
            !leftRightMirrored.GetValue(CrossCollisionBlock.NORTH),
            "Cross-collision left-right mirroring must exchange north/south arms.");

        BlockState frontBackMirrored = connected.Mirror(Mirror.FRONT_BACK);
        Require(
            frontBackMirrored.GetValue(CrossCollisionBlock.NORTH) &&
            frontBackMirrored.GetValue(CrossCollisionBlock.WEST) &&
            !frontBackMirrored.GetValue(CrossCollisionBlock.EAST),
            "Cross-collision front-back mirroring must exchange east/west arms.");

        BlockState waterlogged = connected.SetValue(CrossCollisionBlock.WATERLOGGED, true);
        Require(
            ReferenceEquals(waterlogged.GetFluidState(), Fluids.WATER.DefaultFluidState) &&
            ReferenceEquals(state.GetFluidState(), Fluids.EMPTY.DefaultFluidState),
            "Cross-collision blocks must expose water when waterlogged and empty fluid otherwise.");
        Require(
            block.PropagatesSkylightDown(state) && !block.PropagatesSkylightDown(waterlogged),
            "Cross-collision blocks must propagate skylight only while dry.");
        Require(
            !block.IsPathfindable(state, PathComputationType.LAND) &&
            !block.IsPathfindable(state, PathComputationType.WATER) &&
            !block.IsPathfindable(state, PathComputationType.AIR),
            "Cross-collision blocks must not be pathfindable.");
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
