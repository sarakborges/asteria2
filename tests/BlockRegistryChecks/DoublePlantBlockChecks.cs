using Asteria.Content.Blocks;
using Asteria.World.LevelGen;
using Asteria.World.Level;
using Asteria.Serialization;
using Asteria.Content.Chunks.Status;
using Asteria.Content.Chunks;
using Asteria.Content.Blocks.StateProperties;
using Asteria.Content.Fluids;
using Asteria.Content.Registries;
using Asteria.Core;
using Asteria.World;

internal static class DoublePlantBlockChecks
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
        var plant = new DoublePlantBlock(
            BlockProperties.Of().NoCollision(),
            createIntrusiveRegistryHolder: false);
        plant.InitializeStateCaches();

        Require(
            plant.StateDefinition.PossibleStates.Count == 2 &&
            plant.DefaultState.GetValue(DoublePlantBlock.HALF) == DoubleBlockHalf.LOWER,
            "Double plants must expose lower and upper states and default to the lower half.");

        var level = new TestBlockGetter();
        BlockPos position = BlockPos.Zero;
        var waterloggedPlant = new WaterloggedDoublePlantBlock();
        waterloggedPlant.InitializeStateCaches();
        level.SetBlockState(position, Blocks.WATER.DefaultState);
        BlockState copiedWater = DoublePlantBlock.CopyWaterloggedFrom(
            level,
            position,
            waterloggedPlant.DefaultState);
        Require(
            copiedWater.GetValue(BlockStateProperties.WATERLOGGED),
            "Double-plant waterlogging must copy water at the target position when the state exposes WATERLOGGED.");

        level.SetBlockState(position.Below(), Blocks.STONE.DefaultState);
        Require(
            !plant.CanSurvive(plant.DefaultState, level, position),
            "The lower half must require a supports_vegetation block.");

        Holder<Block>.Reference stoneHolder = Blocks.STONE.BuiltInRegistryHolder ??
            throw new InvalidOperationException("Stone must have a built-in holder for double-plant tests.");
        var supportsVegetation = new[]
        {
            new KeyValuePair<TagKey<Block>, IEnumerable<Holder<Block>>>(
                BlockTags.SupportsVegetation,
                new Holder<Block>[] { stoneHolder })
        };
        BuiltInRegistries.Block.PrepareTagReload(supportsVegetation).Apply();
        try
        {
            Require(
                plant.CanPlaceAt(level, position),
                "A double plant must place when its lower support is valid and the upper position is replaceable.");

            level.SetBlockState(position, Blocks.STONE.DefaultState);
            Require(
                !plant.CanPlaceAt(level, position),
                "A double plant must reject placement when its lower position cannot be replaced.");
            level.SetBlockState(position, Blocks.AIR.DefaultState);

            level.SetBlockState(position.Above(), Blocks.STONE.DefaultState);
            Require(
                !plant.CanPlaceAt(level, position),
                "A double plant must reject placement when the upper block cannot be replaced.");
            level.SetBlockState(position.Above(), Blocks.AIR.DefaultState);

            BlockState upper = plant.DefaultState.SetValue(DoublePlantBlock.HALF, DoubleBlockHalf.UPPER);
            Require(
                !plant.CanSurvive(upper, level, position.Above()),
                "The upper half must require a matching lower half directly beneath it.");

            level.SetBlockState(position, plant.DefaultState);
            Require(
                plant.CanSurvive(upper, level, position.Above()),
                "The upper half must survive above the matching lower half.");

            Require(
                plant.UpdateShape(plant.DefaultState, level, position, Direction.UP, upper) == plant.DefaultState &&
                plant.UpdateShape(upper, level, position.Above(), Direction.DOWN, plant.DefaultState) == upper,
                "Matching upper/lower halves must remain connected during vertical neighbour updates.");

            Require(
                plant.UpdateShape(plant.DefaultState, level, position, Direction.UP, Blocks.AIR.DefaultState).IsAir &&
                plant.UpdateShape(upper, level, position.Above(), Direction.DOWN, Blocks.AIR.DefaultState).IsAir,
                "Removing either half must remove the counterpart on its matching vertical face.");

            level.SetBlockState(position.Below(), Blocks.AIR.DefaultState);
            Require(
                plant.UpdateShape(plant.DefaultState, level, position, Direction.DOWN, Blocks.AIR.DefaultState).IsAir,
                "The lower half must be removed when its vegetation support disappears.");

            LevelHeightAccessor heightAccessor = LevelHeightAccessor.Create(-64, 128);
            var world = new OverworldWorld(0x444F55424C45504CL, heightAccessor);
            NoiseBasedChunkGenerator generator = NoiseBasedChunkGenerator.CreateOverworld(0x444F55424C45504CL);
            (WorldGenRegion region, ProtoChunk center) = CreateRegion(world, generator, heightAccessor);
            BlockPos blockedGeneratedLower = new(4, 40, 5);
            Require(
                region.SetBlock(blockedGeneratedLower.Below(), Blocks.STONE.DefaultState, updateFlags: 2) &&
                region.SetBlock(blockedGeneratedLower.Above(), Blocks.STONE.DefaultState, updateFlags: 2) &&
                !DoublePlantBlock.PlaceAt(region, plant.DefaultState, blockedGeneratedLower, updateFlags: 2) &&
                center.GetBlockState(blockedGeneratedLower).IsAir,
                "DoublePlantBlock.PlaceAt must reject invalid placement without leaving a lower half.");

            BlockPos generatedLower = new(5, 40, 5);
            Require(
                region.SetBlock(generatedLower.Below(), Blocks.STONE.DefaultState, updateFlags: 2) &&
                plant.CanPlaceAt(region, generatedLower) &&
                DoublePlantBlock.PlaceAt(region, plant.DefaultState, generatedLower, updateFlags: 2),
                "World generation must place both halves when the support and upper space are valid.");

            BlockState generatedLowerState = center.GetBlockState(generatedLower);
            BlockState generatedUpperState = center.GetBlockState(generatedLower.Above());
            Require(
                ReferenceEquals(generatedLowerState.Block, plant) &&
                generatedLowerState.GetValue(DoublePlantBlock.HALF) == DoubleBlockHalf.LOWER &&
                ReferenceEquals(generatedUpperState.Block, plant) &&
                generatedUpperState.GetValue(DoublePlantBlock.HALF) == DoubleBlockHalf.UPPER,
                "Double-plant placement must write matching lower and upper states.");

            BlockPos waterloggedPosition = new(6, 40, 5);
            Require(
                region.SetBlock(waterloggedPosition.Below(), Blocks.STONE.DefaultState, updateFlags: 2) &&
                region.SetBlock(waterloggedPosition, Blocks.WATER.DefaultState, updateFlags: 2) &&
                region.SetBlock(waterloggedPosition.Above(), Blocks.WATER.DefaultState, updateFlags: 2) &&
                DoublePlantBlock.PlaceAt(
                    region,
                    waterloggedPlant.DefaultState,
                    waterloggedPosition,
                    updateFlags: 2),
                "World generation must place both waterlogged plant halves into replaceable water.");

            Require(
                center.GetBlockState(waterloggedPosition).GetValue(BlockStateProperties.WATERLOGGED) &&
                center.GetBlockState(waterloggedPosition.Above()).GetValue(BlockStateProperties.WATERLOGGED),
                "Double-plant placement must copy waterlogging independently for both halves.");
        }
        finally
        {
            BuiltInBlockTags.BindSupportedValues();
        }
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

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
