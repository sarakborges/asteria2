using Asteria.Content.Blocks;
using Asteria.Content.Fluids;
using Asteria.Core;
using Asteria.Core.Shapes;
using Asteria.World;

internal static class IronBarsBlockChecks
{
    private sealed class TestBlockGetter : BlockGetter
    {
        private readonly Dictionary<long, BlockState> _states = new();
        public int GetHeight() => 384;
        public int GetMinY() => -64;
        public BlockState GetBlockState(BlockPos position) =>
            _states.TryGetValue(position.AsLong(), out BlockState? state)
                ? state
                : Blocks.AIR.DefaultState;
        public FluidState GetFluidState(BlockPos position) => GetBlockState(position).GetFluidState();
        public void SetBlockState(BlockPos position, BlockState state) => _states[position.AsLong()] = state;
    }

    public static void Run()
    {
        _ = Blocks.AIR;
        var bars = new IronBarsBlock(
            BlockProperties.Of().NoOcclusion(),
            createIntrusiveRegistryHolder: false);
        bars.InitializeStateCaches();

        Require(
            bars.StateDefinition.PossibleStates.Count == 32,
            "Iron bars must expose four directional booleans and waterlogging.");
        Require(
            !bars.DefaultState.GetValue(CrossCollisionBlock.NORTH) &&
            !bars.DefaultState.GetValue(CrossCollisionBlock.EAST) &&
            !bars.DefaultState.GetValue(CrossCollisionBlock.SOUTH) &&
            !bars.DefaultState.GetValue(CrossCollisionBlock.WEST),
            "Iron bars must default to four disconnected arms.");

        BlockState waterlogged = bars.DefaultState.SetValue(CrossCollisionBlock.WATERLOGGED, true);
        Require(
            ReferenceEquals(waterlogged.GetFluidState(), Fluids.WATER.DefaultFluidState) &&
            bars.GetVisualShape(bars.DefaultState, EmptyBlockGetter.Instance, BlockPos.Zero).IsEmpty(),
            "Iron bars must expose water when waterlogged and an empty visual shape.");

        BlockPos position = BlockPos.Zero;
        var level = new TestBlockGetter();
        level.SetBlockState(position.North(), Blocks.STONE.DefaultState);
        BlockState placed = bars.CreatePlacementState(level, position, waterlogged: true);
        Require(
            placed.GetValue(CrossCollisionBlock.NORTH) &&
            placed.GetValue(CrossCollisionBlock.WATERLOGGED),
            "Placement must connect to a sturdy north face and preserve waterlogging.");

        BlockState updated = bars.UpdateConnection(
            bars.DefaultState,
            level,
            position,
            Direction.NORTH);
        Require(
            updated.GetValue(CrossCollisionBlock.NORTH),
            "Horizontal neighbour updates must recalculate the matching iron-bar arm.");

        BlockState sameBlockNeighbour = bars.DefaultState.SetValue(CrossCollisionBlock.SOUTH, true);
        BlockState connectedState = bars.DefaultState.SetValue(CrossCollisionBlock.NORTH, true);
        Require(
            bars.SkipRendering(connectedState, sameBlockNeighbour, Direction.NORTH),
            "Matching connected iron-bar arms must skip their shared face.");
        Require(
            bars.SkipRendering(connectedState, sameBlockNeighbour, Direction.UP),
            "Iron bars of the same block type must skip vertical internal faces.");
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
