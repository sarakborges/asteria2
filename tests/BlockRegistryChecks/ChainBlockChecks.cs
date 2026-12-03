using Asteria.Content.Blocks;
using Asteria.Content.Fluids;
using Asteria.Core;
using Asteria.Core.Shapes;
using Asteria.World;
using Asteria.World.Level;
using Asteria.World.Pathfinding;
using Asteria.World.Ticks;

internal static class ChainBlockChecks
{
    private sealed class TestBlockGetter : BlockGetter
    {
        private readonly Dictionary<long, FluidState> _fluids = new();

        public int GetHeight() => 384;
        public int GetMinY() => -64;
        public BlockState GetBlockState(BlockPos position) => Blocks.AIR.DefaultState;

        public FluidState GetFluidState(BlockPos position) =>
            _fluids.TryGetValue(position.AsLong(), out FluidState? state)
                ? state
                : Fluids.EMPTY.DefaultFluidState;

        public void SetFluidState(BlockPos position, FluidState state) =>
            _fluids[position.AsLong()] = state;
    }

    public static void Run()
    {
        ChainBlock chain = Blocks.COPPER_CHAIN as ChainBlock ??
            throw new InvalidOperationException("Copper chain must use the vanilla chain block implementation.");

        Block[] registeredChains = [Blocks.COPPER_CHAIN, Blocks.EXPOSED_COPPER_CHAIN, Blocks.WEATHERED_COPPER_CHAIN, Blocks.OXIDIZED_COPPER_CHAIN, Blocks.WAXED_COPPER_CHAIN, Blocks.WAXED_EXPOSED_COPPER_CHAIN, Blocks.WAXED_WEATHERED_COPPER_CHAIN, Blocks.WAXED_OXIDIZED_COPPER_CHAIN];
        Require(
            registeredChains.All(static block =>
                block is ChainBlock chainBlock &&
                chainBlock.StateDefinition.PossibleStates.Count == 6 &&
                chainBlock.DefaultState.GetValue(ChainBlock.AXIS) == Direction.Axis.Y &&
                !chainBlock.DefaultState.GetValue(ChainBlock.WATERLOGGED)),
            "Every registered copper chain stage must use the six-state vertical, dry ChainBlock base.");

        Require(
            chain.StateDefinition.PossibleStates.Count == 6 &&
            chain.DefaultState.GetValue(ChainBlock.AXIS) == Direction.Axis.Y &&
            !chain.DefaultState.GetValue(ChainBlock.WATERLOGGED),
            "Chains must expose three axes and waterlogging, defaulting to a dry vertical state.");

        CheckShape(chain, Direction.Axis.Z,
            (6.5 / 16.0, 9.5 / 16.0, 6.5 / 16.0, 9.5 / 16.0, 0.0, 1.0));
        CheckShape(chain, Direction.Axis.X,
            (0.0, 1.0, 6.5 / 16.0, 9.5 / 16.0, 6.5 / 16.0, 9.5 / 16.0));
        CheckShape(chain, Direction.Axis.Y,
            (6.5 / 16.0, 9.5 / 16.0, 0.0, 1.0, 6.5 / 16.0, 9.5 / 16.0));

        var level = new TestBlockGetter();
        BlockPos wetPosition = new(2, 20, 3);
        level.SetFluidState(wetPosition, Fluids.WATER.DefaultFluidState);

        BlockState wetHorizontal = chain.CreatePlacementState(level, wetPosition, Direction.WEST);
        BlockState dryVertical = chain.CreatePlacementState(level, BlockPos.Zero, Direction.UP);
        Require(
            wetHorizontal.GetValue(ChainBlock.AXIS) == Direction.Axis.X &&
            wetHorizontal.GetValue(ChainBlock.WATERLOGGED) &&
            dryVertical.GetValue(ChainBlock.AXIS) == Direction.Axis.Y &&
            !dryVertical.GetValue(ChainBlock.WATERLOGGED),
            "Placement must use the clicked face axis and preserve source water at the replaced position.");

        Require(
            ReferenceEquals(wetHorizontal.GetFluidState(), Fluids.WATER.DefaultFluidState) &&
            !chain.IsPathfindable(chain.DefaultState, PathComputationType.LAND) &&
            !chain.IsPathfindable(chain.DefaultState, PathComputationType.WATER) &&
            !chain.IsPathfindable(chain.DefaultState, PathComputationType.AIR),
            "Waterlogged chains must expose source water and remain non-pathfindable for every path type.");

        var world = new OverworldWorld(
            0x434841494E544943L,
            LevelHeightAccessor.Create(-16, 48));
        BlockPos tickPosition = new(4, 20, 3);
        BlockState waterlogged = chain.DefaultState.SetValue(ChainBlock.WATERLOGGED, true);
        Require(
            world.SetBlock(tickPosition, waterlogged, 2),
            "The waterlogged chain fixture must be placed before testing fluid tick scheduling.");

        _ = chain.UpdateShape(waterlogged, world, tickPosition, Direction.UP);
        var fluidTicks = (ProtoChunkTicks<Fluid>)world.GetChunk(ChunkPos.Zero).GetFluidTicks();
        Require(
            fluidTicks.HasScheduledTick(tickPosition, Fluids.WATER),
            "Waterlogged chain shape updates must schedule a source-water fluid tick.");
    }

    private static void CheckShape(
        ChainBlock chain,
        Direction.Axis axis,
        (double MinX, double MaxX, double MinY, double MaxY, double MinZ, double MaxZ) expected)
    {
        AABB bounds = chain.GetShape(
            chain.DefaultState.SetValue(ChainBlock.AXIS, axis),
            EmptyBlockGetter.Instance,
            BlockPos.Zero).Bounds();

        Require(
            NearlyEqual(bounds.MinX, expected.MinX) &&
            NearlyEqual(bounds.MaxX, expected.MaxX) &&
            NearlyEqual(bounds.MinY, expected.MinY) &&
            NearlyEqual(bounds.MaxY, expected.MaxY) &&
            NearlyEqual(bounds.MinZ, expected.MinZ) &&
            NearlyEqual(bounds.MaxZ, expected.MaxZ),
            $"The {axis} chain shape must preserve the 3/16 width and 16/16 axis length.");
    }

    private static bool NearlyEqual(double actual, double expected) =>
        Math.Abs(actual - expected) < 1.0E-6;

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
