using Asteria.Content.Blocks;
using Asteria.Content.Blocks.StateProperties;
using Asteria.Content.Fluids;
using Asteria.Core;
using Asteria.World;
using Asteria.World.Level;
using Asteria.World.Ticks;

internal static class WaterloggedBlockTickChecks
{
    private sealed class WaterloggedDoublePlantBlock : DoublePlantBlock
    {
        public WaterloggedDoublePlantBlock()
            : base(BlockProperties.Of().NoCollision(), createIntrusiveRegistryHolder: false)
        {
        }

        protected override void CreateBlockStateDefinition(StateDefinitionBuilder builder)
        {
            base.CreateBlockStateDefinition(builder);
            builder.Add(BlockStateProperties.WATERLOGGED);
        }
    }

    public static void Run()
    {
        _ = Blocks.AIR;
        var world = new OverworldWorld(
            0x5741544552544943L,
            LevelHeightAccessor.Create(-16, 48));

        var fence = new FenceBlock(BlockProperties.Of().NoOcclusion(), createIntrusiveRegistryHolder: false);
        var bars = new IronBarsBlock(BlockProperties.Of().NoOcclusion(), createIntrusiveRegistryHolder: false);
        var wall = new WallBlock(BlockProperties.Of().NoOcclusion(), createIntrusiveRegistryHolder: false);
        var plant = new WaterloggedDoublePlantBlock();
        fence.InitializeStateCaches();
        bars.InitializeStateCaches();
        wall.InitializeStateCaches();
        plant.InitializeStateCaches();

        BlockPos fencePosition = new(0, 20, 0);
        BlockPos barsPosition = new(1, 20, 0);
        BlockPos wallPosition = new(2, 20, 0);
        BlockPos plantPosition = new(3, 20, 0);

        Require(
            world.SetBlock(fencePosition, fence.DefaultState.SetValue(CrossCollisionBlock.WATERLOGGED, true), 2) &&
            world.SetBlock(barsPosition, bars.DefaultState.SetValue(CrossCollisionBlock.WATERLOGGED, true), 2) &&
            world.SetBlock(wallPosition, wall.DefaultState.SetValue(WallBlock.WATERLOGGED, true), 2) &&
            world.SetBlock(plantPosition.Below(), Blocks.DIRT.DefaultState, 2) &&
            world.SetBlock(plantPosition, plant.DefaultState.SetValue(BlockStateProperties.WATERLOGGED, true), 2),
            "Waterlogged block fixtures must be placed before testing neighbour updates.");

        Require(
            world.SetBlock(fencePosition.North(), Blocks.STONE.DefaultState, 2) &&
            world.SetBlock(barsPosition.North(), Blocks.STONE.DefaultState, 2) &&
            world.SetBlock(wallPosition.North(), Blocks.STONE.DefaultState, 2),
            "Neighbour blocks must be present before testing virtual shape dispatch.");

        Block fenceBlock = fence;
        Block barsBlock = bars;
        Block wallBlock = wall;
        Block plantBlock = plant;

        BlockState updatedFence = fenceBlock.UpdateShape(
            world.GetBlockState(fencePosition),
            world,
            fencePosition,
            Direction.NORTH);
        BlockState updatedBars = barsBlock.UpdateShape(
            world.GetBlockState(barsPosition),
            world,
            barsPosition,
            Direction.NORTH);
        BlockState updatedWall = wallBlock.UpdateShape(
            world.GetBlockState(wallPosition),
            world,
            wallPosition,
            Direction.NORTH);
        BlockState updatedPlant = plantBlock.UpdateShape(
            world.GetBlockState(plantPosition),
            world,
            plantPosition,
            Direction.UP,
            Blocks.AIR.DefaultState);

        Require(
            updatedFence.GetValue(CrossCollisionBlock.NORTH) &&
            updatedBars.GetValue(CrossCollisionBlock.NORTH) &&
            updatedWall.GetValue(WallBlock.NORTH_WALL) != WallSide.NONE,
            "Base-typed neighbour updates must dispatch to fence, iron-bar and wall connection logic.");
        Require(
            ReferenceEquals(updatedPlant, Blocks.AIR.DefaultState),
            "Base-typed double-plant updates must remove a lower half without its upper partner.");

        Require(
            world.GetFluidState(plantPosition).IsSourceOfType(Fluids.WATER),
            "Blocks that expose the generic waterlogged property must receive the default source-water fluid state.");

        var fluidTicks = (ProtoChunkTicks<Fluid>)world.GetChunk(ChunkPos.Zero).GetFluidTicks();
        Require(
            fluidTicks.HasScheduledTick(fencePosition, Fluids.WATER) &&
            fluidTicks.HasScheduledTick(barsPosition, Fluids.WATER) &&
            fluidTicks.HasScheduledTick(wallPosition, Fluids.WATER) &&
            fluidTicks.HasScheduledTick(plantPosition, Fluids.WATER),
            "Waterlogged fences, bars, walls and double plants must schedule water ticks after neighbour updates.");
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
