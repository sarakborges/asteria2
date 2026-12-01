using Asteria.Content.Blocks;
using Asteria.Content.Blocks.StateProperties;
using Asteria.Content.Fluids;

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
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
