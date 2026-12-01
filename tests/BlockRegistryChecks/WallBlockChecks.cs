using Asteria.Content.Blocks;
using Asteria.Content.Blocks.StateProperties;
using Asteria.Content.Fluids;
using Asteria.Core;
using Asteria.World.Pathfinding;

internal static class WallBlockChecks
{
    public static void Run()
    {
        _ = Blocks.AIR;
        var wall = new WallBlock(BlockProperties.Of(), createIntrusiveRegistryHolder: false);
        wall.InitializeStateCaches();

        Require(
            wall.StateDefinition.PossibleStates.Count == 324,
            "Wall states must cover two post values, three values for each of four sides and two waterlogged values.");

        BlockState state = wall.DefaultState;
        Require(
            state.GetValue(WallBlock.UP) &&
            state.GetValue(WallBlock.EAST_WALL) == WallSide.NONE &&
            state.GetValue(WallBlock.NORTH_WALL) == WallSide.NONE &&
            state.GetValue(WallBlock.SOUTH_WALL) == WallSide.NONE &&
            state.GetValue(WallBlock.WEST_WALL) == WallSide.NONE &&
            !state.GetValue(WallBlock.WATERLOGGED),
            "The default wall state must have a post, no side connections and no waterlogging.");

        BlockState connected = state
            .SetValue(WallBlock.EAST_WALL, WallSide.LOW)
            .SetValue(WallBlock.NORTH_WALL, WallSide.TALL)
            .SetValue(WallBlock.SOUTH_WALL, WallSide.LOW)
            .SetValue(WallBlock.WEST_WALL, WallSide.TALL)
            .SetValue(WallBlock.UP, false);

        Require(
            connected.GetValue(WallBlock.EAST_WALL) == WallSide.LOW &&
            connected.GetValue(WallBlock.NORTH_WALL) == WallSide.TALL &&
            connected.GetValue(WallBlock.SOUTH_WALL) == WallSide.LOW &&
            connected.GetValue(WallBlock.WEST_WALL) == WallSide.TALL &&
            !connected.GetValue(WallBlock.UP),
            "Wall side and post properties must be independently addressable.");

        BlockState waterlogged = connected.SetValue(WallBlock.WATERLOGGED, true);
        Require(
            ReferenceEquals(waterlogged.GetFluidState(), Fluids.WATER.DefaultFluidState),
            "Waterlogged walls must expose the water source fluid state.");
        Require(
            ReferenceEquals(connected.GetFluidState(), Fluids.EMPTY.DefaultFluidState),
            "Dry walls must expose the empty fluid state.");

        Require(
            ReferenceEquals(WallBlock.GetSideProperty(Direction.EAST), WallBlock.EAST_WALL) &&
            ReferenceEquals(WallBlock.GetSideProperty(Direction.NORTH), WallBlock.NORTH_WALL) &&
            ReferenceEquals(WallBlock.GetSideProperty(Direction.SOUTH), WallBlock.SOUTH_WALL) &&
            ReferenceEquals(WallBlock.GetSideProperty(Direction.WEST), WallBlock.WEST_WALL),
            "Each horizontal direction must resolve to its matching wall-side property.");

        BlockState directional = state
            .SetValue(WallBlock.EAST_WALL, WallSide.LOW)
            .SetValue(WallBlock.NORTH_WALL, WallSide.TALL);
        BlockState rotated = directional.Rotate(Rotation.CLOCKWISE_90);
        Require(
            rotated.GetValue(WallBlock.SOUTH_WALL) == WallSide.LOW &&
            rotated.GetValue(WallBlock.EAST_WALL) == WallSide.TALL &&
            rotated.GetValue(WallBlock.NORTH_WALL) == WallSide.NONE &&
            rotated.GetValue(WallBlock.WEST_WALL) == WallSide.NONE,
            "Clockwise rotation must move each wall connection to the rotated direction.");

        BlockState leftRightMirrored = directional.Mirror(Mirror.LEFT_RIGHT);
        Require(
            leftRightMirrored.GetValue(WallBlock.EAST_WALL) == WallSide.LOW &&
            leftRightMirrored.GetValue(WallBlock.SOUTH_WALL) == WallSide.TALL &&
            leftRightMirrored.GetValue(WallBlock.NORTH_WALL) == WallSide.NONE,
            "Left-right mirroring must exchange north/south connections.");

        BlockState frontBackMirrored = directional.Mirror(Mirror.FRONT_BACK);
        Require(
            frontBackMirrored.GetValue(WallBlock.WEST_WALL) == WallSide.LOW &&
            frontBackMirrored.GetValue(WallBlock.NORTH_WALL) == WallSide.TALL &&
            frontBackMirrored.GetValue(WallBlock.EAST_WALL) == WallSide.NONE,
            "Front-back mirroring must exchange east/west connections.");

        BlockState postState = state;
        Require(
            NearlyEqual(wall.GetShape(postState, EmptyBlockGetter.Instance, BlockPos.Zero).Bounds().MaxY, 1.5) &&
            NearlyEqual(wall.GetCollisionShape(postState, EmptyBlockGetter.Instance, BlockPos.Zero).Bounds().MaxY, 1.0),
            "The wall post outline and collision shapes must retain their distinct heights.");

        BlockState lowSide = state
            .SetValue(WallBlock.UP, false)
            .SetValue(WallBlock.NORTH_WALL, WallSide.LOW);
        Require(
            NearlyEqual(wall.GetShape(lowSide, EmptyBlockGetter.Instance, BlockPos.Zero).Bounds().MaxY, 1.0) &&
            NearlyEqual(wall.GetCollisionShape(lowSide, EmptyBlockGetter.Instance, BlockPos.Zero).Bounds().MaxY, 0.8125),
            "Low wall sides must use separate outline and collision heights.");

        BlockState tallSide = lowSide.SetValue(WallBlock.NORTH_WALL, WallSide.TALL);
        Require(
            NearlyEqual(wall.GetShape(tallSide, EmptyBlockGetter.Instance, BlockPos.Zero).Bounds().MaxY, 1.5) &&
            NearlyEqual(wall.GetCollisionShape(tallSide, EmptyBlockGetter.Instance, BlockPos.Zero).Bounds().MaxY, 1.0),
            "Tall wall sides must use the tall outline and collision heights.");

        Require(
            !wall.IsPathfindable(state, PathComputationType.LAND) &&
            !wall.IsPathfindable(state, PathComputationType.WATER) &&
            !wall.IsPathfindable(state, PathComputationType.AIR),
            "Walls must not be pathfindable through land, water or air navigation.");

        RequireThrows<ArgumentException>(
            () => WallBlock.GetSideProperty(Direction.UP),
            "Vertical directions must not resolve to wall-side properties.");
    }

    private static bool NearlyEqual(double actual, double expected) =>
        Math.Abs(actual - expected) < 1.0E-6;

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }

    private static void RequireThrows<TException>(Action action, string message)
        where TException : Exception
    {
        try
        {
            action();
        }
        catch (TException)
        {
            return;
        }

        throw new InvalidOperationException(message);
    }
}
