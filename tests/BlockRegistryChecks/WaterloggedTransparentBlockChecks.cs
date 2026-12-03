using Asteria.Content.Blocks;
using Asteria.Content.Fluids;
using Asteria.Core;
using Asteria.World;
using Asteria.World.Level;
using Asteria.World.Ticks;

internal static class WaterloggedTransparentBlockChecks
{
    private sealed class ProbeWaterloggedTransparentBlock : WaterloggedTransparentBlock
    {
        public ProbeWaterloggedTransparentBlock()
            : base(BlockProperties.Of().NoOcclusion(), createIntrusiveRegistryHolder: false)
        {
        }
    }

    private sealed class TestBlockGetter : BlockGetter
    {
        private readonly Dictionary<long, FluidState> _fluids = new();

        public int GetHeight() => 384;
        public int GetMinY() => -64;
        public BlockState GetBlockState(BlockPos position) => Blocks.AIR.DefaultState;

        public FluidState GetFluidState(BlockPos position) =>
            _fluids.TryGetValue(position.AsLong(), out FluidState? fluidState)
                ? fluidState
                : Fluids.EMPTY.DefaultFluidState;

        public void SetFluidState(BlockPos position, FluidState fluidState) =>
            _fluids[position.AsLong()] = fluidState;
    }

    public static void Run()
    {
        var block = new ProbeWaterloggedTransparentBlock();
        block.InitializeStateCaches();
        BlockState dry = block.DefaultState;
        BlockState wet = dry.SetValue(WaterloggedTransparentBlock.WATERLOGGED, true);

        Require(
            block.StateDefinition.PossibleStates.Count == 2 &&
            !dry.GetValue(WaterloggedTransparentBlock.WATERLOGGED),
            "Waterlogged transparent blocks must expose a single false-by-default WATERLOGGED property.");

        FluidState wetFluid = wet.GetFluidState();
        Require(
            ReferenceEquals(wetFluid.Fluid, Fluids.WATER) &&
            wetFluid.GetValue(FlowingFluid.FALLING) &&
            wetFluid.IsSource(),
            "Waterlogged transparent blocks must report a falling water source, unlike ordinary waterlogged blocks.");

        var level = new TestBlockGetter();
        BlockPos waterPosition = new(3, 20, 4);
        level.SetFluidState(waterPosition, Fluids.WATER.DefaultFluidState);

        BlockState placedWet = block.CreatePlacementState(level, waterPosition);
        BlockState placedDry = block.CreatePlacementState(level, BlockPos.Zero);
        Require(
            placedWet.GetValue(WaterloggedTransparentBlock.WATERLOGGED) &&
            !placedDry.GetValue(WaterloggedTransparentBlock.WATERLOGGED),
            "Placement must preserve water at the replaced position and remain dry elsewhere.");

        Require(
            block.CanPlaceLiquid(level, BlockPos.Zero, dry, Fluids.WATER) &&
            block.PlaceLiquid(level, BlockPos.Zero, dry, Fluids.WATER.DefaultFluidState)
                .GetValue(WaterloggedTransparentBlock.WATERLOGGED),
            "The waterlogged transparent base must accept and retain a water placement.");

        Require(
            block.GetVisualShape(wet, level, waterPosition).IsEmpty() &&
            block.GetShadeBrightness(wet, level, waterPosition) == 1.0f &&
            block.PropagatesSkylightDown(wet),
            "Waterlogging must not change transparent visual shape, shade brightness or skylight propagation.");

        var world = new OverworldWorld(
            0x57415445524C4F47L,
            LevelHeightAccessor.Create(-16, 48));
        BlockPos tickPosition = new(5, 20, 4);
        Require(
            world.SetBlock(tickPosition, wet, 2),
            "The waterlogged transparent fixture must be placed before testing fluid tick scheduling.");

        _ = block.UpdateShape(wet, world, tickPosition, Direction.UP);
        var fluidTicks = (ProtoChunkTicks<Fluid>)world.GetChunk(ChunkPos.Zero).GetFluidTicks();
        Require(
            fluidTicks.HasScheduledTick(tickPosition, Fluids.WATER),
            "Waterlogged transparent shape updates must schedule a source-water fluid tick.");
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
