using Asteria.Content.Blocks;
using Asteria.Content.Blocks.StateProperties;
using BuiltInFluids = Asteria.Content.Fluids.Fluids;
using Asteria.Content.Fluids;
using Asteria.Core;
using Asteria.Content.Materials;
using Asteria.Core.Shapes;
using Asteria.World;
using Asteria.World.Pathfinding;

internal static class BlockBehaviorChecks
{
    private static List<string>? _constructorOrderEvents;

    private sealed class OverrideBlock : Block
    {
        public OverrideBlock()
            : base(BlockProperties.Of(), createIntrusiveRegistryHolder: false)
        {
            InitializeStateCaches();
        }

        public override bool IsPathfindable(BlockState state, PathComputationType type) =>
            type == PathComputationType.WATER;

        public override long GetSeed(BlockState state, BlockPos position) => 987654321L;

        public override bool SkipRendering(
            BlockState state,
            BlockState neighborState,
            Direction direction) =>
            ReferenceEquals(neighborState.Block, this) &&
            ReferenceEquals(direction, Direction.UP);
    }

    public static void Run()
    {
        CheckPathComputationTypes();
        CheckDefaultPathfindability();
        CheckPathfindabilityOverride();
        CheckSkipRendering();
        CheckFluidReplacement();
        CheckBlockSeed();
        CheckOffsetCacheValidation();
        CheckDefaultViewBlockingTracksSuffocationProperty();
        CheckRedstoneConductorPredicate();
        CheckDefaultDestroyTime();
        CheckPropertiesFullCopy();
        CheckSelectedBaseTerrainBlocks();
        CheckWoodBaseBlocks();
        CheckBambooMosaic();
        CheckTuffVariants();
        CheckMetalStorageBlocks();
        CheckIgneousRockBlocks();
        CheckBuiltInStairs();
        CheckPolishedGranite();
        CheckBasaltBlocks();
        CheckBlackstoneBlocks();
        CheckPolishedBlackstoneBrickBlocks();
        CheckCobblestoneBlocks();
        CheckStoneBrickBlocks();
        CheckEndAndNetherBaseBlocks();
        CheckEndStoneBrickBlocks();
        CheckQuartzBlocks();
        CheckPurpurBlocks();
        CheckPrismarineBlocks();
        CheckNetherBrickBlocks();
        CheckRedNetherBrickBlock();
        CheckDripstoneAndObsidianBlocks();
        CheckBrickAndSmoothStoneBlocks();
        CheckMossBlock();
        CheckAmethystBlock();
        CheckDriedKelpBlock();
        CheckHayBlock();
        CheckBookshelf();
        CheckPackedMud();
        CheckBlueIce();
        CheckGlowstone();
        CheckShroomlight();
        CheckSeaLantern();
        CheckChiseledResinBricks();
        CheckSandstoneVariants();
        CheckDeepslateVariants();
        CheckFaceSupportSemantics();
        CheckCollisionShapeMetadata();
        CheckComparableEnumProperties();
        CheckStateCacheReinitialization();
        CheckDefaultFluidStateBeforeCacheInitialization();
        CheckStateConstructorEvaluationOrder();
    }


    private static void CheckDefaultFluidStateBeforeCacheInitialization()
    {
        var block = new InitialFluidStateBlock();

        Require(
            ReferenceEquals(block.DefaultState.GetFluidState(), BuiltInFluids.EMPTY.DefaultFluidState),
            "A newly constructed BlockState must expose the empty fluid state before initCache replaces it with the owning block's fluid state.");
    }

    private sealed class InitialFluidStateBlock : Block
    {
        public InitialFluidStateBlock()
            : base(
                BlockProperties.Of().LightLevel(static state =>
                {
                    if (!ReferenceEquals(state.GetFluidState(), BuiltInFluids.EMPTY.DefaultFluidState))
                    {
                        throw new InvalidOperationException(
                            "BlockState must expose BuiltInFluids.EMPTY while the state constructor evaluates its light-emission property.");
                    }

                    return 0;
                }),
                createIntrusiveRegistryHolder: false)
        {
            InitializeStateCaches();
        }
    }


    private static void CheckStateConstructorEvaluationOrder()
    {
        var events = new List<string>();
        var properties = BlockProperties.Of()
            .Air()
            .LightLevel(state =>
            {
                Require(!state.IsAir && state.DestroySpeed == 0.0f,
                    "Minecraft evaluates light emission before assigning the remaining BlockStateBase property snapshots.");
                events.Add("light");
                return 0;
            })
            .MapColor(state =>
            {
                Require(state.IsAir && state.DestroySpeed == 0.0f,
                    "Minecraft assigns isAir before evaluating map color, but assigns destroySpeed afterward.");
                events.Add("map-color");
                return MapColor.NONE;
            });

        _constructorOrderEvents = events;
        try
        {
            _ = new ConstructorOrderBlock(properties);
        }
        finally
        {
            _constructorOrderEvents = null;
        }

        Require(events.SequenceEqual(new[] { "light", "shape", "map-color" }),
            "BlockStateBase constructor callbacks must execute in Minecraft 26.3 order.");
    }

    private sealed class ConstructorOrderBlock : Block
    {
        public ConstructorOrderBlock(BlockProperties properties)
            : base(properties, createIntrusiveRegistryHolder: false)
        {
            InitializeStateCaches();
        }

        public override bool UseShapeForLightOcclusion(BlockState state)
        {
            _constructorOrderEvents?.Add("shape");
            return false;
        }
    }

    private static void CheckPathComputationTypes()
    {
        PathComputationType[] values = Enum.GetValues<PathComputationType>();
        Require(
            values.Length == 3 &&
            values[0] == PathComputationType.LAND &&
            values[1] == PathComputationType.WATER &&
            values[2] == PathComputationType.AIR,
            "PathComputationType must preserve the Minecraft 26.3 LAND/WATER/AIR enum and ordinal order.");
    }

    private static void CheckDefaultPathfindability()
    {
        BlockState air = Blocks.AIR.DefaultState;
        BlockState stone = Blocks.STONE.DefaultState;

        Require(
            air.IsPathfindable(PathComputationType.LAND) &&
            air.IsPathfindable(PathComputationType.AIR),
            "The default pathfindability rules must allow LAND and AIR through a non-full collision shape.");

        Require(
            !stone.IsPathfindable(PathComputationType.LAND) &&
            !stone.IsPathfindable(PathComputationType.AIR),
            "The default pathfindability rules must reject LAND and AIR through a full collision shape.");

        Require(
            !air.IsPathfindable(PathComputationType.WATER) &&
            !stone.IsPathfindable(PathComputationType.WATER),
            "The WATER pathfindability rule must depend on the fluid state's water-tag membership, not block replaceability.");

        Require(
            !air.IsPathfindable((PathComputationType)int.MaxValue),
            "Unknown path computation values must use the default false branch.");
    }

    private static void CheckPathfindabilityOverride()
    {
        var block = new OverrideBlock();
        BlockState state = block.DefaultState;

        Require(
            !state.IsPathfindable(PathComputationType.LAND) &&
            state.IsPathfindable(PathComputationType.WATER) &&
            !state.IsPathfindable(PathComputationType.AIR),
            "BlockState.IsPathfindable must delegate to the owning block override.");
    }

    private static void CheckSkipRendering()
    {
        BlockState stone = Blocks.STONE.DefaultState;
        Require(
            !stone.SkipRendering(stone, Direction.UP) &&
            !stone.SkipRendering(stone, Direction.DOWN),
            "The default Block.skipRendering implementation must return false.");

        var block = new OverrideBlock();
        BlockState state = block.DefaultState;

        Require(
            state.SkipRendering(state, Direction.UP),
            "BlockState.SkipRendering must delegate the state and direction to its owning block.");
        Require(
            !state.SkipRendering(Blocks.STONE.DefaultState, Direction.UP) &&
            !state.SkipRendering(state, Direction.DOWN),
            "Skip-rendering overrides must receive the neighbor state and exact face direction.");
    }

    private static void CheckFluidReplacement()
    {
        BlockState air = Blocks.AIR.DefaultState;
        BlockState stone = Blocks.STONE.DefaultState;
        var noCollisionBlock = new CollisionTestBlock();
        BlockState nonSolid = noCollisionBlock.DefaultState;

        Require(
            air.CanBeReplaced(BuiltInFluids.EMPTY),
            "A block with the replaceable property must remain fluid-replaceable.");
        Require(
            !stone.CanBeReplaced(BuiltInFluids.EMPTY),
            "A solid, non-replaceable block must reject fluid replacement.");
        Require(
            !nonSolid.IsReplaceable && !nonSolid.IsSolid &&
            nonSolid.CanBeReplaced(BuiltInFluids.EMPTY),
            "Fluid replacement must allow a non-solid state even when its replaceable property is false.");
    }


    private static readonly EnumProperty<Direction> FACING =
        EnumProperty<Direction>.Create(
            "facing",
            Direction.GetValues(),
            static direction => direction.GetSerializedName());

    private static readonly EnumProperty<Direction.Axis> AXIS =
        EnumProperty<Direction.Axis>.Create(
            "axis",
            Direction.Axis.GetValues(),
            static axis => axis.GetSerializedName());

    private static void CheckComparableEnumProperties()
    {
        var block = new DirectionPropertyBlock();
        BlockState state = block.DefaultState
            .SetValue(FACING, Direction.EAST)
            .SetValue(AXIS, Direction.Axis.Z);

        Require(ReferenceEquals(state.GetValue(FACING), Direction.EAST),
            "EnumProperty must support Minecraft's comparable Direction values.");
        Require(ReferenceEquals(state.GetValue(AXIS), Direction.Axis.Z),
            "EnumProperty must support comparable Direction.Axis values.");
        Require(FACING.TryParse("north", out Direction parsedDirection) &&
                ReferenceEquals(parsedDirection, Direction.NORTH),
            "Explicit enum-property value lists must retain their serialized names.");
        Require(!FACING.TryParse("upside_down", out _),
            "EnumProperty must reject serialized values outside its explicit value list.");
        Require(Direction.DOWN.CompareTo(Direction.UP) < 0 &&
                Direction.WEST.CompareTo(Direction.EAST) < 0,
            "Direction comparison must preserve the 26.3 declaration/data-value order.");
        Require(Direction.Axis.X.CompareTo(Direction.Axis.Y) < 0 &&
                Direction.Axis.Y.CompareTo(Direction.Axis.Z) < 0,
            "Direction.Axis comparison must preserve the 26.3 X/Y/Z order.");
    }

    private sealed class DirectionPropertyBlock : Block
    {
        public DirectionPropertyBlock()
            : base(
                BlockProperties.Of(),
                createIntrusiveRegistryHolder: false,
                configureState: builder => builder.Add(FACING).Add(AXIS))
        {
            InitializeStateCaches();
        }
    }

    private static void CheckCollisionShapeMetadata()
    {
        Require(!Blocks.STONE.DefaultState.HasLargeCollisionShape,
            "A cached full-cube collision shape must not be classified as extending outside its block cell.");
        Require(!Blocks.AIR.DefaultState.HasLargeCollisionShape,
            "A cached empty collision shape must not be classified as large.");

        BlockState large = new LargeCollisionBlock().DefaultState;
        Require(large.HasLargeCollisionShape,
            "A cached collision shape extending beyond any block-cell boundary must be classified as large.");

        BlockState dynamic = new DynamicSupportBlock().DefaultState;
        Require(dynamic.HasLargeCollisionShape,
            "A state without a static collision cache must conservatively report a large collision shape.");

        BlockState offset = new OffsetMetadataBlock().DefaultState;
        Require(offset.HasOffsetFunction,
            "A state configured with a non-NONE offset type must expose its offset function.");

        Require(!Blocks.STONE.DefaultState.IsLightPermeable,
            "A solid-rendering block with non-zero light dampening must not be light permeable.");
        Require(Blocks.AIR.DefaultState.IsLightPermeable,
            "A non-solid-rendering block must be light permeable.");
    }

    private sealed class LargeCollisionBlock : Block
    {
        public LargeCollisionBlock()
            : base(BlockProperties.Of(), createIntrusiveRegistryHolder: false)
        {
            InitializeStateCaches();
        }

        public override VoxelShape GetShape(BlockState state, BlockGetter level, BlockPos position) =>
            Shapes.Box(-0.1, 0.0, 0.0, 1.1, 1.0, 1.0);
    }

    private sealed class OffsetMetadataBlock : Block
    {
        public OffsetMetadataBlock()
            : base(
                BlockProperties.Of().NoCollision().OffsetType(OffsetType.XZ),
                createIntrusiveRegistryHolder: false)
        {
            InitializeStateCaches();
        }
    }

    private static void CheckStateCacheReinitialization()
    {
        var block = new ReinitializableShapeBlock();
        BlockState state = block.DefaultState;

        Require(
            state.IsCollisionShapeFullBlock(EmptyBlockGetter.Instance, BlockPos.Zero) &&
            state.IsSolidRender &&
            state.IsSolid &&
            state.IsFaceSturdy(EmptyBlockGetter.Instance, BlockPos.Zero, Direction.UP),
            "The initial static block shape must populate all derived collision, solid-render and face-support caches.");

        block.Shape = Shapes.Empty();
        block.ReinitializeStateCaches();

        Require(
            state.GetCollisionShape(EmptyBlockGetter.Instance, BlockPos.Zero).IsEmpty() &&
            !state.IsCollisionShapeFullBlock(EmptyBlockGetter.Instance, BlockPos.Zero) &&
            !state.IsSolidRender &&
            !state.IsSolid &&
            !state.IsFaceSturdy(EmptyBlockGetter.Instance, BlockPos.Zero, Direction.UP) &&
            state.OcclusionShape.IsEmpty() &&
            state.PropagatesSkylightDown,
            "BlockState.initCache must recompute its cached geometry and derived flags when initialized again.");
    }

    private sealed class ReinitializableShapeBlock : Block
    {
        public VoxelShape Shape { get; set; } = Shapes.Block();

        public ReinitializableShapeBlock()
            : base(BlockProperties.Of(), createIntrusiveRegistryHolder: false)
        {
            InitializeStateCaches();
        }

        public override VoxelShape GetShape(BlockState state, BlockGetter level, BlockPos position) =>
            Shape;

        public void ReinitializeStateCaches() =>
            InitializeStateCaches();
    }

    private static void CheckFaceSupportSemantics()
    {
        SupportType[] supportTypes = Enum.GetValues<SupportType>();
        Require(
            supportTypes.Length == 3 &&
            supportTypes[0] == SupportType.Full &&
            supportTypes[1] == SupportType.Center &&
            supportTypes[2] == SupportType.Rigid,
            "SupportType must preserve the Minecraft FULL/CENTER/RIGID enum order.");

        BlockState air = Blocks.AIR.DefaultState;
        BlockState stone = Blocks.STONE.DefaultState;
        BlockState dynamic = new DynamicSupportBlock().DefaultState;

        foreach (Direction direction in Direction.GetValues())
        {
            foreach (SupportType supportType in supportTypes)
            {
                Require(
                    stone.IsFaceSturdy(EmptyBlockGetter.Instance, BlockPos.Zero, direction, supportType),
                    $"A full cube must support every face for {supportType}.");
                Require(
                    !air.IsFaceSturdy(EmptyBlockGetter.Instance, BlockPos.Zero, direction, supportType),
                    $"An empty shape must not support any face for {supportType}.");
                Require(
                    dynamic.IsFaceSturdy(EmptyBlockGetter.Instance, BlockPos.Zero, direction, supportType),
                    $"Dynamic-shape blocks must evaluate face support without the static cache for {supportType}.");
            }
        }
    }

    private sealed class DynamicSupportBlock : Block
    {
        public DynamicSupportBlock()
            : base(BlockProperties.Of().DynamicShape(), createIntrusiveRegistryHolder: false)
        {
            InitializeStateCaches();
        }
    }

    private static void CheckRedstoneConductorPredicate()
    {
        BlockState air = Blocks.AIR.DefaultState;
        BlockState stone = Blocks.STONE.DefaultState;

        Require(
            !air.IsRedstoneConductor(EmptyBlockGetter.Instance, BlockPos.Zero),
            "The default redstone-conductor predicate must reject a non-full collision shape.");
        Require(
            stone.IsRedstoneConductor(EmptyBlockGetter.Instance, BlockPos.Zero),
            "The default redstone-conductor predicate must use the state's full collision shape.");

        var targetPosition = new BlockPos(4, 5, 6);
        var block = new RedstoneConductorPredicateBlock(
            BlockProperties.Of().IsRedstoneConductor(
                (_, _, position) => position.Equals(targetPosition)));
        Require(
            block.DefaultState.IsRedstoneConductor(EmptyBlockGetter.Instance, targetPosition) &&
            !block.DefaultState.IsRedstoneConductor(EmptyBlockGetter.Instance, BlockPos.Zero),
            "A configured redstone-conductor predicate must receive the queried position and determine the result.");
    }

    private sealed class RedstoneConductorPredicateBlock : Block
    {
        public RedstoneConductorPredicateBlock(BlockProperties properties)
            : base(properties, createIntrusiveRegistryHolder: false)
        {
            InitializeStateCaches();
        }
    }

    private static void CheckSelectedBaseTerrainBlocks()
    {
        BlockState clay = Blocks.CLAY.DefaultState;
        BlockState soulSand = Blocks.SOUL_SAND.DefaultState;
        BlockState soulSoil = Blocks.SOUL_SOIL.DefaultState;

        Require(
            ReferenceEquals(Blocks.CLAY.GetDefaultMapColor(), MapColor.CLAY) &&
            clay.DestroySpeed == 0.6f &&
            Blocks.CLAY.ExplosionResistance == 0.6f,
            "Clay must retain its 26.3 clay map color and 0.6 hardness/resistance.");

        Require(
            ReferenceEquals(Blocks.SOUL_SAND.GetDefaultMapColor(), MapColor.COLOR_BROWN) &&
            soulSand.DestroySpeed == 0.5f &&
            Blocks.SOUL_SAND.ExplosionResistance == 0.5f &&
            Blocks.SOUL_SAND.SpeedFactor == 0.4f,
            "Soul sand must retain its brown map color, 0.5 hardness/resistance and 0.4 movement speed factor.");

        Require(
            Shapes.Equal(Shapes.Block(), soulSand.GetShape(EmptyBlockGetter.Instance, BlockPos.Zero)) &&
            Shapes.Equal(
                Shapes.Box(0.0, 0.0, 0.0, 1.0, 0.875, 1.0),
                soulSand.GetCollisionShape(EmptyBlockGetter.Instance, BlockPos.Zero)) &&
            Shapes.Equal(
                Shapes.Block(),
                soulSand.GetBlockSupportShape(EmptyBlockGetter.Instance, BlockPos.Zero)),
            "Soul sand must use a full normal/support shape and a seven-eighths collision shape.");

        Require(
            ReferenceEquals(Blocks.SOUL_SOIL.GetDefaultMapColor(), MapColor.COLOR_BROWN) &&
            soulSoil.DestroySpeed == 0.5f &&
            Blocks.SOUL_SOIL.ExplosionResistance == 0.5f,
            "Soul soil must retain its brown map color and 0.5 hardness/resistance.");
    }

    private static void CheckMetalStorageBlocks()
    {
        (Block Block, MapColor Color, float Hardness, float Resistance, string Name)[] blocks =
        [
            (Blocks.COPPER_BLOCK, MapColor.COLOR_ORANGE, 3.0f, 6.0f, "copper block"),
            (Blocks.CUT_COPPER, MapColor.COLOR_ORANGE, 3.0f, 6.0f, "cut copper"),
            (Blocks.WAXED_CUT_COPPER, MapColor.COLOR_ORANGE, 3.0f, 6.0f, "waxed cut copper"),
            (Blocks.EXPOSED_CUT_COPPER, MapColor.TERRACOTTA_LIGHT_GRAY, 3.0f, 6.0f, "exposed cut copper"),
            (Blocks.WAXED_EXPOSED_CUT_COPPER, MapColor.TERRACOTTA_LIGHT_GRAY, 3.0f, 6.0f, "waxed exposed cut copper"),
            (Blocks.WEATHERED_CUT_COPPER, MapColor.WARPED_STEM, 3.0f, 6.0f, "weathered cut copper"),
            (Blocks.WAXED_WEATHERED_CUT_COPPER, MapColor.WARPED_STEM, 3.0f, 6.0f, "waxed weathered cut copper"),
            (Blocks.OXIDIZED_CUT_COPPER, MapColor.WARPED_NYLIUM, 3.0f, 6.0f, "oxidized cut copper"),
            (Blocks.WAXED_OXIDIZED_CUT_COPPER, MapColor.WARPED_NYLIUM, 3.0f, 6.0f, "waxed oxidized cut copper"),
            (Blocks.IRON_BLOCK, MapColor.METAL, 5.0f, 6.0f, "iron block"),
            (Blocks.GOLD_BLOCK, MapColor.GOLD, 3.0f, 6.0f, "gold block"),
            (Blocks.EMERALD_BLOCK, MapColor.EMERALD, 5.0f, 6.0f, "emerald block"),
            (Blocks.RAW_GOLD_BLOCK, MapColor.GOLD, 5.0f, 6.0f, "raw gold block"),
            (Blocks.COAL_BLOCK, MapColor.COLOR_BLACK, 5.0f, 6.0f, "coal block")
        ];

        foreach ((Block block, MapColor color, float hardness, float resistance, string name) in blocks)
        {
            BlockState state = block.DefaultState;
            Require(
                ReferenceEquals(block.GetDefaultMapColor(), color) &&
                state.DestroySpeed == hardness &&
                state.RequiresCorrectToolForDrops &&
                block.ExplosionResistance == resistance,
                $"{name} must retain its map color, {hardness} hardness, {resistance} blast resistance and correct-tool drop requirement.");
        }
    }

    private static void CheckIgneousRockBlocks()
    {
        (Block Block, MapColor Color, string Name)[] rocks =
        [
            (Blocks.ANDESITE, MapColor.STONE, "andesite"),
            (Blocks.DIORITE, MapColor.QUARTZ, "diorite"),
            (Blocks.POLISHED_ANDESITE, MapColor.STONE, "polished andesite"),
            (Blocks.POLISHED_DIORITE, MapColor.QUARTZ, "polished diorite")
        ];

        foreach ((Block block, MapColor color, string name) in rocks)
        {
            BlockState state = block.DefaultState;
            Require(
                ReferenceEquals(block.GetDefaultMapColor(), color) &&
                state.DestroySpeed == 1.5f &&
                state.RequiresCorrectToolForDrops &&
                state.Block.ExplosionResistance == 6.0f,
                $"{name} must retain its 26.3 map color, 1.5 hardness, 6.0 blast resistance and pickaxe drop requirement.");
        }
    }

    private static void CheckBuiltInStairs()
    {
        (Block Block, Block BaseBlock, MapColor MapColor, float Hardness, float Resistance, bool RequiresCorrectToolForDrops, bool IgnitedByLava, string Name)[] stairsBlocks =
        [
            (Blocks.STONE_STAIRS, Blocks.STONE, MapColor.STONE, 1.5f, 6.0f, true, false, "Stone"),
            (Blocks.BRICK_STAIRS, Blocks.BRICKS, MapColor.COLOR_RED, 2.0f, 6.0f, true, false, "Brick"),
            (Blocks.BLACKSTONE_STAIRS, Blocks.BLACKSTONE, MapColor.COLOR_BLACK, 1.5f, 6.0f, true, false, "Blackstone"),
            (Blocks.ANDESITE_STAIRS, Blocks.ANDESITE, MapColor.STONE, 1.5f, 6.0f, true, false, "Andesite"),
            (Blocks.DIORITE_STAIRS, Blocks.DIORITE, MapColor.QUARTZ, 1.5f, 6.0f, true, false, "Diorite"),
            (Blocks.POLISHED_DIORITE_STAIRS, Blocks.POLISHED_DIORITE, MapColor.QUARTZ, 1.5f, 6.0f, true, false, "Polished diorite"),
            (Blocks.GRANITE_STAIRS, Blocks.GRANITE, MapColor.DIRT, 1.5f, 6.0f, true, false, "Granite"),
            (Blocks.POLISHED_GRANITE_STAIRS, Blocks.POLISHED_GRANITE, MapColor.DIRT, 1.5f, 6.0f, true, false, "Polished granite"),
            (Blocks.POLISHED_ANDESITE_STAIRS, Blocks.POLISHED_ANDESITE, MapColor.STONE, 1.5f, 6.0f, true, false, "Polished andesite"),
            (Blocks.POLISHED_BLACKSTONE_STAIRS, Blocks.POLISHED_BLACKSTONE, MapColor.COLOR_BLACK, 2.0f, 6.0f, true, false, "Polished blackstone"),
            (Blocks.POLISHED_BLACKSTONE_BRICK_STAIRS, Blocks.POLISHED_BLACKSTONE_BRICKS, MapColor.COLOR_BLACK, 1.5f, 6.0f, true, false, "Polished blackstone brick"),
            (Blocks.DEEPSLATE_BRICK_STAIRS, Blocks.DEEPSLATE_BRICKS, MapColor.DEEPSLATE, 3.5f, 6.0f, true, false, "Deepslate brick"),
            (Blocks.DEEPSLATE_TILE_STAIRS, Blocks.DEEPSLATE_TILES, MapColor.DEEPSLATE, 3.5f, 6.0f, true, false, "Deepslate tile"),
            (Blocks.COBBLED_DEEPSLATE_STAIRS, Blocks.COBBLED_DEEPSLATE, MapColor.DEEPSLATE, 3.5f, 6.0f, true, false, "Cobbled deepslate"),
            (Blocks.POLISHED_DEEPSLATE_STAIRS, Blocks.POLISHED_DEEPSLATE, MapColor.DEEPSLATE, 3.5f, 6.0f, true, false, "Polished deepslate"),
            (Blocks.CUT_COPPER_STAIRS, Blocks.CUT_COPPER, MapColor.COLOR_ORANGE, 3.0f, 6.0f, true, false, "Cut copper"),
            (Blocks.WAXED_CUT_COPPER_STAIRS, Blocks.WAXED_CUT_COPPER, MapColor.COLOR_ORANGE, 3.0f, 6.0f, true, false, "Waxed cut copper"),
            (Blocks.EXPOSED_CUT_COPPER_STAIRS, Blocks.EXPOSED_CUT_COPPER, MapColor.TERRACOTTA_LIGHT_GRAY, 3.0f, 6.0f, true, false, "Exposed cut copper"),
            (Blocks.WAXED_EXPOSED_CUT_COPPER_STAIRS, Blocks.WAXED_EXPOSED_CUT_COPPER, MapColor.TERRACOTTA_LIGHT_GRAY, 3.0f, 6.0f, true, false, "Waxed exposed cut copper"),
            (Blocks.WEATHERED_CUT_COPPER_STAIRS, Blocks.WEATHERED_CUT_COPPER, MapColor.WARPED_STEM, 3.0f, 6.0f, true, false, "Weathered cut copper"),
            (Blocks.WAXED_WEATHERED_CUT_COPPER_STAIRS, Blocks.WAXED_WEATHERED_CUT_COPPER, MapColor.WARPED_STEM, 3.0f, 6.0f, true, false, "Waxed weathered cut copper"),
            (Blocks.OXIDIZED_CUT_COPPER_STAIRS, Blocks.OXIDIZED_CUT_COPPER, MapColor.WARPED_NYLIUM, 3.0f, 6.0f, true, false, "Oxidized cut copper"),
            (Blocks.WAXED_OXIDIZED_CUT_COPPER_STAIRS, Blocks.WAXED_OXIDIZED_CUT_COPPER, MapColor.WARPED_NYLIUM, 3.0f, 6.0f, true, false, "Waxed oxidized cut copper"),
            (Blocks.END_STONE_BRICK_STAIRS, Blocks.END_STONE_BRICKS, MapColor.SAND, 3.0f, 9.0f, true, false, "End stone brick"),
            (Blocks.DARK_PRISMARINE_STAIRS, Blocks.DARK_PRISMARINE, MapColor.DIAMOND, 1.5f, 6.0f, true, false, "Dark prismarine"),
            (Blocks.PRISMARINE_BRICK_STAIRS, Blocks.PRISMARINE_BRICKS, MapColor.DIAMOND, 1.5f, 6.0f, true, false, "Prismarine brick"),
            (Blocks.PRISMARINE_STAIRS, Blocks.PRISMARINE, MapColor.COLOR_CYAN, 1.5f, 6.0f, true, false, "Prismarine"),
            (Blocks.PURPUR_STAIRS, Blocks.PURPUR_BLOCK, MapColor.COLOR_MAGENTA, 1.5f, 6.0f, true, false, "Purpur"),
            (Blocks.QUARTZ_STAIRS, Blocks.QUARTZ_BLOCK, MapColor.QUARTZ, 0.8f, 0.8f, true, false, "Quartz"),
            (Blocks.SMOOTH_QUARTZ_STAIRS, Blocks.SMOOTH_QUARTZ, MapColor.QUARTZ, 2.0f, 6.0f, true, false, "Smooth quartz"),
            (Blocks.SANDSTONE_STAIRS, Blocks.SANDSTONE, MapColor.SAND, 0.8f, 0.8f, true, false, "Sandstone"),
            (Blocks.SMOOTH_SANDSTONE_STAIRS, Blocks.SMOOTH_SANDSTONE, MapColor.SAND, 2.0f, 6.0f, true, false, "Smooth sandstone"),
            (Blocks.NETHER_BRICK_STAIRS, Blocks.NETHER_BRICKS, MapColor.NETHER, 2.0f, 6.0f, true, false, "Nether brick"),
            (Blocks.RED_NETHER_BRICK_STAIRS, Blocks.RED_NETHER_BRICKS, MapColor.NETHER, 2.0f, 6.0f, true, false, "Red nether brick"),
            (Blocks.TUFF_STAIRS, Blocks.TUFF, MapColor.TERRACOTTA_GRAY, 1.5f, 6.0f, true, false, "Tuff"),
            (Blocks.POLISHED_TUFF_STAIRS, Blocks.POLISHED_TUFF, MapColor.TERRACOTTA_GRAY, 1.5f, 6.0f, true, false, "Polished tuff"),
            (Blocks.TUFF_BRICK_STAIRS, Blocks.TUFF_BRICKS, MapColor.TERRACOTTA_GRAY, 1.5f, 6.0f, true, false, "Tuff brick"),
            (Blocks.CINNABAR_STAIRS, Blocks.CINNABAR, MapColor.COLOR_RED, 1.5f, 6.0f, true, false, "Cinnabar"),
            (Blocks.POLISHED_CINNABAR_STAIRS, Blocks.POLISHED_CINNABAR, MapColor.COLOR_RED, 1.5f, 6.0f, true, false, "Polished cinnabar"),
            (Blocks.CINNABAR_BRICK_STAIRS, Blocks.CINNABAR_BRICKS, MapColor.COLOR_RED, 1.5f, 6.0f, true, false, "Cinnabar brick"),
            (Blocks.MUD_BRICK_STAIRS, Blocks.MUD_BRICKS, MapColor.TERRACOTTA_LIGHT_GRAY, 1.5f, 3.0f, true, false, "Mud brick"),
            (Blocks.POLISHED_SULFUR_STAIRS, Blocks.POLISHED_SULFUR, MapColor.COLOR_YELLOW, 1.5f, 6.0f, true, false, "Polished sulfur"),
            (Blocks.SULFUR_STAIRS, Blocks.SULFUR, MapColor.COLOR_YELLOW, 1.5f, 6.0f, true, false, "Sulfur"),
            (Blocks.SULFUR_BRICK_STAIRS, Blocks.SULFUR_BRICKS, MapColor.COLOR_YELLOW, 1.5f, 6.0f, true, false, "Sulfur brick"),
            (Blocks.RESIN_BRICK_STAIRS, Blocks.RESIN_BRICKS, MapColor.TERRACOTTA_ORANGE, 1.5f, 6.0f, true, false, "Resin brick"),
            (Blocks.OAK_STAIRS, Blocks.OAK_PLANKS, MapColor.WOOD, 2.0f, 3.0f, false, true, "Oak"),
            (Blocks.ACACIA_STAIRS, Blocks.ACACIA_PLANKS, MapColor.COLOR_ORANGE, 2.0f, 3.0f, false, true, "Acacia"),
            (Blocks.BIRCH_STAIRS, Blocks.BIRCH_PLANKS, MapColor.SAND, 2.0f, 3.0f, false, true, "Birch"),
            (Blocks.CHERRY_STAIRS, Blocks.CHERRY_PLANKS, MapColor.TERRACOTTA_WHITE, 2.0f, 3.0f, false, true, "Cherry"),
            (Blocks.DARK_OAK_STAIRS, Blocks.DARK_OAK_PLANKS, MapColor.COLOR_BROWN, 2.0f, 3.0f, false, true, "Dark oak"),
            (Blocks.JUNGLE_STAIRS, Blocks.JUNGLE_PLANKS, MapColor.DIRT, 2.0f, 3.0f, false, true, "Jungle"),
            (Blocks.SPRUCE_STAIRS, Blocks.SPRUCE_PLANKS, MapColor.PODZOL, 2.0f, 3.0f, false, true, "Spruce"),
            (Blocks.MANGROVE_STAIRS, Blocks.MANGROVE_PLANKS, MapColor.COLOR_RED, 2.0f, 3.0f, false, true, "Mangrove"),
            (Blocks.BAMBOO_STAIRS, Blocks.BAMBOO_PLANKS, MapColor.COLOR_YELLOW, 2.0f, 3.0f, false, true, "Bamboo"),
            (Blocks.BAMBOO_MOSAIC_STAIRS, Blocks.BAMBOO_MOSAIC, MapColor.COLOR_YELLOW, 2.0f, 3.0f, true, true, "Bamboo mosaic"),
            (Blocks.PALE_OAK_STAIRS, Blocks.PALE_OAK_PLANKS, MapColor.QUARTZ, 2.0f, 3.0f, false, true, "Pale oak"),
            (Blocks.POPLAR_STAIRS, Blocks.POPLAR_PLANKS, MapColor.COLOR_LIGHT_GRAY, 2.0f, 3.0f, false, true, "Poplar"),
            (Blocks.CRIMSON_STAIRS, Blocks.CRIMSON_PLANKS, MapColor.CRIMSON_STEM, 2.0f, 3.0f, false, false, "Crimson"),
            (Blocks.WARPED_STAIRS, Blocks.WARPED_PLANKS, MapColor.WARPED_STEM, 2.0f, 3.0f, false, false, "Warped")
        ];

        foreach ((Block block, Block baseBlock, MapColor mapColor, float hardness, float resistance, bool requiresCorrectToolForDrops, bool ignitedByLava, string name) in stairsBlocks)
        {
            StairBlock stairs = block as StairBlock
                ?? throw new InvalidOperationException($"{name} stairs must use StairBlock.");

            BlockState state = stairs.DefaultState;
            Require(
                ReferenceEquals(stairs.BaseState, baseBlock.DefaultState) &&
                ReferenceEquals(block.GetDefaultMapColor(), mapColor) &&
                state.DestroySpeed == hardness &&
                state.RequiresCorrectToolForDrops == requiresCorrectToolForDrops &&
                block.ExplosionResistance == resistance &&
                block.Properties.IgnitedByLavaValue == ignitedByLava,
                $"{name} stairs must preserve their base block, map color, hardness, blast resistance, tool-drop requirement and lava ignition.");

            Require(
                stairs.StateDefinition.PossibleStates.Count == 80 &&
                state.GetValue(StairBlock.FACING) == Direction.NORTH &&
                state.GetValue(StairBlock.HALF) == StairHalf.BOTTOM &&
                state.GetValue(StairBlock.SHAPE) == StairsShape.STRAIGHT &&
                !state.GetValue(StairBlock.WATERLOGGED),
                $"{name} stairs must expose the 80 vanilla states and the north-facing, bottom, straight, dry default.");
        }
    }

    private static void CheckPolishedGranite()
    {
        BlockState state = Blocks.POLISHED_GRANITE.DefaultState;
        Require(
            ReferenceEquals(Blocks.POLISHED_GRANITE.GetDefaultMapColor(), MapColor.DIRT) &&
            state.DestroySpeed == 1.5f &&
            state.RequiresCorrectToolForDrops &&
            Blocks.POLISHED_GRANITE.ExplosionResistance == 6.0f,
            "Polished granite must retain its dirt map color, 1.5 hardness, 6.0 blast resistance and pickaxe drop requirement.");
    }

    private static void CheckBasaltBlocks()
    {
        Block[] basaltBlocks =
        [
            Blocks.BASALT,
            Blocks.POLISHED_BASALT,
            Blocks.SMOOTH_BASALT
        ];

        foreach (Block block in basaltBlocks)
        {
            BlockState state = block.DefaultState;
            Require(
                ReferenceEquals(block.GetDefaultMapColor(), MapColor.COLOR_BLACK) &&
                state.DestroySpeed == 1.25f &&
                state.RequiresCorrectToolForDrops &&
                block.ExplosionResistance == 4.2f,
                "Basalt variants must retain their 26.3 black map color, 1.25 hardness, 4.2 blast resistance and pickaxe drop requirement.");
        }
    }

    private static void CheckBlackstoneBlocks()
    {
        (Block Block, float Hardness, string Name)[] blocks =
        [
            (Blocks.BLACKSTONE, 1.5f, "blackstone"),
            (Blocks.GILDED_BLACKSTONE, 1.5f, "gilded blackstone"),
            (Blocks.POLISHED_BLACKSTONE, 2.0f, "polished blackstone")
        ];

        foreach ((Block block, float hardness, string name) in blocks)
        {
            BlockState state = block.DefaultState;
            Require(
                ReferenceEquals(block.GetDefaultMapColor(), MapColor.COLOR_BLACK) &&
                state.DestroySpeed == hardness &&
                state.RequiresCorrectToolForDrops &&
                block.ExplosionResistance == 6.0f,
                $"{name} must retain its 26.3 black map color, {hardness} hardness, 6.0 blast resistance and pickaxe drop requirement.");
        }
    }

    private static void CheckPolishedBlackstoneBrickBlocks()
    {
        Block[] blocks =
        [
            Blocks.CHISELED_POLISHED_BLACKSTONE,
            Blocks.POLISHED_BLACKSTONE_BRICKS,
            Blocks.CRACKED_POLISHED_BLACKSTONE_BRICKS
        ];

        foreach (Block block in blocks)
        {
            BlockState state = block.DefaultState;
            Require(
                ReferenceEquals(block.GetDefaultMapColor(), MapColor.COLOR_BLACK) &&
                state.DestroySpeed == 1.5f &&
                state.RequiresCorrectToolForDrops &&
                block.ExplosionResistance == 6.0f,
                "Polished blackstone brick variants must retain their black map color, 1.5 hardness, 6.0 blast resistance and pickaxe drop requirement.");
        }
    }

    private static void CheckCobblestoneBlocks()
    {
        Block[] blocks = [Blocks.COBBLESTONE, Blocks.MOSSY_COBBLESTONE];
        foreach (Block block in blocks)
        {
            BlockState state = block.DefaultState;
            Require(
                ReferenceEquals(block.GetDefaultMapColor(), MapColor.STONE) &&
                state.DestroySpeed == 2.0f &&
                state.RequiresCorrectToolForDrops &&
                block.ExplosionResistance == 6.0f,
                "Cobblestone variants must retain their stone map color, 2.0 hardness, 6.0 blast resistance and pickaxe drop requirement.");
        }
    }

    private static void CheckStoneBrickBlocks()
    {
        Block[] blocks =
        [
            Blocks.STONE_BRICKS,
            Blocks.CRACKED_STONE_BRICKS,
            Blocks.CHISELED_STONE_BRICKS,
            Blocks.MOSSY_STONE_BRICKS
        ];

        foreach (Block block in blocks)
        {
            BlockState state = block.DefaultState;
            Require(
                ReferenceEquals(block.GetDefaultMapColor(), MapColor.STONE) &&
                state.DestroySpeed == 1.5f &&
                state.RequiresCorrectToolForDrops &&
                block.ExplosionResistance == 6.0f,
                "Stone-brick variants must retain their stone map color, 1.5 hardness, 6.0 blast resistance and pickaxe drop requirement.");
        }
    }

    private static void CheckEndAndNetherBaseBlocks()
    {
        BlockState endStone = Blocks.END_STONE.DefaultState;
        BlockState netherrack = Blocks.NETHERRACK.DefaultState;

        Require(
            ReferenceEquals(Blocks.END_STONE.GetDefaultMapColor(), MapColor.SAND) &&
            endStone.DestroySpeed == 3.0f &&
            endStone.RequiresCorrectToolForDrops &&
            Blocks.END_STONE.ExplosionResistance == 9.0f,
            "End stone must retain its sand map color, 3.0 hardness, 9.0 blast resistance and pickaxe drop requirement.");

        Require(
            ReferenceEquals(Blocks.NETHERRACK.GetDefaultMapColor(), MapColor.NETHER) &&
            netherrack.DestroySpeed == 0.4f &&
            netherrack.RequiresCorrectToolForDrops &&
            Blocks.NETHERRACK.ExplosionResistance == 0.4f,
            "Netherrack must retain its Nether map color, 0.4 hardness/resistance and pickaxe drop requirement.");
    }

    private static void CheckEndStoneBrickBlocks()
    {
        BlockState state = Blocks.END_STONE_BRICKS.DefaultState;
        Require(
            ReferenceEquals(Blocks.END_STONE_BRICKS.GetDefaultMapColor(), MapColor.SAND) &&
            state.DestroySpeed == 3.0f &&
            state.RequiresCorrectToolForDrops &&
            Blocks.END_STONE_BRICKS.ExplosionResistance == 9.0f,
            "End stone bricks must retain their sand map color, 3.0 hardness, 9.0 blast resistance and pickaxe drop requirement.");
    }

    private static void CheckQuartzBlocks()
    {
        (Block Block, float Hardness, float Resistance, string Name)[] variants =
        [
            (Blocks.QUARTZ_BLOCK, 0.8f, 0.8f, "quartz block"),
            (Blocks.QUARTZ_STAIRS, 0.8f, 0.8f, "quartz stairs"),
            (Blocks.CHISELED_QUARTZ_BLOCK, 0.8f, 0.8f, "chiseled quartz"),
            (Blocks.QUARTZ_BRICKS, 0.8f, 0.8f, "quartz bricks"),
            (Blocks.SMOOTH_QUARTZ, 2.0f, 6.0f, "smooth quartz"),
            (Blocks.SMOOTH_QUARTZ_STAIRS, 2.0f, 6.0f, "smooth quartz stairs")
        ];

        foreach ((Block block, float hardness, float resistance, string name) in variants)
        {
            BlockState state = block.DefaultState;
            Require(
                ReferenceEquals(block.GetDefaultMapColor(), MapColor.QUARTZ) &&
                state.DestroySpeed == hardness &&
                state.RequiresCorrectToolForDrops &&
                block.ExplosionResistance == resistance,
                $"{name} must retain its quartz map color, {hardness} hardness, {resistance} blast resistance and pickaxe drop requirement.");
        }
    }

    private static void CheckPurpurBlocks()
    {
        (Block Block, string Name)[] blocks =
        [
            (Blocks.PURPUR_BLOCK, "purpur block"),
            (Blocks.PURPUR_STAIRS, "purpur stairs"),
            (Blocks.PURPUR_PILLAR, "purpur pillar")
        ];

        foreach ((Block block, string name) in blocks)
        {
            BlockState state = block.DefaultState;
            Require(
                ReferenceEquals(block.GetDefaultMapColor(), MapColor.COLOR_MAGENTA) &&
                state.DestroySpeed == 1.5f &&
                state.RequiresCorrectToolForDrops &&
                block.ExplosionResistance == 6.0f,
                $"{name} must retain its magenta map color, 1.5 hardness, 6.0 blast resistance and pickaxe drop requirement.");
        }
    }

    private static void CheckPrismarineBlocks()
    {
        (Block Block, MapColor Color, string Name)[] variants =
        [
            (Blocks.PRISMARINE, MapColor.COLOR_CYAN, "prismarine"),
            (Blocks.PRISMARINE_STAIRS, MapColor.COLOR_CYAN, "prismarine stairs"),
            (Blocks.DARK_PRISMARINE, MapColor.DIAMOND, "dark prismarine"),
            (Blocks.DARK_PRISMARINE_STAIRS, MapColor.DIAMOND, "dark prismarine stairs"),
            (Blocks.PRISMARINE_BRICKS, MapColor.DIAMOND, "prismarine bricks"),
            (Blocks.PRISMARINE_BRICK_STAIRS, MapColor.DIAMOND, "prismarine brick stairs")
        ];

        foreach ((Block block, MapColor color, string name) in variants)
        {
            BlockState state = block.DefaultState;
            Require(
                ReferenceEquals(block.GetDefaultMapColor(), color) &&
                state.DestroySpeed == 1.5f &&
                state.RequiresCorrectToolForDrops &&
                block.ExplosionResistance == 6.0f,
                $"{name} must retain its map color, 1.5 hardness, 6.0 blast resistance and pickaxe drop requirement.");
        }
    }

    private static void CheckNetherBrickBlocks()
    {
        Block[] blocks =
        [
            Blocks.NETHER_BRICKS,
            Blocks.CRACKED_NETHER_BRICKS,
            Blocks.CHISELED_NETHER_BRICKS,
            Blocks.NETHER_BRICK_STAIRS
        ];

        foreach (Block block in blocks)
        {
            BlockState state = block.DefaultState;
            Require(
                ReferenceEquals(block.GetDefaultMapColor(), MapColor.NETHER) &&
                state.DestroySpeed == 2.0f &&
                state.RequiresCorrectToolForDrops &&
                block.ExplosionResistance == 6.0f,
                "Nether brick variants must retain their Nether map color, 2.0 hardness, 6.0 blast resistance and pickaxe drop requirement.");
        }
    }

    private static void CheckRedNetherBrickBlock()
    {
        Block[] blocks = [Blocks.RED_NETHER_BRICKS, Blocks.RED_NETHER_BRICK_STAIRS];
        foreach (Block block in blocks)
        {
            BlockState state = block.DefaultState;
            Require(
                ReferenceEquals(block.GetDefaultMapColor(), MapColor.NETHER) &&
                state.DestroySpeed == 2.0f &&
                state.RequiresCorrectToolForDrops &&
                block.ExplosionResistance == 6.0f,
                "Red Nether brick variants must retain their Nether map color, 2.0 hardness, 6.0 blast resistance and pickaxe drop requirement.");
        }
    }

    private static void CheckDripstoneAndObsidianBlocks()
    {
        BlockState dripstone = Blocks.DRIPSTONE_BLOCK.DefaultState;
        BlockState obsidian = Blocks.OBSIDIAN.DefaultState;
        BlockState cryingObsidian = Blocks.CRYING_OBSIDIAN.DefaultState;
        BlockState reinforcedDeepslate = Blocks.REINFORCED_DEEPSLATE.DefaultState;

        Require(
            ReferenceEquals(Blocks.DRIPSTONE_BLOCK.GetDefaultMapColor(), MapColor.TERRACOTTA_BROWN) &&
            dripstone.DestroySpeed == 1.5f &&
            dripstone.RequiresCorrectToolForDrops &&
            Blocks.DRIPSTONE_BLOCK.ExplosionResistance == 1.0f,
            "Dripstone block must retain its brown terracotta map color, 1.5 hardness, 1.0 blast resistance and pickaxe drop requirement.");

        Require(
            ReferenceEquals(Blocks.OBSIDIAN.GetDefaultMapColor(), MapColor.COLOR_BLACK) &&
            obsidian.DestroySpeed == 50.0f &&
            obsidian.RequiresCorrectToolForDrops &&
            Blocks.OBSIDIAN.ExplosionResistance == 1200.0f,
            "Obsidian must retain its black map color, 50.0 hardness, 1200.0 blast resistance and pickaxe drop requirement.");

        Require(
            ReferenceEquals(Blocks.CRYING_OBSIDIAN.GetDefaultMapColor(), MapColor.COLOR_PURPLE) &&
            cryingObsidian.DestroySpeed == 50.0f &&
            cryingObsidian.RequiresCorrectToolForDrops &&
            Blocks.CRYING_OBSIDIAN.ExplosionResistance == 1200.0f &&
            cryingObsidian.GetLightEmission() == 10,
            "Crying obsidian must retain its purple map color, obsidian strength, diamond-tier drops and light level 10.");

        Require(
            ReferenceEquals(Blocks.REINFORCED_DEEPSLATE.GetDefaultMapColor(), MapColor.DEEPSLATE) &&
            reinforcedDeepslate.DestroySpeed == 55.0f &&
            Blocks.REINFORCED_DEEPSLATE.ExplosionResistance == 1200.0f &&
            !reinforcedDeepslate.RequiresCorrectToolForDrops &&
            Blocks.REINFORCED_DEEPSLATE.Properties.PushReactionValue == PushReaction.IMMOVEABLE,
            "Reinforced deepslate must retain its deepslate map color, 55.0 hardness, 1200.0 blast resistance, no tool requirement and immovable piston reaction.");
    }

    private static void CheckBrickAndSmoothStoneBlocks()
    {
        BlockState bricks = Blocks.BRICKS.DefaultState;
        BlockState smoothStone = Blocks.SMOOTH_STONE.DefaultState;

        Require(
            ReferenceEquals(Blocks.BRICKS.GetDefaultMapColor(), MapColor.COLOR_RED) &&
            bricks.DestroySpeed == 2.0f &&
            bricks.RequiresCorrectToolForDrops &&
            Blocks.BRICKS.ExplosionResistance == 6.0f,
            "Bricks must retain their red map color, 2.0 hardness, 6.0 blast resistance and pickaxe drop requirement.");

        Require(
            ReferenceEquals(Blocks.SMOOTH_STONE.GetDefaultMapColor(), MapColor.STONE) &&
            smoothStone.DestroySpeed == 2.0f &&
            smoothStone.RequiresCorrectToolForDrops &&
            Blocks.SMOOTH_STONE.ExplosionResistance == 6.0f,
            "Smooth stone must retain its stone map color, 2.0 hardness, 6.0 blast resistance and pickaxe drop requirement.");
    }

    private static void CheckSeaLantern()
    {
        Block seaLantern = Blocks.SEA_LANTERN;
        Require(
            seaLantern.StateDefinition.PossibleStates.Count == 1 &&
            ReferenceEquals(seaLantern.GetDefaultMapColor(), MapColor.QUARTZ) &&
            seaLantern.DefaultState.DestroySpeed == 0.3f &&
            seaLantern.ExplosionResistance == 0.3f &&
            seaLantern.DefaultState.GetLightEmission() == 15 &&
            !seaLantern.DefaultState.RequiresCorrectToolForDrops &&
            !seaLantern.Properties.IgnitedByLavaValue,
            "Sea lantern must preserve its quartz map color, 0.3 hardness/resistance, level-15 light and non-flammable hand-mining behavior.");
    }

    private static void CheckShroomlight()
    {
        Block shroomlight = Blocks.SHROOMLIGHT;
        Require(
            shroomlight.StateDefinition.PossibleStates.Count == 1 &&
            ReferenceEquals(shroomlight.GetDefaultMapColor(), MapColor.COLOR_RED) &&
            shroomlight.DefaultState.DestroySpeed == 1.0f &&
            shroomlight.ExplosionResistance == 1.0f &&
            shroomlight.DefaultState.GetLightEmission() == 15 &&
            !shroomlight.DefaultState.RequiresCorrectToolForDrops &&
            !shroomlight.Properties.IgnitedByLavaValue,
            "Shroomlight must preserve its red map color, 1.0 hardness/resistance, level-15 light and non-flammable hand-mining behavior.");
    }

    private static void CheckGlowstone()
    {
        Block glowstone = Blocks.GLOWSTONE;
        Require(
            glowstone.StateDefinition.PossibleStates.Count == 1 &&
            ReferenceEquals(glowstone.GetDefaultMapColor(), MapColor.SAND) &&
            glowstone.DefaultState.DestroySpeed == 0.3f &&
            glowstone.ExplosionResistance == 0.3f &&
            glowstone.DefaultState.GetLightEmission() == 15 &&
            !glowstone.DefaultState.RequiresCorrectToolForDrops &&
            !glowstone.Properties.IgnitedByLavaValue,
            "Glowstone must preserve its sand map color, 0.3 hardness/resistance, level-15 light and hand-mining drops.");
    }

    private static void CheckBlueIce()
    {
        Block blueIce = Blocks.BLUE_ICE;
        Require(
            blueIce is not IceBlock &&
            ReferenceEquals(blueIce.GetDefaultMapColor(), MapColor.ICE) &&
            blueIce.DefaultState.DestroySpeed == 2.8f &&
            blueIce.ExplosionResistance == 2.8f &&
            blueIce.Properties.FrictionValue == 0.989f &&
            !blueIce.DefaultState.RequiresCorrectToolForDrops &&
            !blueIce.Properties.IsRandomlyTickingValue,
            "Blue ice must remain a solid non-melting ice block with 2.8 hardness/resistance and 0.989 friction.");
    }

    private static void CheckPackedMud()
    {
        BlockState packedMud = Blocks.PACKED_MUD.DefaultState;
        Require(
            ReferenceEquals(Blocks.PACKED_MUD.GetDefaultMapColor(), MapColor.DIRT) &&
            packedMud.DestroySpeed == 1.0f &&
            Blocks.PACKED_MUD.ExplosionResistance == 3.0f &&
            !packedMud.RequiresCorrectToolForDrops,
            "Packed mud must retain its dirt map color, 1.0 hardness, 3.0 blast resistance and hand-mining drops.");
    }

    private static void CheckBookshelf()
    {
        Block bookshelf = Blocks.BOOKSHELF;
        Require(
            bookshelf.StateDefinition.PossibleStates.Count == 1 &&
            ReferenceEquals(bookshelf.GetDefaultMapColor(), MapColor.WOOD) &&
            bookshelf.DefaultState.DestroySpeed == 1.5f &&
            bookshelf.ExplosionResistance == 1.5f &&
            !bookshelf.DefaultState.RequiresCorrectToolForDrops &&
            bookshelf.Properties.IgnitedByLavaValue &&
            bookshelf.Properties.HasCollisionValue &&
            bookshelf.Properties.CanOccludeValue,
            "Bookshelf must preserve its wood map color, 1.5 hardness/resistance, lava flammability and opaque full-block collision.");
    }

    private static void CheckHayBlock()
    {
        RotatedPillarBlock hay = Blocks.HAY_BLOCK as RotatedPillarBlock ??
            throw new InvalidOperationException("Hay block must reuse RotatedPillarBlock.");
        Direction.Axis[] axes = [Direction.Axis.X, Direction.Axis.Y, Direction.Axis.Z];

        Require(
            hay.StateDefinition.PossibleStates.Count == 3 &&
            hay.DefaultState.GetValue(RotatedPillarBlock.AXIS) == Direction.Axis.Y &&
            axes.All(axis => ReferenceEquals(
                hay.Properties.MapColorValue(
                    hay.DefaultState.SetValue(RotatedPillarBlock.AXIS, axis)),
                MapColor.COLOR_YELLOW)) &&
            hay.DefaultState.DestroySpeed == 0.5f &&
            hay.ExplosionResistance == 0.5f &&
            !hay.DefaultState.RequiresCorrectToolForDrops &&
            !hay.Properties.IgnitedByLavaValue &&
            hay.Properties.HasCollisionValue &&
            hay.Properties.CanOccludeValue,
            "Hay block must preserve three axis states, yellow map color, 0.5 hardness/resistance and full opaque collision without a tool requirement.");
    }

    private static void CheckDriedKelpBlock()
    {
        Block driedKelp = Blocks.DRIED_KELP_BLOCK;
        Require(
            driedKelp.StateDefinition.PossibleStates.Count == 1 &&
            ReferenceEquals(driedKelp.GetDefaultMapColor(), MapColor.COLOR_GREEN) &&
            driedKelp.DefaultState.DestroySpeed == 0.5f &&
            driedKelp.ExplosionResistance == 2.5f &&
            !driedKelp.DefaultState.RequiresCorrectToolForDrops &&
            !driedKelp.Properties.IgnitedByLavaValue &&
            driedKelp.Properties.HasCollisionValue &&
            driedKelp.Properties.CanOccludeValue,
            "Dried kelp block must preserve its green map color, 0.5 hardness, 2.5 blast resistance and opaque full-block collision without a correct-tool drop requirement.");
    }

    private static void CheckAmethystBlock()
    {
        Block amethyst = Blocks.AMETHYST_BLOCK;
        Require(
            amethyst.StateDefinition.PossibleStates.Count == 1 &&
            ReferenceEquals(amethyst.GetDefaultMapColor(), MapColor.COLOR_PURPLE) &&
            amethyst.DefaultState.DestroySpeed == 1.5f &&
            amethyst.ExplosionResistance == 1.5f &&
            amethyst.DefaultState.RequiresCorrectToolForDrops &&
            !amethyst.Properties.IgnitedByLavaValue &&
            amethyst.Properties.HasCollisionValue &&
            amethyst.Properties.CanOccludeValue,
            "Amethyst block must preserve its purple map color, 1.5 hardness/resistance, pickaxe drop requirement and opaque full-block collision.");
    }

    private static void CheckMossBlock()
    {
        BlockState moss = Blocks.MOSS_BLOCK.DefaultState;
        Require(
            ReferenceEquals(Blocks.MOSS_BLOCK.GetDefaultMapColor(), MapColor.COLOR_GREEN) &&
            moss.DestroySpeed == 0.1f &&
            !moss.RequiresCorrectToolForDrops &&
            Blocks.MOSS_BLOCK.ExplosionResistance == 0.1f,
            "Moss block must retain its green map color, 0.1 hardness/resistance and no correct-tool drop requirement.");
    }

    private static void CheckChiseledResinBricks()
    {
        Block chiseled = Blocks.CHISELED_RESIN_BRICKS;
        Block baseBlock = Blocks.RESIN_BRICKS;

        Require(
            chiseled.StateDefinition.PossibleStates.Count == 1 &&
            ReferenceEquals(chiseled.GetDefaultMapColor(), baseBlock.GetDefaultMapColor()) &&
            chiseled.DefaultState.DestroySpeed == baseBlock.DefaultState.DestroySpeed &&
            chiseled.DefaultState.RequiresCorrectToolForDrops == baseBlock.DefaultState.RequiresCorrectToolForDrops &&
            chiseled.ExplosionResistance == baseBlock.ExplosionResistance,
            "Chiseled resin bricks must preserve the base resin-brick material properties and single default state.");
    }

    private static void CheckSandstoneVariants()
    {
        (Block Block, float Hardness, float Resistance, string Name)[] blocks =
        [
            (Blocks.CHISELED_SANDSTONE, 0.8f, 0.8f, "chiseled sandstone"),
            (Blocks.CUT_SANDSTONE, 0.8f, 0.8f, "cut sandstone"),
            (Blocks.SMOOTH_SANDSTONE, 2.0f, 6.0f, "smooth sandstone"),
            (Blocks.SANDSTONE_STAIRS, 0.8f, 0.8f, "sandstone stairs"),
            (Blocks.SMOOTH_SANDSTONE_STAIRS, 2.0f, 6.0f, "smooth sandstone stairs")
        ];

        foreach ((Block block, float hardness, float resistance, string name) in blocks)
        {
            BlockState state = block.DefaultState;
            Require(
                ReferenceEquals(block.GetDefaultMapColor(), MapColor.SAND) &&
                state.DestroySpeed == hardness &&
                state.RequiresCorrectToolForDrops &&
                block.ExplosionResistance == resistance,
                $"{name} must retain its sand map color, {hardness} hardness, {resistance} blast resistance and pickaxe drop requirement.");
        }
    }

    private static void CheckDeepslateVariants()
    {
        Block[] blocks =
        [
            Blocks.COBBLED_DEEPSLATE,
            Blocks.COBBLED_DEEPSLATE_STAIRS,
            Blocks.CHISELED_DEEPSLATE,
            Blocks.DEEPSLATE_BRICKS,
            Blocks.CRACKED_DEEPSLATE_BRICKS,
            Blocks.DEEPSLATE_TILES,
            Blocks.CRACKED_DEEPSLATE_TILES,
            Blocks.POLISHED_DEEPSLATE,
            Blocks.POLISHED_DEEPSLATE_STAIRS
        ];

        foreach (Block block in blocks)
        {
            BlockState state = block.DefaultState;
            Require(
                ReferenceEquals(block.GetDefaultMapColor(), MapColor.DEEPSLATE) &&
                state.DestroySpeed == 3.5f &&
                state.RequiresCorrectToolForDrops &&
                block.ExplosionResistance == 6.0f,
                "Deepslate variants must retain their deepslate map color, 3.5 hardness, 6.0 blast resistance and pickaxe drop requirement.");
        }
    }

    private static void CheckBambooMosaic()
    {
        BlockState state = Blocks.BAMBOO_MOSAIC.DefaultState;
        Require(
            ReferenceEquals(Blocks.BAMBOO_MOSAIC.GetDefaultMapColor(), MapColor.COLOR_YELLOW) &&
            state.DestroySpeed == 2.0f &&
            Blocks.BAMBOO_MOSAIC.ExplosionResistance == 3.0f &&
            state.RequiresCorrectToolForDrops &&
            Blocks.BAMBOO_MOSAIC.Properties.IgnitedByLavaValue &&
            Blocks.BAMBOO_MOSAIC.StateDefinition.PossibleStates.Count == 1,
            "Bamboo mosaic must preserve its yellow map color, 2.0 hardness, 3.0 blast resistance, axe drop requirement, lava ignition and single default state.");
    }

    private static void CheckWoodBaseBlocks()
    {
        (Block Block, MapColor MapColor, bool IgnitedByLava, string Name)[] planks =
        [
            (Blocks.OAK_PLANKS, MapColor.WOOD, true, "Oak"),
            (Blocks.ACACIA_PLANKS, MapColor.COLOR_ORANGE, true, "Acacia"),
            (Blocks.BIRCH_PLANKS, MapColor.SAND, true, "Birch"),
            (Blocks.CHERRY_PLANKS, MapColor.TERRACOTTA_WHITE, true, "Cherry"),
            (Blocks.DARK_OAK_PLANKS, MapColor.COLOR_BROWN, true, "Dark oak"),
            (Blocks.JUNGLE_PLANKS, MapColor.DIRT, true, "Jungle"),
            (Blocks.SPRUCE_PLANKS, MapColor.PODZOL, true, "Spruce"),
            (Blocks.MANGROVE_PLANKS, MapColor.COLOR_RED, true, "Mangrove"),
            (Blocks.BAMBOO_PLANKS, MapColor.COLOR_YELLOW, true, "Bamboo"),
            (Blocks.PALE_OAK_PLANKS, MapColor.QUARTZ, true, "Pale oak"),
            (Blocks.POPLAR_PLANKS, MapColor.COLOR_LIGHT_GRAY, true, "Poplar"),
            (Blocks.CRIMSON_PLANKS, MapColor.CRIMSON_STEM, false, "Crimson"),
            (Blocks.WARPED_PLANKS, MapColor.WARPED_STEM, false, "Warped")
        ];

        foreach ((Block block, MapColor mapColor, bool ignitedByLava, string name) in planks)
        {
            BlockState state = block.DefaultState;
            Require(
                ReferenceEquals(block.GetDefaultMapColor(), mapColor) &&
                state.DestroySpeed == 2.0f &&
                block.ExplosionResistance == 3.0f &&
                !state.RequiresCorrectToolForDrops &&
                block.Properties.IgnitedByLavaValue == ignitedByLava &&
                block.StateDefinition.PossibleStates.Count == 1,
                $"{name} planks must preserve their map color, 2.0 hardness, 3.0 blast resistance, unrestricted drops, expected lava ignition and single default state.");
        }
    }

    private static void CheckTuffVariants()
    {
        Block[] blocks =
        [
            Blocks.CHISELED_TUFF,
            Blocks.CHISELED_TUFF_BRICKS,
            Blocks.POLISHED_TUFF,
            Blocks.POLISHED_TUFF_STAIRS,
            Blocks.TUFF_BRICKS,
            Blocks.TUFF_BRICK_STAIRS,
            Blocks.TUFF_STAIRS
        ];

        foreach (Block block in blocks)
        {
            BlockState state = block.DefaultState;
            Require(
                ReferenceEquals(block.GetDefaultMapColor(), MapColor.TERRACOTTA_GRAY) &&
                state.DestroySpeed == 1.5f &&
                state.RequiresCorrectToolForDrops &&
                block.ExplosionResistance == 6.0f,
                "Tuff masonry blocks must retain their tuff map color, 1.5 hardness, 6.0 blast resistance and pickaxe drop requirement.");
        }
    }

    private static void CheckPropertiesFullCopy()
    {
        Func<BlockState, int> lightEmission = static _ => 13;
        Func<BlockState, bool> emissiveRendering = static _ => true;
        Func<BlockState, MapColor> mapColor = static _ => MapColor.NONE;
        Func<BlockState, BlockGetter, BlockPos, bool> redstoneConductor =
            static (_, _, _) => true;
        Func<BlockState, BlockGetter, BlockPos, bool> suffocating =
            static (_, _, _) => true;
        Func<BlockState, BlockGetter, BlockPos, AABB, bool> viewBlocking =
            static (_, _, _, _) => true;
        Func<BlockState, BlockGetter, BlockPos, BlockPos?> postProcess =
            static (_, _, _) => BlockPos.Zero;

#pragma warning disable CS0618
        var source = BlockProperties.Of()
            .Strength(2.5f, 6.75f)
            .Friction(0.37f)
            .SpeedFactor(0.8f)
            .JumpFactor(0.9f)
            .BounceRestitution(0.25f)
            .FallDistanceReduction(0.4f)
            .NoCollision()
            .RandomTicks()
            .DynamicShape()
            .ForceSolidOn()
            .ForceSolidOff()
            .IgnitedByLava()
            .Liquid()
            .Replaceable()
            .NoTerrainParticles()
            .Air()
            .RequiresCorrectToolForDrops()
            .OffsetType(OffsetType.XYZ)
            .LightLevel(lightEmission)
            .EmissiveRendering(emissiveRendering)
            .MapColor(mapColor)
            .IsRedstoneConductor(redstoneConductor)
            .IsSuffocating(suffocating)
            .IsViewBlocking(viewBlocking)
            .PostProcess(postProcess)
            .PushReaction(Asteria.Content.Materials.PushReaction.IGNORE_ENTITY);
#pragma warning restore CS0618

        var sourceBlock = new DefaultDestroyTimeBlock(source);
        BlockProperties copy = BlockProperties.OfFullCopy(sourceBlock);

        Require(
            !ReferenceEquals(copy, source) &&
            copy.DestroyTimeValue == 2.5f &&
            copy.ExplosionResistanceValue == 6.75f &&
            copy.RequiresCorrectToolForDropsValue &&
            copy.FrictionValue == 0.37f &&
            copy.SpeedFactorValue == 0.8f &&
            copy.JumpFactorValue == 0.9f &&
            copy.BounceRestitutionValue == 0.25f &&
            copy.FallDistanceReductionValue == 0.4f,
            "OfFullCopy must copy every modeled scalar property into an independent builder.");

        Require(
            !copy.HasCollisionValue &&
            !copy.CanOccludeValue &&
            copy.IsRandomlyTickingValue &&
            copy.DynamicShapeValue &&
            copy.ForceSolidOnValue &&
            copy.ForceSolidOffValue &&
            copy.IgnitedByLavaValue &&
            copy.IsLiquidValue &&
            copy.ReplaceableValue &&
            !copy.SpawnTerrainParticlesValue &&
            copy.IsAir,
            "OfFullCopy must preserve every modeled block behavior flag, including legacy compatibility flags.");

        Require(
            ReferenceEquals(copy.LightEmissionValue, lightEmission) &&
            ReferenceEquals(copy.EmissiveRenderingValue, emissiveRendering) &&
            ReferenceEquals(copy.MapColorValue, mapColor) &&
            ReferenceEquals(copy.OffsetFunctionValue, source.OffsetFunctionValue) &&
            ReferenceEquals(copy.IsRedstoneConductorValue, redstoneConductor) &&
            ReferenceEquals(copy.IsSuffocatingValue, suffocating) &&
            ReferenceEquals(copy.IsViewBlockingValue, viewBlocking) &&
            ReferenceEquals(copy.PostProcessValue, postProcess) &&
            copy.PushReactionValue == Asteria.Content.Materials.PushReaction.IGNORE_ENTITY,
            "OfFullCopy must retain the configured callbacks, offset function and push reaction without wrapping them.");

        source.DestroyTime(4.0f);
        copy.Friction(0.6f);
        Require(
            source.DestroyTimeValue == 4.0f &&
            copy.DestroyTimeValue == 2.5f &&
            source.FrictionValue == 0.37f &&
            copy.FrictionValue == 0.6f,
            "Mutating either builder after OfFullCopy must not mutate the other builder's scalar properties.");

        BlockProperties noOcclusionSource = BlockProperties.Of().NoOcclusion();
        var noOcclusionBlock = new DefaultDestroyTimeBlock(noOcclusionSource);
        BlockProperties noOcclusionCopy = BlockProperties.OfFullCopy(noOcclusionBlock);
        Require(
            noOcclusionCopy.HasCollisionValue && !noOcclusionCopy.CanOccludeValue,
            "OfFullCopy must preserve noOcclusion independently from the collision flag.");
    }

    private static void CheckDefaultDestroyTime()
    {
        var defaultBlock = new DefaultDestroyTimeBlock(BlockProperties.Of());
        Require(
            defaultBlock.GetDefaultDestroyTime() == 0.0f,
            "BlockBehaviour.defaultDestroyTime must expose the default destroy-time value.");

        var properties = BlockProperties.Of().DestroyTime(1.25f);
        var block = new DefaultDestroyTimeBlock(properties);
        Require(
            block.GetDefaultDestroyTime() == 1.25f &&
            block.DefaultState.DestroySpeed == 1.25f,
            "The block default destroy time and initial state destroy speed must both use the configured property.");

        properties.DestroyTime(3.5f);
        Require(
            block.GetDefaultDestroyTime() == 3.5f,
            "BlockBehaviour.defaultDestroyTime must read the retained Properties builder rather than a construction-time copy.");
        Require(
            block.DefaultState.DestroySpeed == 1.25f,
            "An existing BlockState must retain its destroy-speed snapshot when the builder is later mutated.");
    }

    private sealed class DefaultDestroyTimeBlock : Block
    {
        public DefaultDestroyTimeBlock(BlockProperties properties)
            : base(properties, createIntrusiveRegistryHolder: false)
        {
            InitializeStateCaches();
        }
    }

    private static void CheckDefaultViewBlockingTracksSuffocationProperty()
    {
        var properties = BlockProperties.Of();
        var block = new OffsetCacheValidationBlock(properties);
        BlockState state = block.DefaultState;
        var nearPlane = new AABB(0.0, 0.0, 0.0, 1.0, 1.0, 1.0);

        Require(
            !state.IsViewBlocking(EmptyBlockGetter.Instance, BlockPos.Zero, nearPlane),
            "The default view-blocking predicate must initially delegate to the default suffocation predicate.");

        properties.IsSuffocating(static (_, _, _) => true);

        Require(
            state.IsViewBlocking(EmptyBlockGetter.Instance, BlockPos.Zero, nearPlane),
            "The default view-blocking predicate must retain the vanilla closure over BlockProperties and observe a later suffocation-predicate replacement.");
    }

    private static void CheckOffsetCacheValidation()
    {
        InvalidOperationException? exception = null;
        try
        {
            _ = new OffsetCacheValidationBlock(
                BlockProperties.Of().OffsetType(OffsetType.XZ));
        }
        catch (InvalidOperationException caught)
        {
            exception = caught;
        }

        Require(
            exception?.Message ==
                "null has a collision shape and an offset type, but is not marked as dynamicShape in its properties.",
            "A non-dynamic block with a non-empty collision shape and an offset function must fail cache initialization with the vanilla diagnostic.");

        _ = new OffsetCacheValidationBlock(
            BlockProperties.Of().OffsetType(OffsetType.XZ).DynamicShape());
    }

    private static void CheckBlockSeed()
    {
        var position = new BlockPos(-17, 82, 35);
        Require(
            Blocks.STONE.DefaultState.GetSeed(position) ==
            Mth.GetSeed(position.GetX(), position.GetY(), position.GetZ()),
            "The default Block.getSeed implementation must delegate to Mth.getSeed(BlockPos).");

        var block = new OverrideBlock();
        Require(
            block.DefaultState.GetSeed(position) == 987654321L,
            "BlockState.GetSeed must dispatch to the owning block's override.");
    }

    private sealed class OffsetCacheValidationBlock : Block
    {
        public OffsetCacheValidationBlock(BlockProperties properties)
            : base(properties, createIntrusiveRegistryHolder: false)
        {
            InitializeStateCaches();
        }
    }

    private sealed class CollisionTestBlock : Block
    {
        public CollisionTestBlock()
            : base(
                BlockProperties.Of().NoCollision().OffsetType(OffsetType.XZ),
                createIntrusiveRegistryHolder: false)
        {
            InitializeStateCaches();
        }
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
