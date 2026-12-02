using System.Text.Json;
using Asteria.Content.Blocks;
using Asteria.Content.Fluids;
using Asteria.Content.Blocks.StateProperties;
using Asteria.Content.Chunks;
using Asteria.Content.Chunks.Status;
using Asteria.Content.Identifiers;
using Asteria.Content.Registries;
using Asteria.Core;
using Asteria.Serialization;
using Asteria.World;
using Asteria.World.Level;
using Asteria.World.LevelGen;
using Asteria.World.LevelGen.Features;
using Asteria.World.LevelGen.Features.StateProviders;
using Asteria.World.LevelGen.Placement;
using Asteria.World.Ticks;

internal static class SimpleBlockFeatureChecks
{
    private sealed class RejectingBlock : Block
    {
        public RejectingBlock()
            : base(BlockProperties.Of(), createIntrusiveRegistryHolder: false)
        {
        }

        public override bool CanSurvive(
            BlockState state,
            BlockGetter level,
            BlockPos position) => false;
    }

    private sealed record NullStateProvider : BlockStateProvider
    {
        public override BlockState GetState(
            BlockGetter level,
            IRandomSource random,
            BlockPos position) =>
            throw new InvalidOperationException("The optional state provider must return null.");

        public override BlockState? GetOptionalState(
            BlockGetter level,
            IRandomSource random,
            BlockPos position) => null;

        public override MapCodec<BlockStateProvider> Codec() =>
            throw new NotSupportedException("NullStateProvider is not serialized.");
    }

    public static void Run()
    {
        CheckFeatureTypeRegistrationAndCodec();
        CheckSimplePlacementAndSurvival();
        CheckScheduledTickUsesWorldTimeAndRegionOrder();
        CheckFallingBlocksScheduleWhenUnsupported();
        CheckFallingBlocksFallToSupport();
        CheckDoublePlantPlacement();
        CheckLeavesPlacementDistance();
        CheckLiquidFeatureSchedulesFluidTicks();
    }

    private static void CheckFeatureTypeRegistrationAndCodec()
    {
        DynamicOps<JsonElement> ops = JsonOps.INSTANCE;

        Require(
            BuiltInRegistries.FeatureType.Count == 1 &&
            BuiltInRegistries.FeatureType.ContainsKey(ResourceLocation.Parse("asteria:simple_block")) &&
            !BuiltInRegistries.FeatureType.ContainsKey(ResourceLocation.Parse("minecraft:simple_block")),
            "The Asteria feature registry must register SimpleBlockFeature under its own namespace.");

        Feature decoded = FeatureCodecs.DIRECT_CODEC
            .Parse(
                ops,
                ParseJson(
                    """{"type":"asteria:simple_block","to_place":{"type":"asteria:simple","state":{"id":"asteria:stone"}}}"""))
            .GetOrThrow();

        Require(
            decoded is SimpleBlockFeature feature &&
            feature.ToPlace.Value is SimpleStateProvider { State: var state } &&
            ReferenceEquals(state, Blocks.STONE.DefaultState) &&
            !feature.ScheduleTick,
            "SimpleBlockFeature must decode its required provider and default schedule_tick=false.");

        JsonElement encoded = FeatureCodecs.DIRECT_CODEC
            .EncodeStart(ops, decoded)
            .GetOrThrow();
        Require(
            ops.Get(encoded, "type").GetOrThrow().GetString() == "asteria:simple_block" &&
            ops.Get(encoded, "to_place").GetOrThrow().ValueKind == JsonValueKind.Object &&
            !ops.Get(encoded, "schedule_tick").TryGetResult(out _),
            "SimpleBlockFeature must encode the provider and omit the default schedule_tick field.");

        Feature scheduled = FeatureCodecs.DIRECT_CODEC
            .Parse(
                ops,
                ParseJson(
                    """{"type":"asteria:simple_block","to_place":{"type":"asteria:simple","state":{"id":"asteria:stone"}},"schedule_tick":true}"""))
            .GetOrThrow();
        Require(
            scheduled is SimpleBlockFeature { ScheduleTick: true },
            "SimpleBlockFeature must preserve an explicit schedule_tick=true field.");
    }

    private static void CheckSimplePlacementAndSurvival()
    {
        const long seed = 0x53494D504C45424CL;
        LevelHeightAccessor heightAccessor = LevelHeightAccessor.Create(-64, 128);
        var world = new OverworldWorld(seed, heightAccessor);
        NoiseBasedChunkGenerator generator = NoiseBasedChunkGenerator.CreateOverworld(seed);
        (WorldGenRegion region, ProtoChunk center) = CreateRegion(world, generator, heightAccessor);
        var origin = new BlockPos(5, 40, 7);

        var simple = new SimpleBlockFeature(BlockStateProvider.Of(Blocks.STONE));
        Require(
            simple.Place(region, generator, new LegacyRandomSource(1L), origin) &&
            ReferenceEquals(center.GetBlockState(origin), Blocks.STONE.DefaultState),
            "SimpleBlockFeature must place the provider's state at a surviving origin.");

        var rejectingBlock = new RejectingBlock();
        var rejectingFeature = new SimpleBlockFeature(
            BlockStateProvider.Of(rejectingBlock.DefaultState));
        var rejectedPosition = new BlockPos(6, 40, 7);

        Require(
            !rejectingFeature.Place(region, generator, new LegacyRandomSource(1L), rejectedPosition) &&
            center.GetBlockState(rejectedPosition).IsAir,
            "SimpleBlockFeature must not write a state whose block survival predicate rejects the origin.");

        var nullProviderFeature = new SimpleBlockFeature(
            Holder<BlockStateProvider>.Direct(new NullStateProvider()));
        var nullPosition = new BlockPos(7, 40, 7);
        Require(
            !nullProviderFeature.Place(region, generator, new LegacyRandomSource(1L), nullPosition) &&
            center.GetBlockState(nullPosition).IsAir,
            "SimpleBlockFeature must return false without writing when the provider returns no optional state.");
    }

    private static void CheckFallingBlocksScheduleWhenUnsupported()
    {
        const long seed = 0x46414C4C494E474CL;
        LevelHeightAccessor heightAccessor = LevelHeightAccessor.Create(-64, 128);
        var world = new OverworldWorld(seed, heightAccessor);
        NoiseBasedChunkGenerator generator = NoiseBasedChunkGenerator.CreateOverworld(seed);
        (WorldGenRegion region, ProtoChunk center) = CreateRegion(world, generator, heightAccessor);

        BlockPos fallingPosition = new(9, 42, 11);
        var sandFeature = new SimpleBlockFeature(BlockStateProvider.Of(Blocks.SAND));
        Require(
            sandFeature.Place(region, generator, new LegacyRandomSource(123L), fallingPosition),
            "SimpleBlockFeature must place unsupported sand.");

        var ticks = (ProtoChunkTicks<Block>)center.GetBlockTicks();
        SavedTick<Block> fallingTick = ticks.Pack(world.GetGameTime()).Single();
        Require(
            ReferenceEquals(fallingTick.Type, Blocks.SAND) &&
            fallingTick.Pos.Equals(fallingPosition),
            "Unsupported falling blocks must schedule a block tick even when schedule_tick is false.");

        BlockPos supportedPosition = new(10, 42, 11);
        Require(
            region.SetBlock(supportedPosition.Below(), Blocks.STONE.DefaultState, updateFlags: 2),
            "The support block must be written before testing supported gravel.");
        var gravelFeature = new SimpleBlockFeature(BlockStateProvider.Of(Blocks.GRAVEL));
        Require(
            gravelFeature.Place(region, generator, new LegacyRandomSource(123L), supportedPosition),
            "SimpleBlockFeature must place supported gravel.");
        Require(
            ticks.Pack(world.GetGameTime()).Count == 1,
            "Supported falling blocks must not enqueue unnecessary block ticks.");
    }

    private static void CheckFallingBlocksFallToSupport()
    {
        const long seed = 0x4752415649545953L;
        LevelHeightAccessor heightAccessor = LevelHeightAccessor.Create(-64, 128);
        var world = new OverworldWorld(seed, heightAccessor);
        NoiseBasedChunkGenerator generator = NoiseBasedChunkGenerator.CreateOverworld(seed);
        (WorldGenRegion region, ProtoChunk center) = CreateRegion(world, generator, heightAccessor);

        BlockPos position = new(9, 42, 11);
        BlockPos support = new(9, 35, 11);
        Require(
            region.SetBlock(support, Blocks.COBBLESTONE_WALL.DefaultState, updateFlags: 2) &&
            region.SetBlock(position, Blocks.SAND.DefaultState, updateFlags: 2),
            "The falling block and its partial support must be placed before the fall operation.");

        bool fell = ((FallingBlock)Blocks.SAND).TryFall(region, position);
        Require(
            fell &&
            center.GetBlockState(new BlockPos(9, 36, 11)).Block is SandBlock &&
            center.GetBlockState(position).IsAir,
            "Falling sand must settle at the first free position above a partial solid support.");

        BlockPos supportedPosition = new(10, 42, 11);
        Require(
            region.SetBlock(supportedPosition.Below(), Blocks.STONE.DefaultState, updateFlags: 2) &&
            region.SetBlock(supportedPosition, Blocks.GRAVEL.DefaultState, updateFlags: 2),
            "Supported gravel must be placed before checking the no-fall path.");

        Require(
            !((FallingBlock)Blocks.GRAVEL).TryFall(region, supportedPosition) &&
            center.GetBlockState(supportedPosition).Block is ColoredFallingBlock,
            "A supported gravel block must remain in place.");

        BlockPos bottomPosition = new(11, heightAccessor.GetMinY(), 11);
        Require(
            region.SetBlock(bottomPosition, Blocks.SAND.DefaultState, updateFlags: 2),
            "Sand at the minimum build height must be placed for boundary validation.");
        Require(
            !((FallingBlock)Blocks.SAND).TryFall(region, bottomPosition) &&
            center.GetBlockState(bottomPosition).Block is SandBlock,
            "Falling blocks must not move below the world's minimum build height.");
    }

    private static void CheckDoublePlantPlacement()
    {
        const long seed = 0x444F55424C45464CL;
        LevelHeightAccessor heightAccessor = LevelHeightAccessor.Create(-64, 128);
        var world = new OverworldWorld(seed, heightAccessor);
        NoiseBasedChunkGenerator generator = NoiseBasedChunkGenerator.CreateOverworld(seed);
        (WorldGenRegion region, ProtoChunk center) = CreateRegion(world, generator, heightAccessor);

        var plant = new DoublePlantBlock(
            BlockProperties.Of().NoCollision(),
            createIntrusiveRegistryHolder: false);
        plant.InitializeStateCaches();

        BlockPos position = new(12, 40, 12);
        Require(
            region.SetBlock(position.Below(), Blocks.DIRT.DefaultState, updateFlags: 2),
            "The vegetation support must be placed before testing double-plant features.");

        var feature = new SimpleBlockFeature(BlockStateProvider.Of(plant.DefaultState));
        Require(
            feature.Place(region, generator, new LegacyRandomSource(123L), position),
            "SimpleBlockFeature must place a double plant when both positions are available.");

        Require(
            center.GetBlockState(position).GetValue(DoublePlantBlock.HALF) == DoubleBlockHalf.LOWER &&
            center.GetBlockState(position.Above()).GetValue(DoublePlantBlock.HALF) == DoubleBlockHalf.UPPER,
            "SimpleBlockFeature must place both double-plant halves.");

        BlockPos blockedPosition = new(13, 40, 12);
        Require(
            region.SetBlock(blockedPosition.Below(), Blocks.DIRT.DefaultState, updateFlags: 2) &&
            region.SetBlock(blockedPosition.Above(), Blocks.STONE.DefaultState, updateFlags: 2),
            "The blocked double-plant test positions must be prepared.");
        Require(
            !feature.Place(region, generator, new LegacyRandomSource(123L), blockedPosition) &&
            center.GetBlockState(blockedPosition).IsAir,
            "SimpleBlockFeature must reject a double plant when its upper position is occupied.");
    }

    private static void CheckLeavesPlacementDistance()
    {
        const long seed = 0x4C45414646454154L;
        LevelHeightAccessor heightAccessor = LevelHeightAccessor.Create(-64, 128);
        var world = new OverworldWorld(seed, heightAccessor);
        NoiseBasedChunkGenerator generator = NoiseBasedChunkGenerator.CreateOverworld(seed);
        (WorldGenRegion region, ProtoChunk center) = CreateRegion(world, generator, heightAccessor);

        var leaves = new LeavesBlock(
            BlockProperties.Of().NoOcclusion().RandomTicks().Strength(0.2f),
            createIntrusiveRegistryHolder: false);
        leaves.InitializeStateCaches();

        Holder<Block>.Reference stoneHolder = Blocks.STONE.BuiltInRegistryHolder ??
            throw new InvalidOperationException("Stone must have a built-in holder for leaf feature tests.");
        var preventsDecay = new[]
        {
            new KeyValuePair<TagKey<Block>, IEnumerable<Holder<Block>>>(
                BlockTags.PreventsNearbyLeafDecay,
                new Holder<Block>[] { stoneHolder })
        };
        BuiltInRegistries.Block.PrepareTagReload(preventsDecay).Apply();
        try
        {
            BlockPos anchoredPosition = new(12, 40, 12);
            BlockPos isolatedPosition = new(14, 40, 12);
            Require(
                region.SetBlock(anchoredPosition.North(), Blocks.STONE.DefaultState, updateFlags: 2),
                "The leaf-distance anchor must be placed before the feature.");

            var feature = new SimpleBlockFeature(BlockStateProvider.Of(leaves.DefaultState));
            Require(
                feature.Place(region, generator, new LegacyRandomSource(123L), anchoredPosition) &&
                feature.Place(region, generator, new LegacyRandomSource(123L), isolatedPosition),
                "SimpleBlockFeature must place anchored and isolated leaves.");

            Require(
                center.GetBlockState(anchoredPosition).GetValue(LeavesBlock.DISTANCE) == 1 &&
                center.GetBlockState(isolatedPosition).GetValue(LeavesBlock.DISTANCE) == 7,
                "SimpleBlockFeature must calculate leaf distance from existing anchors during world generation.");
        }
        finally
        {
            BuiltInBlockTags.BindSupportedValues();
        }
    }

    private static void CheckLiquidFeatureSchedulesFluidTicks()
    {
        const long seed = 0x4C49515549444654L;
        LevelHeightAccessor heightAccessor = LevelHeightAccessor.Create(-64, 128);
        var world = new OverworldWorld(seed, heightAccessor);
        NoiseBasedChunkGenerator generator = NoiseBasedChunkGenerator.CreateOverworld(seed);
        (WorldGenRegion region, ProtoChunk center) = CreateRegion(world, generator, heightAccessor);

        BlockPos waterPosition = new(5, 40, 5);
        BlockPos lavaPosition = new(6, 40, 5);
        Require(
            new SimpleBlockFeature(BlockStateProvider.Of(Blocks.WATER.DefaultState))
                .Place(region, generator, new LegacyRandomSource(123L), waterPosition) &&
            new SimpleBlockFeature(BlockStateProvider.Of(Blocks.LAVA.DefaultState))
                .Place(region, generator, new LegacyRandomSource(123L), lavaPosition),
            "SimpleBlockFeature must place source water and lava.");

        var fluidTicks = (ProtoChunkTicks<Fluid>)center.GetFluidTicks();
        Require(
            fluidTicks.HasScheduledTick(waterPosition, Fluids.WATER) &&
            fluidTicks.HasScheduledTick(lavaPosition, Fluids.LAVA),
            "Generated source liquids must schedule their initial fluid ticks.");
    }

    private static void CheckScheduledTickUsesWorldTimeAndRegionOrder()
    {
        const long seed = 0x5449434B53494D50L;
        LevelHeightAccessor heightAccessor = LevelHeightAccessor.Create(-64, 128);
        var world = new OverworldWorld(seed, heightAccessor);
        world.SetGameTime(500L);
        NoiseBasedChunkGenerator generator = NoiseBasedChunkGenerator.CreateOverworld(seed);
        (WorldGenRegion region, ProtoChunk center) = CreateRegion(world, generator, heightAccessor);
        var position = new BlockPos(9, 42, 11);
        var feature = new SimpleBlockFeature(
            Holder<BlockStateProvider>.Direct(BlockStateProvider.Of(Blocks.GRASS_BLOCK)),
            ScheduleTick: true);

        Require(
            feature.Place(region, generator, new LegacyRandomSource(123L), position),
            "SimpleBlockFeature with schedule_tick must still report a successful block placement.");

        var ticks = (ProtoChunkTicks<Block>)center.GetBlockTicks();
        SavedTick<Block> tick = ticks.Pack(world.GetGameTime()).Single();
        Require(
            ReferenceEquals(tick.Type, Blocks.GRASS_BLOCK) &&
            tick.Pos.Equals(position) &&
            tick.Delay == 0 &&
            ReferenceEquals(tick.Priority, TickPriority.NORMAL),
            "ProtoChunkTicks must persist generation-time block ticks as zero-delay SavedTick entries.");
    }

    private static (WorldGenRegion Region, ProtoChunk Center) CreateRegion(
        OverworldWorld world,
        NoiseBasedChunkGenerator generator,
        LevelHeightAccessor heightAccessor)
    {
        PalettedContainerFactory factory = PalettedContainerFactory.CreateBuiltIn();
        ChunkStep step = ChunkPyramid.GenerationPyramid.GetStepTo(ChunkStatus.FEATURES);
        var chunks = new List<ProtoChunk>();
        ProtoChunk? center = null;

        for (int x = -1; x <= 1; x++)
        for (int z = -1; z <= 1; z++)
        {
            var chunk = new ProtoChunk(
                new Asteria.World.ChunkPos(x, z),
                heightAccessor,
                factory);
            chunk.SetPersistedStatus(ChunkStatus.TERRAIN);
            chunks.Add(chunk);
            if (x == 0 && z == 0)
                center = chunk;
        }

        ProtoChunk centerChunk = center ??
            throw new InvalidOperationException("The center test chunk was not created.");
        WorldGenRegion region = world.CreateWorldGenRegion(
            step,
            centerChunk,
            chunks.Cast<ChunkAccess>());

        return (region, centerChunk);
    }

    private static JsonElement ParseJson(string json) =>
        JsonDocument.Parse(json).RootElement.Clone();

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
