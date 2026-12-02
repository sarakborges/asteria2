using Asteria.Content.Chunks;
using Asteria.Content.Blocks;
using Asteria.Content.Fluids;
using Asteria.World;
using Asteria.Content.Chunks.Status;
using Asteria.Core;
using Asteria.World.Level;
using Asteria.World.Ticks;

internal static class OverworldWorldChecks
{
    public static void Run()
    {
        CheckGetChunkRunsTheGenerationPyramid();
        CheckGenerationCachePruning();
        CheckScheduledFallingBlockTicks();
        CheckTickAdvancesWorldAndDispatchesDueUpdates();
    }

    private static void CheckGetChunkRunsTheGenerationPyramid()
    {
        const long seed = 0x4F5652574F524C44L;
        LevelHeightAccessor heightAccessor = LevelHeightAccessor.Create(-16, 48);
        var world = new OverworldWorld(seed, heightAccessor);
        ChunkPos position = new(-4, 7);

        ProtoChunk generated = world.GetChunk(position);
        Require(
            ReferenceEquals(generated.GetPersistedStatus(), ChunkStatus.LIGHT) &&
            generated.IsLightCorrect(),
            "OverworldWorld.GetChunk must execute INITIALIZE_LIGHT and LIGHT before publishing a light-correct chunk.");

        int biomeCells = 0;
        foreach (ChunkSection section in generated.GetSections())
            section.GetBiomes().GetAll(_ => biomeCells++);
        Require(
            biomeCells > 0,
            "The runtime-generated center chunk must contain its populated BIOMES palette.");

        Require(
            world.LoadedChunkCount == 1 &&
            world.GetLoadedChunks().Count == 1 &&
            world.TryGetChunk(position, out ProtoChunk? cached) &&
            ReferenceEquals(cached, generated),
            "Only the light-ready center chunk may be published through the world's loaded-chunk cache.");

        ChunkPos initializedNeighborPosition = new(position.X + 1, position.Z);
        ProtoChunk? initializedNeighbor =
            world.GetChunkForLighting(initializedNeighborPosition.X, initializedNeighborPosition.Z) as ProtoChunk;
        Require(
            !world.TryGetChunk(initializedNeighborPosition, out _) &&
            initializedNeighbor is not null &&
            ReferenceEquals(initializedNeighbor.GetPersistedStatus(), ChunkStatus.INITIALIZE_LIGHT),
            "The light engine must see already generated staging neighbors after FEATURES/INITIALIZE_LIGHT without publishing them to world reads.");

        ChunkPos dependencyPosition = new(position.X + 2, position.Z);
        Require(
            !world.TryGetChunk(dependencyPosition, out _) &&
            world.GetChunkForLighting(dependencyPosition.X, dependencyPosition.Z) is null,
            "The light engine must not see terrain-only staging chunks or trigger their generation.");

        Require(
            ReferenceEquals(world.GetChunk(position), generated) &&
            world.LoadedChunkCount == 1,
            "A repeated light-ready chunk request must return the cached instance without republishing dependencies.");

        Require(
            world.UnloadChunk(position) &&
            !world.TryGetChunk(position, out _),
            "Unloading a light-ready chunk must remove it from both public and generation caches.");

        ProtoChunk regenerated = world.GetChunk(position);
        Require(
            !ReferenceEquals(regenerated, generated) &&
            ReferenceEquals(regenerated.GetPersistedStatus(), ChunkStatus.LIGHT) &&
            regenerated.IsLightCorrect() &&
            world.LoadedChunkCount == 1,
            "An unloaded center chunk must be regenerated through LIGHT before it becomes visible again.");
    }

    private static void CheckGenerationCachePruning()
    {
        const long seed = 0x4341434845505255L;
        LevelHeightAccessor heightAccessor = LevelHeightAccessor.Create(-16, 48);
        var world = new OverworldWorld(seed, heightAccessor);
        ChunkPos firstPosition = new(-10, 4);
        ChunkPos adjacentPosition = new(firstPosition.X + 1, firstPosition.Z);

        ProtoChunk first = world.GetChunk(firstPosition);
        Require(
            world.CachedGenerationChunkCount == 23 * 23,
            "One loaded light-ready chunk must retain exactly its 23-by-23 generation and lighting dependency window.");

        ProtoChunk adjacent = world.GetChunk(adjacentPosition);
        Require(
            world.LoadedChunkCount == 2 &&
            world.CachedGenerationChunkCount == 24 * 23,
            "Adjacent loaded chunks must share their overlapping 23-by-23 generation and lighting dependency windows.");

        Require(
            world.UnloadChunk(firstPosition) &&
            world.LoadedChunkCount == 1 &&
            world.CachedGenerationChunkCount == 23 * 23 &&
            world.TryGetChunk(adjacentPosition, out ProtoChunk? cachedAdjacent) &&
            ReferenceEquals(cachedAdjacent, adjacent),
            "Unloading one chunk must retain exactly the 23-by-23 dependency window still required by its loaded neighbor.");

        Require(
            ReferenceEquals(world.GetChunk(firstPosition), first) &&
            world.LoadedChunkCount == 2,
            "A light-ready chunk retained as a loaded neighbor's dependency must be safely reusable.");

        Require(
            world.UnloadChunk(firstPosition) &&
            world.UnloadChunk(adjacentPosition) &&
            world.LoadedChunkCount == 0 &&
            world.CachedGenerationChunkCount == 0,
            "Unloading the final public chunk must release every intermediate generation chunk.");

        ProtoChunk regenerated = world.GetChunk(firstPosition);
        Require(
            !ReferenceEquals(regenerated, first) &&
            ReferenceEquals(regenerated.GetPersistedStatus(), ChunkStatus.LIGHT) &&
            regenerated.IsLightCorrect() &&
            world.CachedGenerationChunkCount == 23 * 23,
            "A chunk requested after its entire dependency window was released must be regenerated.");
    }

    private static void CheckScheduledFallingBlockTicks()
    {
        const long seed = 0x46414C4C5449434BL;
        LevelHeightAccessor heightAccessor = LevelHeightAccessor.Create(-16, 48);
        var world = new OverworldWorld(seed, heightAccessor);

        BlockPos supportPosition = new(0, 3, 0);
        BlockPos fallingPosition = new(0, 10, 0);
        BlockPos nonFallingPosition = new(1, 10, 0);

        BlockPos replacedFallingPosition = new(2, 10, 0);

        Require(
            world.SetBlock(supportPosition, Blocks.COBBLESTONE_WALL.DefaultState, updateFlags: 2) &&
            world.SetBlock(fallingPosition, Blocks.SAND.DefaultState, updateFlags: 2) &&
            world.SetBlock(nonFallingPosition, Blocks.STONE.DefaultState, updateFlags: 2) &&
            world.SetBlock(replacedFallingPosition, Blocks.SAND.DefaultState, updateFlags: 2),
            "The world must contain the falling block, partial support and an unrelated block before tick dispatch.");

        for (int y = supportPosition.GetY() + 1; y < fallingPosition.GetY(); y++)
        {
            Require(
                world.SetBlock(new BlockPos(fallingPosition.GetX(), y, fallingPosition.GetZ()), Blocks.AIR.DefaultState, updateFlags: 2),
                "The falling sand column above partial support must be clear before scheduled settlement.");
        }

        world.ScheduleBlockTick(fallingPosition, Blocks.SAND, delay: 2);
        world.ScheduleFluidTick(fallingPosition, Fluids.WATER, delay: 3);
        world.ScheduleFluidTick(nonFallingPosition, Fluids.EMPTY, delay: 2);
        world.ScheduleBlockTick(nonFallingPosition, Blocks.STONE, delay: 2);
        world.ScheduleBlockTick(replacedFallingPosition, Blocks.SAND, delay: 2);
        Require(
            world.SetBlock(replacedFallingPosition, Blocks.STONE.DefaultState, updateFlags: 2),
            "The scheduled falling block must be replaceable before its stale tick is dispatched.");

        world.SetGameTime(1L);
        Require(
            world.ProcessScheduledBlockTicks() == 0 &&
            ReferenceEquals(world.GetBlockState(fallingPosition).Block, Blocks.SAND),
            "A scheduled block tick must not execute before its trigger time.");

        world.SetGameTime(2L);
        Require(
            world.ProcessScheduledBlockTicks() == 1 &&
            world.GetBlockState(fallingPosition).IsAir &&
            world.GetBlockState(new BlockPos(0, 4, 0)).Block is SandBlock &&
            ReferenceEquals(world.GetBlockState(replacedFallingPosition).Block, Blocks.STONE),
            "The local world tick dispatcher must settle scheduled sand above partial collision support.");

        ProtoChunk chunk = world.GetChunk(ChunkPos.Zero);
        var remainingTicks = (ProtoChunkTicks<Block>)chunk.GetBlockTicks();
        var fluidTicks = (ProtoChunkTicks<Fluid>)chunk.GetFluidTicks();
        Require(
            fluidTicks.HasScheduledTick(fallingPosition, Fluids.WATER) &&
            fluidTicks.HasScheduledTick(nonFallingPosition, Fluids.EMPTY),
            "Fluid ticks must be persisted independently from block ticks in proto chunks.");

        Require(
            world.ProcessScheduledFluidTicks() == 0 &&
            fluidTicks.HasScheduledTick(fallingPosition, Fluids.WATER) &&
            fluidTicks.HasScheduledTick(nonFallingPosition, Fluids.EMPTY),
            "Future fluid ticks and due ticks without handlers must remain queued.");

        world.SetGameTime(3L);
        Require(
            world.ProcessScheduledFluidTicks() == 0 &&
            !fluidTicks.HasScheduledTick(fallingPosition, Fluids.WATER) &&
            fluidTicks.HasScheduledTick(nonFallingPosition, Fluids.EMPTY),
            "A due fluid tick must be removed after execution while unsupported fluid handlers remain queued.");

        Require(
            remainingTicks.Count() == 1 &&
            remainingTicks.HasScheduledTick(nonFallingPosition, Blocks.STONE),
            "The falling-block dispatcher must leave unrelated block ticks queued for their own handlers.");

        Require(
            world.ProcessScheduledBlockTicks() == 0 &&
            remainingTicks.Count() == 1,
            "Processed falling-block ticks must not execute or enqueue a second time.");
    }

    private static void CheckTickAdvancesWorldAndDispatchesDueUpdates()
    {
        var world = new OverworldWorld(
            0x574F524C44544943L,
            LevelHeightAccessor.Create(-16, 48));

        BlockPos sandPosition = new(0, 10, 0);
        BlockPos waterPosition = new(3, 10, 0);
        Require(
            world.SetBlock(new BlockPos(0, 5, 0), Blocks.COBBLESTONE_WALL.DefaultState, updateFlags: 2) &&
            world.SetBlock(sandPosition, Blocks.SAND.DefaultState, updateFlags: 2) &&
            world.SetBlock(waterPosition.Below(), Blocks.STONE.DefaultState, updateFlags: 2) &&
            world.SetBlock(waterPosition.North(), Blocks.STONE.DefaultState, updateFlags: 2) &&
            world.SetBlock(waterPosition.South(), Blocks.STONE.DefaultState, updateFlags: 2) &&
            world.SetBlock(waterPosition.West(), Blocks.STONE.DefaultState, updateFlags: 2) &&
            world.SetBlock(waterPosition.East().Below(), Blocks.STONE.DefaultState, updateFlags: 2) &&
            world.SetBlock(waterPosition.East(), Blocks.AIR.DefaultState, updateFlags: 2) &&
            world.SetBlock(waterPosition, Blocks.WATER.DefaultState, updateFlags: 2),
            "The tick integration fixtures must be placed before scheduling their updates.");

        for (int y = 6; y < sandPosition.GetY(); y++)
        {
            Require(
                world.SetBlock(new BlockPos(sandPosition.GetX(), y, sandPosition.GetZ()), Blocks.AIR.DefaultState, updateFlags: 2),
                "The falling sand column above partial support must be clear before the integrated world tick.");
        }

        world.ScheduleBlockTick(sandPosition, Blocks.SAND, delay: 1);
        world.ScheduleFluidTick(waterPosition, Fluids.WATER, delay: 2);

        Require(
            world.Tick() == 1 &&
            world.GetGameTime() == 1 &&
            world.GetBlockState(new BlockPos(0, 6, 0)).Block is SandBlock &&
            world.GetFluidState(waterPosition.East()).IsEmpty(),
            "The first world tick must execute due gravity but leave later fluid updates pending.");

        Require(
            world.Tick() == 1 &&
            world.GetGameTime() == 2 &&
            ReferenceEquals(world.GetFluidState(waterPosition.East()).Fluid, Fluids.FLOWING_WATER),
            "The second world tick must execute the fluid update when its trigger time arrives.");
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
