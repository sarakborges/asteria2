using Asteria.Content.Blocks;
using Asteria.Content.Fluids;
using Asteria.Content.Materials;
using Asteria.Content.Registries;
using Asteria.Core;
using Asteria.World;
using Asteria.World.Level;
using Asteria.World.Ticks;

internal static class LeavesBlockChecks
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
        LeavesBlock oakLeaves = Blocks.OAK_LEAVES as LeavesBlock ??
            throw new InvalidOperationException("Oak leaves must use the shared LeavesBlock implementation.");
        LeavesBlock spruceLeaves = Blocks.SPRUCE_LEAVES as LeavesBlock ??
            throw new InvalidOperationException("Spruce leaves must use the shared LeavesBlock implementation.");
        LeavesBlock birchLeaves = Blocks.BIRCH_LEAVES as LeavesBlock ??
            throw new InvalidOperationException("Birch leaves must use the shared LeavesBlock implementation.");
        LeavesBlock jungleLeaves = Blocks.JUNGLE_LEAVES as LeavesBlock ??
            throw new InvalidOperationException("Jungle leaves must use the shared LeavesBlock implementation.");
        LeavesBlock acaciaLeaves = Blocks.ACACIA_LEAVES as LeavesBlock ??
            throw new InvalidOperationException("Acacia leaves must use the shared LeavesBlock implementation.");
        LeavesBlock darkOakLeaves = Blocks.DARK_OAK_LEAVES as LeavesBlock ??
            throw new InvalidOperationException("Dark oak leaves must use the shared LeavesBlock implementation.");
        LeavesBlock cherryLeaves = Blocks.CHERRY_LEAVES as LeavesBlock ??
            throw new InvalidOperationException("Cherry leaves must use the shared LeavesBlock implementation.");
        LeavesBlock paleOakLeaves = Blocks.PALE_OAK_LEAVES as LeavesBlock ??
            throw new InvalidOperationException("Pale oak leaves must use the shared LeavesBlock implementation.");
        LeavesBlock redPoplarLeaves = Blocks.RED_POPLAR_LEAVES as LeavesBlock ??
            throw new InvalidOperationException("Red poplar leaves must use the shared LeavesBlock implementation.");
        LeavesBlock orangePoplarLeaves = Blocks.ORANGE_POPLAR_LEAVES as LeavesBlock ??
            throw new InvalidOperationException("Orange poplar leaves must use the shared LeavesBlock implementation.");
        LeavesBlock yellowPoplarLeaves = Blocks.YELLOW_POPLAR_LEAVES as LeavesBlock ??
            throw new InvalidOperationException("Yellow poplar leaves must use the shared LeavesBlock implementation.");
        LeavesBlock mangroveLeaves = Blocks.MANGROVE_LEAVES as LeavesBlock ??
            throw new InvalidOperationException("Mangrove leaves must use the shared LeavesBlock implementation.");
        LeavesBlock azaleaLeaves = Blocks.AZALEA_LEAVES as LeavesBlock ??
            throw new InvalidOperationException("Azalea leaves must use the shared LeavesBlock implementation.");
        LeavesBlock floweringAzaleaLeaves = Blocks.FLOWERING_AZALEA_LEAVES as LeavesBlock ??
            throw new InvalidOperationException("Flowering azalea leaves must use the shared LeavesBlock implementation.");
        LeavesBlock[] registeredLeaves = [oakLeaves, spruceLeaves, birchLeaves, jungleLeaves, acaciaLeaves, darkOakLeaves, mangroveLeaves, azaleaLeaves, floweringAzaleaLeaves];
        Require(
            registeredLeaves.Length == 9 &&
            registeredLeaves.Distinct().Count() == 9 &&
            registeredLeaves.All(static leaves =>
                leaves.StateDefinition.PossibleStates.Count == 28 &&
                ReferenceEquals(leaves.Properties.MapColorValue(leaves.DefaultState), MapColor.PLANT) &&
                leaves.Properties.DestroyTimeValue == 0.2f &&
                leaves.Properties.IsRandomlyTickingValue &&
                !leaves.DefaultState.CanOcclude &&
                leaves.Properties.IgnitedByLavaValue &&
                leaves.Properties.PushReactionValue == PushReaction.DESTROY),
            "Oak and spruce leaves must be distinct LeavesBlock instances with 28 states and vanilla leaf properties.");

        Require(
            cherryLeaves.StateDefinition.PossibleStates.Count == 28 &&
            ReferenceEquals(cherryLeaves.Properties.MapColorValue(cherryLeaves.DefaultState), MapColor.COLOR_PINK) &&
            cherryLeaves.Properties.DestroyTimeValue == 0.2f &&
            cherryLeaves.Properties.IsRandomlyTickingValue &&
            !cherryLeaves.DefaultState.CanOcclude &&
            cherryLeaves.Properties.IgnitedByLavaValue &&
            cherryLeaves.Properties.PushReactionValue == PushReaction.DESTROY,
            "Cherry leaves must preserve the 28-state LeavesBlock behavior with the pink map color and vanilla 0.2-strength leaf properties.");

        Require(
            paleOakLeaves.StateDefinition.PossibleStates.Count == 28 &&
            ReferenceEquals(paleOakLeaves.Properties.MapColorValue(paleOakLeaves.DefaultState), MapColor.METAL) &&
            paleOakLeaves.Properties.DestroyTimeValue == 0.2f &&
            paleOakLeaves.Properties.IsRandomlyTickingValue &&
            !paleOakLeaves.DefaultState.CanOcclude &&
            paleOakLeaves.Properties.IgnitedByLavaValue &&
            paleOakLeaves.Properties.PushReactionValue == PushReaction.DESTROY,
            "Pale oak leaves must preserve the 28-state LeavesBlock behavior with the metal map color and vanilla 0.2-strength leaf properties.");

        Require(
            redPoplarLeaves.StateDefinition.PossibleStates.Count == 28 &&
            orangePoplarLeaves.StateDefinition.PossibleStates.Count == 28 &&
            yellowPoplarLeaves.StateDefinition.PossibleStates.Count == 28 &&
            ReferenceEquals(redPoplarLeaves.Properties.MapColorValue(redPoplarLeaves.DefaultState), MapColor.COLOR_RED) &&
            ReferenceEquals(orangePoplarLeaves.Properties.MapColorValue(orangePoplarLeaves.DefaultState), MapColor.COLOR_ORANGE) &&
            ReferenceEquals(yellowPoplarLeaves.Properties.MapColorValue(yellowPoplarLeaves.DefaultState), MapColor.COLOR_YELLOW) &&
            new[] { redPoplarLeaves, orangePoplarLeaves, yellowPoplarLeaves }.All(static leaves =>
                leaves.Properties.DestroyTimeValue == 0.2f &&
                leaves.Properties.IsRandomlyTickingValue &&
                !leaves.DefaultState.CanOcclude &&
                leaves.Properties.IgnitedByLavaValue &&
                leaves.Properties.PushReactionValue == PushReaction.DESTROY),
            "Poplar leaves must be three distinct color-fixed leaf variants with the shared 28-state decay behavior and vanilla leaf properties.");

        var leaves = new LeavesBlock(
            BlockProperties.Of().NoOcclusion().RandomTicks().Strength(0.2f),
            createIntrusiveRegistryHolder: false);
        leaves.InitializeStateCaches();

        Require(
            leaves.StateDefinition.PossibleStates.Count == 28 &&
            leaves.DefaultState.GetValue(LeavesBlock.DISTANCE) == 7 &&
            !leaves.DefaultState.GetValue(LeavesBlock.PERSISTENT) &&
            !leaves.DefaultState.GetValue(LeavesBlock.WATERLOGGED),
            "Leaves must expose 7 distance values, persistence and waterlogging with vanilla defaults.");

        Require(
            leaves.GetBlockSupportShape(leaves.DefaultState, EmptyBlockGetter.Instance, BlockPos.Zero).IsEmpty() &&
            leaves.GetLightDampening(leaves.DefaultState) == 1,
            "Leaves must provide no block-support face and dampen light by one.");

        BlockState placedLeaves = leaves.CreatePlacementState(persistent: true, waterlogged: true);
        Require(
            placedLeaves.GetValue(LeavesBlock.DISTANCE) == 7 &&
            placedLeaves.GetValue(LeavesBlock.PERSISTENT) &&
            placedLeaves.GetValue(LeavesBlock.WATERLOGGED),
            "Leaf placement must start at maximum distance and preserve persistence and waterlogging.");

        Require(
            leaves.IsRandomlyTickingState(leaves.DefaultState) &&
            !leaves.IsRandomlyTickingState(placedLeaves) &&
            !leaves.IsRandomlyTickingState(leaves.DefaultState.SetValue(LeavesBlock.DISTANCE, 6)),
            "Only non-persistent leaves at maximum distance must receive random ticks.");

        Require(
            leaves.ShouldDecay(leaves.DefaultState) &&
            !leaves.ShouldDecay(leaves.DefaultState.SetValue(LeavesBlock.PERSISTENT, true)) &&
            !leaves.ShouldDecay(leaves.DefaultState.SetValue(LeavesBlock.DISTANCE, 6)),
            "Only non-persistent leaves at maximum distance may decay.");

        BlockState waterlogged = leaves.CreatePlacementState(persistent: true, waterlogged: true);
        Require(
            waterlogged.GetValue(LeavesBlock.PERSISTENT) &&
            ReferenceEquals(waterlogged.GetFluidState(), Fluids.WATER.DefaultFluidState),
            "Leaf placement must preserve persistence and waterlogging.");

        var level = new TestBlockGetter();
        BlockPos position = BlockPos.Zero;
        BlockState nearbyLeaves = leaves.DefaultState.SetValue(LeavesBlock.DISTANCE, 3);
        level.SetBlockState(position.North(), nearbyLeaves);
        BlockState distanceFour = leaves.UpdateDistance(leaves.DefaultState, level, position);
        Require(
            distanceFour.GetValue(LeavesBlock.DISTANCE) == 4,
            "Leaf distance must increase by one from the nearest neighbouring leaf.");

        foreach (Direction direction in new[]
        {
            Direction.DOWN,
            Direction.UP,
            Direction.NORTH,
            Direction.SOUTH,
            Direction.WEST,
            Direction.EAST
        })
        {
            var directionalLevel = new TestBlockGetter();
            directionalLevel.SetBlockState(
                position.Relative(direction),
                leaves.DefaultState.SetValue(LeavesBlock.DISTANCE, 2));
            Require(
                leaves.UpdateDistance(leaves.DefaultState, directionalLevel, position)
                    .GetValue(LeavesBlock.DISTANCE) == 3,
                $"Leaf distance propagation must include the {direction} neighbour.");
        }

        Require(
            LeavesBlock.GetOptionalDistanceAt(nearbyLeaves) == 3,
            "Leaves must expose their stored distance through the optional-distance helper.");

        Require(
            LeavesBlock.GetDistanceAt(Blocks.STONE.DefaultState) == 7 &&
            LeavesBlock.GetOptionalDistanceAt(Blocks.STONE.DefaultState) is null,
            "Blocks without leaf distance or decay-prevention tags must have no optional distance.");

        BlockPos isolatedPosition = new(20, 40, 20);
        Require(
            leaves.UpdateDistance(leaves.DefaultState, level, isolatedPosition)
                .GetValue(LeavesBlock.DISTANCE) == 7,
            "Leaves without nearby decay-preventing blocks must retain the maximum distance.");

        Holder<Block>.Reference stoneHolder = Blocks.STONE.BuiltInRegistryHolder ??
            throw new InvalidOperationException("Stone must have a built-in holder for leaf-distance tests.");
        var preventsDecay = new[]
        {
            new KeyValuePair<TagKey<Block>, IEnumerable<Holder<Block>>>(
                BlockTags.PreventsNearbyLeafDecay,
                new Holder<Block>[] { stoneHolder })
        };
        BuiltInRegistries.Block.PrepareTagReload(preventsDecay).Apply();
        try
        {
            Require(
                LeavesBlock.GetOptionalDistanceAt(Blocks.STONE.DefaultState) == 0 &&
                LeavesBlock.GetDistanceAt(Blocks.STONE.DefaultState) == 0,
                "Blocks in prevents_nearby_leaf_decay must act as distance-zero leaf anchors.");

            level.SetBlockState(position.Above(), Blocks.STONE.DefaultState);
            BlockState distanceOne = leaves.UpdateDistance(leaves.DefaultState, level, position);
            Require(
                distanceOne.GetValue(LeavesBlock.DISTANCE) == 1,
                "A decay-preventing block directly above leaves must reduce their distance to one.");

            Require(
                !leaves.ShouldScheduleDistanceUpdate(
                    leaves.DefaultState.SetValue(LeavesBlock.DISTANCE, 1),
                    Blocks.STONE.DefaultState),
                "A leaf adjacent to a distance-zero anchor must not schedule an unnecessary distance update.");
        }
        finally
        {
            BuiltInBlockTags.BindSupportedValues();
        }

        level.SetBlockState(position.South(), leaves.DefaultState.SetValue(LeavesBlock.DISTANCE, 1));
        BlockState nearestDistance = leaves.UpdateDistance(leaves.DefaultState, level, position);
        Require(
            nearestDistance.GetValue(LeavesBlock.DISTANCE) == 2,
            "Leaf distance must use the minimum across all neighbouring leaf distances.");

        CheckScheduledDistanceUpdate(leaves);

        Require(
            leaves.ShouldScheduleDistanceUpdate(
                leaves.DefaultState,
                Blocks.STONE.DefaultState),
            "Leaves with a stale distance must schedule a distance recalculation after neighbour changes.");
    }

    private static void CheckScheduledDistanceUpdate(LeavesBlock leaves)
    {
        LevelHeightAccessor heightAccessor = LevelHeightAccessor.Create(-16, 48);
        var world = new OverworldWorld(0x4C4541465449434BL, heightAccessor);
        BlockPos position = new(0, 10, 0);
        BlockPos neighbourPosition = position.North();

        BlockState leafState = leaves.CreatePlacementState(persistent: false, waterlogged: false);
        BlockState nearbyLeaf = leafState.SetValue(LeavesBlock.DISTANCE, 1);
        Require(
            world.SetBlock(position, leafState, updateFlags: 2) &&
            world.SetBlock(neighbourPosition, nearbyLeaf, updateFlags: 2),
            "Leaves must be placed before scheduling a distance update.");

        Block leavesBlock = leaves;
        leavesBlock.UpdateShape(
            world.GetBlockState(position),
            world,
            position,
            Direction.NORTH,
            world.GetBlockState(neighbourPosition));

        world.SetGameTime(1L);
        Require(
            world.ProcessScheduledBlockTicks() == 1 &&
            world.GetBlockState(position).GetValue(LeavesBlock.DISTANCE) == 2,
            "The local scheduled-tick dispatcher must recalculate leaf distance from neighbouring leaves.");

        BlockPos waterloggedPosition = new(1, 10, 0);
        Require(
            world.SetBlock(
                waterloggedPosition,
                leaves.CreatePlacementState(persistent: false, waterlogged: true),
                updateFlags: 2),
            "A waterlogged leaf must be placed before testing fluid tick scheduling.");

        leavesBlock.UpdateShape(
            world.GetBlockState(waterloggedPosition),
            world,
            waterloggedPosition,
            Direction.NORTH,
            Blocks.STONE.DefaultState);

        var fluidTicks = (ProtoChunkTicks<Fluid>)world.GetChunk(ChunkPos.Zero).GetFluidTicks();
        Require(
            fluidTicks.HasScheduledTick(waterloggedPosition, Fluids.WATER),
            "Waterlogged leaves must schedule a water fluid tick after neighbour updates.");
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
