using Asteria.Content.Blocks;
using Asteria.Content.Identifiers;
using Asteria.Content.Registries;
using Asteria.Core;
using Asteria.Core.Shapes;
using Asteria.World;

internal static class BlockTagChecks
{
    public static void Run()
    {
        Holder<Block>.Reference airHolder = Blocks.AIR.BuiltInRegistryHolder ??
            throw new InvalidOperationException("The built-in air block must own an intrusive registry holder.");
        TagKey<Block> causesSuffocation = BlockTags.CausesSuffocation;

        Require(
            BlockTags.BlocksMotionInHeightmap.Registry == BuiltInRegistries.Block.Key &&
            BlockTags.BlocksMotionInHeightmapNoLeaves.Registry == BuiltInRegistries.Block.Key &&
            BlockTags.Leaves.Registry == BuiltInRegistries.Block.Key &&
            BlockTags.Walls.Registry == BuiltInRegistries.Block.Key &&
            BlockTags.Bars.Registry == BuiltInRegistries.Block.Key &&
            BlockTags.BlocksFluidFlow.Registry == BuiltInRegistries.Block.Key &&
            BlockTags.Fences.Registry == BuiltInRegistries.Block.Key &&
            BlockTags.WoodenFences.Registry == BuiltInRegistries.Block.Key &&
            BlockTags.Fire.Registry == BuiltInRegistries.Block.Key &&
            BlockTags.PreventsNearbyLeafDecay.Registry == BuiltInRegistries.Block.Key &&
            BlockTags.CannotSupportSnowLayer.Registry == BuiltInRegistries.Block.Key &&
            BlockTags.SupportOverrideSnowLayer.Registry == BuiltInRegistries.Block.Key &&
            BlockTags.Dirt.Registry == BuiltInRegistries.Block.Key &&
            BlockTags.GrassBlocks.Registry == BuiltInRegistries.Block.Key &&
            BlockTags.MossBlocks.Registry == BuiltInRegistries.Block.Key &&
            BlockTags.Mud.Registry == BuiltInRegistries.Block.Key &&
            BlockTags.SubstrateOverworld.Registry == BuiltInRegistries.Block.Key &&
            BlockTags.SupportsVegetation.Registry == BuiltInRegistries.Block.Key &&
            BlockTags.WallPostOverride.Registry == BuiltInRegistries.Block.Key &&
            BlockTags.FallDamageResetting.Registry == BuiltInRegistries.Block.Key &&
            causesSuffocation.Registry == BuiltInRegistries.Block.Key,
            "Heightmap block tags must target the built-in block registry.");

        Require(
            BlockTags.BlocksMotionInHeightmap.Location == ResourceLocation.Parse("asteria:blocks_motion_in_heightmap") &&
            BlockTags.BlocksMotionInHeightmapNoLeaves.Location == ResourceLocation.Parse("asteria:blocks_motion_in_heightmap_no_leaves") &&
            BlockTags.Leaves.Location == ResourceLocation.Parse("asteria:leaves") &&
            BlockTags.Walls.Location == ResourceLocation.Parse("asteria:walls") &&
            BlockTags.Bars.Location == ResourceLocation.Parse("asteria:bars") &&
            BlockTags.BlocksFluidFlow.Location == ResourceLocation.Parse("asteria:blocks_fluid_flow") &&
            BlockTags.Fences.Location == ResourceLocation.Parse("asteria:fences") &&
            BlockTags.WoodenFences.Location == ResourceLocation.Parse("asteria:wooden_fences") &&
            BlockTags.Fire.Location == ResourceLocation.Parse("asteria:fire") &&
            BlockTags.PreventsNearbyLeafDecay.Location == ResourceLocation.Parse("asteria:prevents_nearby_leaf_decay") &&
            BlockTags.CannotSupportSnowLayer.Location == ResourceLocation.Parse("asteria:cannot_support_snow_layer") &&
            BlockTags.SupportOverrideSnowLayer.Location == ResourceLocation.Parse("asteria:support_override_snow_layer") &&
            BlockTags.Dirt.Location == ResourceLocation.Parse("asteria:dirt") &&
            BlockTags.GrassBlocks.Location == ResourceLocation.Parse("asteria:grass_blocks") &&
            BlockTags.MossBlocks.Location == ResourceLocation.Parse("asteria:moss_blocks") &&
            BlockTags.Mud.Location == ResourceLocation.Parse("asteria:mud") &&
            BlockTags.SubstrateOverworld.Location == ResourceLocation.Parse("asteria:substrate_overworld") &&
            BlockTags.SupportsVegetation.Location == ResourceLocation.Parse("asteria:supports_vegetation") &&
            BlockTags.WallPostOverride.Location == ResourceLocation.Parse("asteria:wall_post_override") &&
            BlockTags.FallDamageResetting.Location == ResourceLocation.Parse("asteria:fall_damage_resetting") &&
            causesSuffocation.Location == ResourceLocation.Parse("asteria:causes_suffocation") &&
            BlockTags.NeedsStoneTool.Location == ResourceLocation.Parse("asteria:needs_stone_tool") &&
            BlockTags.NeedsIronTool.Location == ResourceLocation.Parse("asteria:needs_iron_tool") &&
            BlockTags.NeedsDiamondTool.Location == ResourceLocation.Parse("asteria:needs_diamond_tool") &&
            BlockTags.IncorrectForWoodenTool.Location == ResourceLocation.Parse("asteria:incorrect_for_wooden_tool") &&
            BlockTags.IncorrectForGoldTool.Location == ResourceLocation.Parse("asteria:incorrect_for_gold_tool") &&
            BlockTags.IncorrectForStoneTool.Location == ResourceLocation.Parse("asteria:incorrect_for_stone_tool") &&
            BlockTags.IncorrectForCopperTool.Location == ResourceLocation.Parse("asteria:incorrect_for_copper_tool") &&
            BlockTags.IncorrectForIronTool.Location == ResourceLocation.Parse("asteria:incorrect_for_iron_tool") &&
            BlockTags.IncorrectForDiamondTool.Location == ResourceLocation.Parse("asteria:incorrect_for_diamond_tool") &&
            BlockTags.IncorrectForNetheriteTool.Location == ResourceLocation.Parse("asteria:incorrect_for_netherite_tool"),
            "Built-in block-tag locations must use Minecraft's canonical namespace and paths.");

        Require(
            Blocks.COBBLESTONE_WALL.DefaultState.Is(BlockTags.Walls) &&
            Blocks.MOSSY_COBBLESTONE_WALL.DefaultState.Is(BlockTags.Walls) &&
            Blocks.BRICK_WALL.DefaultState.Is(BlockTags.Walls) &&
            Blocks.PRISMARINE_WALL.DefaultState.Is(BlockTags.Walls) &&
            Blocks.MOSSY_STONE_BRICK_WALL.DefaultState.Is(BlockTags.Walls) &&
            Blocks.GRANITE_WALL.DefaultState.Is(BlockTags.Walls) &&
            Blocks.STONE_BRICK_WALL.DefaultState.Is(BlockTags.Walls) &&
            Blocks.NETHER_BRICK_WALL.DefaultState.Is(BlockTags.Walls) &&
            Blocks.ANDESITE_WALL.DefaultState.Is(BlockTags.Walls) &&
            Blocks.RED_NETHER_BRICK_WALL.DefaultState.Is(BlockTags.Walls) &&
            Blocks.SANDSTONE_WALL.DefaultState.Is(BlockTags.Walls) &&
            Blocks.TUFF_WALL.DefaultState.Is(BlockTags.Walls) &&
            Blocks.POLISHED_TUFF_WALL.DefaultState.Is(BlockTags.Walls) &&
            Blocks.TUFF_BRICK_WALL.DefaultState.Is(BlockTags.Walls) &&
            Blocks.SULFUR_WALL.DefaultState.Is(BlockTags.Walls) &&
            Blocks.CINNABAR_WALL.DefaultState.Is(BlockTags.Walls) &&
            Blocks.COBBLED_DEEPSLATE_WALL.DefaultState.Is(BlockTags.Walls) &&
            Blocks.POLISHED_DEEPSLATE_WALL.DefaultState.Is(BlockTags.Walls) &&
            Blocks.DEEPSLATE_TILE_WALL.DefaultState.Is(BlockTags.Walls) &&
            Blocks.DEEPSLATE_BRICK_WALL.DefaultState.Is(BlockTags.Walls) &&
            Blocks.RESIN_BRICK_WALL.DefaultState.Is(BlockTags.Walls) &&
            Blocks.MUD_BRICK_WALL.DefaultState.Is(BlockTags.Walls) &&
            Blocks.POLISHED_SULFUR_WALL.DefaultState.Is(BlockTags.Walls) &&
            Blocks.SULFUR_BRICK_WALL.DefaultState.Is(BlockTags.Walls) &&
            Blocks.POLISHED_CINNABAR_WALL.DefaultState.Is(BlockTags.Walls) &&
            Blocks.CINNABAR_BRICK_WALL.DefaultState.Is(BlockTags.Walls) &&
            Blocks.END_STONE_BRICK_WALL.DefaultState.Is(BlockTags.Walls) &&
            Blocks.DIORITE_WALL.DefaultState.Is(BlockTags.Walls) &&
            Blocks.BLACKSTONE_WALL.DefaultState.Is(BlockTags.Walls) &&
            Blocks.POLISHED_BLACKSTONE_BRICK_WALL.DefaultState.Is(BlockTags.Walls) &&
            Blocks.POLISHED_BLACKSTONE_WALL.DefaultState.Is(BlockTags.Walls) &&
            !Blocks.COBBLESTONE_WALL.DefaultState.Is(BlockTags.WallPostOverride),
            "Registered wall variants must bind to the walls tag while wall-post override remains empty.");

        Require(
            Blocks.IRON_BARS.DefaultState.Is(BlockTags.Bars) &&
            Blocks.COPPER_BARS.DefaultState.Is(BlockTags.Bars) &&
            Blocks.EXPOSED_COPPER_BARS.DefaultState.Is(BlockTags.Bars) &&
            Blocks.WEATHERED_COPPER_BARS.DefaultState.Is(BlockTags.Bars) &&
            Blocks.OXIDIZED_COPPER_BARS.DefaultState.Is(BlockTags.Bars) &&
            Blocks.WAXED_COPPER_BARS.DefaultState.Is(BlockTags.Bars) &&
            Blocks.WAXED_EXPOSED_COPPER_BARS.DefaultState.Is(BlockTags.Bars) &&
            Blocks.WAXED_WEATHERED_COPPER_BARS.DefaultState.Is(BlockTags.Bars) &&
            Blocks.WAXED_OXIDIZED_COPPER_BARS.DefaultState.Is(BlockTags.Bars),
            "Iron and copper bars must bind to the bars connection tag.");

        Require(
            Blocks.NETHER_BRICK_FENCE.DefaultState.Is(BlockTags.Fences) &&
            !Blocks.NETHER_BRICK_FENCE.DefaultState.Is(BlockTags.WoodenFences),
            "Nether brick fence must be classified as a non-wooden fence.");

        Block[] expectedMotionBlocks =
        [
            Blocks.CHISELED_TUFF,
            Blocks.CHISELED_TUFF_BRICKS,
            Blocks.POLISHED_TUFF,
            Blocks.POLISHED_TUFF_STAIRS,
            Blocks.TUFF_BRICKS,
            Blocks.TUFF_BRICK_STAIRS,
            Blocks.TUFF_SLAB,
            Blocks.TUFF_BRICK_SLAB,
            Blocks.POLISHED_TUFF_SLAB,
            Blocks.COBBLED_DEEPSLATE_SLAB,
            Blocks.DEEPSLATE_BRICK_SLAB,
            Blocks.DEEPSLATE_TILE_SLAB,
            Blocks.POLISHED_DEEPSLATE_SLAB,
            Blocks.BRICK_SLAB,
            Blocks.STONE_SLAB,
            Blocks.SMOOTH_STONE_SLAB,
            Blocks.SANDSTONE_SLAB,
            Blocks.CUT_SANDSTONE_SLAB,
            Blocks.SMOOTH_SANDSTONE_SLAB,
            Blocks.DIORITE_SLAB,
            Blocks.POLISHED_ANDESITE_SLAB,
            Blocks.POLISHED_DIORITE_SLAB,
            Blocks.BLACKSTONE_SLAB,
            Blocks.POLISHED_BLACKSTONE_SLAB,
            Blocks.COBBLESTONE_SLAB,
            Blocks.MOSSY_COBBLESTONE_SLAB,
            Blocks.STONE_BRICK_SLAB,
            Blocks.MOSSY_STONE_BRICK_SLAB,
            Blocks.ANDESITE_SLAB,
            Blocks.ANDESITE,
            Blocks.ANDESITE_STAIRS,
            Blocks.DIORITE,
            Blocks.DIORITE_STAIRS,
            Blocks.POLISHED_ANDESITE,
            Blocks.POLISHED_DIORITE,
            Blocks.POLISHED_DIORITE_STAIRS,
            Blocks.BASALT,
            Blocks.POLISHED_BASALT,
            Blocks.SMOOTH_BASALT,
            Blocks.BLACKSTONE,
            Blocks.BLACKSTONE_STAIRS,
            Blocks.GILDED_BLACKSTONE,
            Blocks.POLISHED_BLACKSTONE,
            Blocks.POLISHED_BLACKSTONE_STAIRS,
            Blocks.CHISELED_POLISHED_BLACKSTONE,
            Blocks.POLISHED_BLACKSTONE_BRICKS,
            Blocks.POLISHED_BLACKSTONE_BRICK_STAIRS,
            Blocks.CRACKED_POLISHED_BLACKSTONE_BRICKS,
            Blocks.COBBLESTONE,
            Blocks.COBBLESTONE_STAIRS,
            Blocks.MOSSY_COBBLESTONE,
            Blocks.MOSSY_COBBLESTONE_STAIRS,
            Blocks.STONE_BRICKS,
            Blocks.STONE_BRICK_STAIRS,
            Blocks.CRACKED_STONE_BRICKS,
            Blocks.CHISELED_STONE_BRICKS,
            Blocks.MOSSY_STONE_BRICKS,
            Blocks.MOSSY_STONE_BRICK_STAIRS,
            Blocks.GRANITE_STAIRS,
            Blocks.POLISHED_ANDESITE_STAIRS,
            Blocks.POLISHED_GRANITE_STAIRS,
            Blocks.DRIPSTONE_BLOCK,
            Blocks.OBSIDIAN,
            Blocks.CRYING_OBSIDIAN,
            Blocks.END_STONE,
            Blocks.END_STONE_BRICKS,
            Blocks.END_STONE_BRICK_STAIRS,
            Blocks.END_STONE_BRICK_SLAB,
            Blocks.QUARTZ_BLOCK,
            Blocks.QUARTZ_STAIRS,
            Blocks.CHISELED_QUARTZ_BLOCK,
            Blocks.QUARTZ_BRICKS,
            Blocks.SMOOTH_QUARTZ,
            Blocks.SMOOTH_QUARTZ_STAIRS,
            Blocks.QUARTZ_PILLAR,
            Blocks.PURPUR_BLOCK,
            Blocks.PURPUR_STAIRS,
            Blocks.PURPUR_PILLAR,
            Blocks.PURPUR_SLAB,
            Blocks.PRISMARINE,
            Blocks.PRISMARINE_STAIRS,
            Blocks.DARK_PRISMARINE,
            Blocks.DARK_PRISMARINE_STAIRS,
            Blocks.PRISMARINE_BRICKS,
            Blocks.PRISMARINE_BRICK_STAIRS,
            Blocks.PRISMARINE_SLAB,
            Blocks.DARK_PRISMARINE_SLAB,
            Blocks.PRISMARINE_BRICK_SLAB,
            Blocks.QUARTZ_SLAB,
            Blocks.SMOOTH_QUARTZ_SLAB,
            Blocks.POLISHED_BLACKSTONE_BRICK_SLAB,
            Blocks.NETHERRACK,
            Blocks.NETHER_BRICKS,
            Blocks.NETHER_BRICK_SLAB,
            Blocks.NETHER_BRICK_STAIRS,
            Blocks.CRACKED_NETHER_BRICKS,
            Blocks.CHISELED_NETHER_BRICKS,
            Blocks.RED_NETHER_BRICKS,
            Blocks.RED_NETHER_BRICK_STAIRS,
            Blocks.RED_NETHER_BRICK_SLAB,
            Blocks.BRICKS,
            Blocks.BRICK_STAIRS,
            Blocks.SMOOTH_STONE,
            Blocks.MOSS_BLOCK,
            Blocks.CHISELED_SANDSTONE,
            Blocks.CUT_SANDSTONE,
            Blocks.SMOOTH_SANDSTONE,
            Blocks.SMOOTH_SANDSTONE_STAIRS,
            Blocks.COBBLED_DEEPSLATE,
            Blocks.COBBLED_DEEPSLATE_STAIRS,
            Blocks.CHISELED_DEEPSLATE,
            Blocks.DEEPSLATE_BRICKS,
            Blocks.DEEPSLATE_BRICK_STAIRS,
            Blocks.CRACKED_DEEPSLATE_BRICKS,
            Blocks.DEEPSLATE_TILES,
            Blocks.DEEPSLATE_TILE_STAIRS,
            Blocks.CRACKED_DEEPSLATE_TILES,
            Blocks.POLISHED_DEEPSLATE,
            Blocks.POLISHED_DEEPSLATE_STAIRS,
            Blocks.BEDROCK,
            Blocks.REINFORCED_DEEPSLATE,
            Blocks.CALCITE,
            Blocks.CINNABAR,
            Blocks.CINNABAR_SLAB,
            Blocks.CINNABAR_BRICK_STAIRS,
            Blocks.CINNABAR_BRICKS,
            Blocks.CINNABAR_BRICK_SLAB,
            Blocks.POLISHED_CINNABAR,
            Blocks.POLISHED_CINNABAR_SLAB,
            Blocks.POLISHED_CINNABAR_STAIRS,
            Blocks.CINNABAR_STAIRS,
            Blocks.CHISELED_CINNABAR,
            Blocks.CHISELED_SULFUR,
            Blocks.CLAY,
            Blocks.COAL_BLOCK,
            Blocks.CRIMSON_STEM,
            Blocks.STRIPPED_CRIMSON_STEM,
            Blocks.WARPED_STEM,
            Blocks.STRIPPED_WARPED_STEM,
            Blocks.COARSE_DIRT,
            Blocks.DEEPSLATE,
            Blocks.DIRT,
            Blocks.GRANITE,
            Blocks.GRANITE_SLAB,
            Blocks.POLISHED_GRANITE,
            Blocks.POLISHED_GRANITE_SLAB,
            Blocks.GRASS_BLOCK,
            Blocks.GRAVEL,
            Blocks.GLOWSTONE,
            Blocks.SHROOMLIGHT,
            Blocks.SEA_LANTERN,
            Blocks.LANTERN,
            Blocks.SOUL_LANTERN,
            Blocks.COPPER_LANTERN,
            Blocks.EXPOSED_COPPER_LANTERN,
            Blocks.WEATHERED_COPPER_LANTERN,
            Blocks.OXIDIZED_COPPER_LANTERN,
            Blocks.WAXED_COPPER_LANTERN,
            Blocks.WAXED_EXPOSED_COPPER_LANTERN,
            Blocks.WAXED_WEATHERED_COPPER_LANTERN,
            Blocks.WAXED_OXIDIZED_COPPER_LANTERN,
            Blocks.GLASS,
            Blocks.GLASS_PANE,
            Blocks.ICE,
            Blocks.BLUE_ICE,
            Blocks.BONE_BLOCK,
            Blocks.HAY_BLOCK,
            Blocks.AMETHYST_BLOCK,
            Blocks.END_ROD,
            Blocks.BOOKSHELF,
            Blocks.DRIED_KELP_BLOCK,
            Blocks.MUD,
            Blocks.PACKED_MUD,
            Blocks.MUD_BRICKS,
            Blocks.MUD_BRICK_SLAB,
            Blocks.MUD_BRICK_STAIRS,
            Blocks.RESIN_BRICKS,
            Blocks.CHISELED_RESIN_BRICKS,
            Blocks.RESIN_BRICK_SLAB,
            Blocks.RESIN_BRICK_STAIRS,
            Blocks.MYCELIUM,
            Blocks.OAK_PLANKS,
            Blocks.OAK_SLAB,
            Blocks.OAK_STAIRS,
            Blocks.ACACIA_PLANKS,
            Blocks.ACACIA_SLAB,
            Blocks.ACACIA_STAIRS,
            Blocks.BIRCH_PLANKS,
            Blocks.BIRCH_SLAB,
            Blocks.BIRCH_STAIRS,
            Blocks.CHERRY_PLANKS,
            Blocks.CHERRY_SLAB,
            Blocks.CHERRY_STAIRS,
            Blocks.DARK_OAK_PLANKS,
            Blocks.DARK_OAK_SLAB,
            Blocks.DARK_OAK_STAIRS,
            Blocks.JUNGLE_PLANKS,
            Blocks.JUNGLE_SLAB,
            Blocks.JUNGLE_STAIRS,
            Blocks.SPRUCE_PLANKS,
            Blocks.SPRUCE_SLAB,
            Blocks.SPRUCE_STAIRS,
            Blocks.MANGROVE_PLANKS,
            Blocks.MANGROVE_SLAB,
            Blocks.MANGROVE_STAIRS,
            Blocks.BAMBOO_PLANKS,
            Blocks.BAMBOO_SLAB,
            Blocks.BAMBOO_STAIRS,
            Blocks.BAMBOO_MOSAIC,
            Blocks.BAMBOO_MOSAIC_SLAB,
            Blocks.BAMBOO_MOSAIC_STAIRS,
            Blocks.PALE_OAK_PLANKS,
            Blocks.PALE_OAK_STAIRS,
            Blocks.POPLAR_PLANKS,
            Blocks.POPLAR_STAIRS,
            Blocks.CRIMSON_PLANKS,
            Blocks.CRIMSON_STAIRS,
            Blocks.WARPED_PLANKS,
            Blocks.WARPED_STAIRS,
            Blocks.OAK_LOG,
            Blocks.OAK_WOOD,
            Blocks.SPRUCE_LOG,
            Blocks.SPRUCE_WOOD,
            Blocks.BIRCH_LOG,
            Blocks.BIRCH_WOOD,
            Blocks.JUNGLE_LOG,
            Blocks.JUNGLE_WOOD,
            Blocks.ACACIA_LOG,
            Blocks.ACACIA_WOOD,
            Blocks.DARK_OAK_LOG,
            Blocks.DARK_OAK_WOOD,
            Blocks.MANGROVE_LOG,
            Blocks.MANGROVE_WOOD,
            Blocks.CHERRY_LOG,
            Blocks.CHERRY_WOOD,
            Blocks.PALE_OAK_LOG,
            Blocks.PALE_OAK_WOOD,
            Blocks.POPLAR_LOG,
            Blocks.POPLAR_WOOD,
            Blocks.BAMBOO_BLOCK,
            Blocks.STRIPPED_POPLAR_LOG,
            Blocks.STRIPPED_POPLAR_WOOD,
            Blocks.STRIPPED_OAK_LOG,
            Blocks.STRIPPED_OAK_WOOD,
            Blocks.STRIPPED_SPRUCE_LOG,
            Blocks.STRIPPED_SPRUCE_WOOD,
            Blocks.STRIPPED_BIRCH_LOG,
            Blocks.STRIPPED_BIRCH_WOOD,
            Blocks.STRIPPED_JUNGLE_LOG,
            Blocks.STRIPPED_JUNGLE_WOOD,
            Blocks.STRIPPED_ACACIA_LOG,
            Blocks.STRIPPED_ACACIA_WOOD,
            Blocks.STRIPPED_DARK_OAK_LOG,
            Blocks.STRIPPED_DARK_OAK_WOOD,
            Blocks.STRIPPED_MANGROVE_LOG,
            Blocks.STRIPPED_MANGROVE_WOOD,
            Blocks.STRIPPED_CHERRY_LOG,
            Blocks.STRIPPED_CHERRY_WOOD,
            Blocks.STRIPPED_PALE_OAK_LOG,
            Blocks.STRIPPED_PALE_OAK_WOOD,
            Blocks.PACKED_ICE,
            Blocks.PODZOL,
            Blocks.RAW_COPPER_BLOCK,
            Blocks.COPPER_BLOCK,
            Blocks.CUT_COPPER,
            Blocks.WAXED_CUT_COPPER,
            Blocks.WAXED_CUT_COPPER_SLAB,
            Blocks.WAXED_CUT_COPPER_STAIRS,
            Blocks.EXPOSED_CUT_COPPER,
            Blocks.WAXED_EXPOSED_CUT_COPPER,
            Blocks.WAXED_EXPOSED_CUT_COPPER_SLAB,
            Blocks.WAXED_EXPOSED_CUT_COPPER_STAIRS,
            Blocks.EXPOSED_CUT_COPPER_SLAB,
            Blocks.WEATHERED_CUT_COPPER,
            Blocks.WAXED_WEATHERED_CUT_COPPER,
            Blocks.WAXED_WEATHERED_CUT_COPPER_SLAB,
            Blocks.WAXED_WEATHERED_CUT_COPPER_STAIRS,
            Blocks.OXIDIZED_CUT_COPPER,
            Blocks.WAXED_OXIDIZED_CUT_COPPER,
            Blocks.WAXED_OXIDIZED_CUT_COPPER_SLAB,
            Blocks.WAXED_OXIDIZED_CUT_COPPER_STAIRS,
            Blocks.OXIDIZED_CUT_COPPER_SLAB,
            Blocks.OXIDIZED_CUT_COPPER_STAIRS,
            Blocks.WEATHERED_CUT_COPPER_SLAB,
            Blocks.WEATHERED_CUT_COPPER_STAIRS,
            Blocks.EXPOSED_CUT_COPPER_STAIRS,
            Blocks.CUT_COPPER_STAIRS,
            Blocks.CUT_COPPER_SLAB,
            Blocks.RAW_IRON_BLOCK,
            Blocks.IRON_BLOCK,
            Blocks.GOLD_BLOCK,
            Blocks.EMERALD_BLOCK,
            Blocks.RAW_GOLD_BLOCK,
            Blocks.SAND,
            Blocks.SANDSTONE,
            Blocks.SANDSTONE_STAIRS,
            Blocks.SOUL_SAND,
            Blocks.SOUL_SOIL,
            Blocks.SNOW_BLOCK,
            Blocks.STONE,
            Blocks.STONE_STAIRS,
            Blocks.SULFUR,
            Blocks.SULFUR_SLAB,
            Blocks.SULFUR_STAIRS,
            Blocks.SULFUR_BRICKS,
            Blocks.SULFUR_BRICK_SLAB,
            Blocks.SULFUR_BRICK_STAIRS,
            Blocks.POLISHED_SULFUR,
            Blocks.POLISHED_SULFUR_SLAB,
            Blocks.POLISHED_SULFUR_STAIRS,
            Blocks.TERRACOTTA,
            Blocks.TUFF,
            Blocks.TUFF_STAIRS,
        ];
        Require(
            expectedMotionBlocks.All(block =>
                block.DefaultState.Is(BlockTags.BlocksMotionInHeightmap) &&
                block.DefaultState.Is(BlockTags.BlocksMotionInHeightmapNoLeaves) &&
                block.DefaultState.Is(causesSuffocation)),
            "Built-in heightmap and suffocation tags must contain every supported block in the vanilla 26.3 block-motion tag closure.");
        Require(
            new[] { Blocks.AIR, Blocks.VOID_AIR, Blocks.WATER, Blocks.LAVA, Blocks.POWDER_SNOW }
                .All(block =>
                    !block.DefaultState.Is(BlockTags.BlocksMotionInHeightmap) &&
                    !block.DefaultState.Is(BlockTags.BlocksMotionInHeightmapNoLeaves) &&
                    !block.DefaultState.Is(causesSuffocation)),
            "Air, fluids and powder snow must remain outside the built-in block-motion tags.");
        Require(
            Blocks.BEDROCK.DefaultState.Is(BlockTags.Uncarvable) &&
            Blocks.REINFORCED_DEEPSLATE.DefaultState.Is(BlockTags.Uncarvable) &&
            !Blocks.AIR.DefaultState.Is(BlockTags.Uncarvable),
            "Bedrock and reinforced deepslate must be uncarvable while air remains outside the tag.");

        Require(
            !Blocks.AIR.DefaultState.Is(BlockTags.Leaves) &&
            !Blocks.STONE.DefaultState.Is(BlockTags.FallDamageResetting),
            "The leaves and fall-damage-resetting tags must stay empty while their vanilla block types are not implemented.");

        Block[] needsStoneTool =
        [
            Blocks.RAW_COPPER_BLOCK,
            Blocks.COPPER_BLOCK,
            Blocks.CUT_COPPER,
            Blocks.WAXED_CUT_COPPER,
            Blocks.WAXED_CUT_COPPER_SLAB,
            Blocks.WAXED_CUT_COPPER_STAIRS,
            Blocks.EXPOSED_CUT_COPPER,
            Blocks.WAXED_EXPOSED_CUT_COPPER,
            Blocks.WAXED_EXPOSED_CUT_COPPER_SLAB,
            Blocks.WAXED_EXPOSED_CUT_COPPER_STAIRS,
            Blocks.EXPOSED_CUT_COPPER_SLAB,
            Blocks.WEATHERED_CUT_COPPER,
            Blocks.WAXED_WEATHERED_CUT_COPPER,
            Blocks.WAXED_WEATHERED_CUT_COPPER_SLAB,
            Blocks.WAXED_WEATHERED_CUT_COPPER_STAIRS,
            Blocks.OXIDIZED_CUT_COPPER,
            Blocks.WAXED_OXIDIZED_CUT_COPPER,
            Blocks.WAXED_OXIDIZED_CUT_COPPER_SLAB,
            Blocks.WAXED_OXIDIZED_CUT_COPPER_STAIRS,
            Blocks.OXIDIZED_CUT_COPPER_SLAB,
            Blocks.OXIDIZED_CUT_COPPER_STAIRS,
            Blocks.WEATHERED_CUT_COPPER_SLAB,
            Blocks.WEATHERED_CUT_COPPER_STAIRS,
            Blocks.EXPOSED_CUT_COPPER_STAIRS,
            Blocks.CUT_COPPER_STAIRS,
            Blocks.CUT_COPPER_SLAB,
            Blocks.RAW_IRON_BLOCK,
            Blocks.IRON_BLOCK
        ];
        Block[] needsIronTool =
        [
            Blocks.GOLD_BLOCK,
            Blocks.EMERALD_BLOCK,
            Blocks.RAW_GOLD_BLOCK
        ];
        Block[] needsDiamondTool = [Blocks.OBSIDIAN, Blocks.CRYING_OBSIDIAN];
        Block[] allTierRestrictedBlocks = [.. needsStoneTool, .. needsIronTool, .. needsDiamondTool];
        Block[] ironOrBetter = [.. needsIronTool, .. needsDiamondTool];

        Require(
            needsStoneTool.All(block => block.DefaultState.Is(BlockTags.NeedsStoneTool)) &&
            needsStoneTool.All(block => block.DefaultState.Is(BlockTags.IncorrectForWoodenTool)) &&
            needsStoneTool.All(block => block.DefaultState.Is(BlockTags.IncorrectForGoldTool)) &&
            !needsStoneTool.Any(block => block.DefaultState.Is(BlockTags.IncorrectForStoneTool)),
            "Stone-tier blocks must use needs_stone_tool and be incorrect for wooden/gold tools only.");

        Require(
            needsIronTool.All(block => block.DefaultState.Is(BlockTags.NeedsIronTool)) &&
            needsIronTool.All(block => block.DefaultState.Is(BlockTags.IncorrectForWoodenTool)) &&
            needsIronTool.All(block => block.DefaultState.Is(BlockTags.IncorrectForGoldTool)) &&
            needsIronTool.All(block => block.DefaultState.Is(BlockTags.IncorrectForStoneTool)) &&
            needsIronTool.All(block => block.DefaultState.Is(BlockTags.IncorrectForCopperTool)) &&
            !needsIronTool.Any(block => block.DefaultState.Is(BlockTags.IncorrectForIronTool)),
            "Iron-tier blocks must be incorrect for copper, stone, gold and wooden tools, but correct for iron tools.");

        Require(
            needsDiamondTool.All(block => block.DefaultState.Is(BlockTags.NeedsDiamondTool)) &&
            needsDiamondTool.All(block => block.DefaultState.Is(BlockTags.IncorrectForWoodenTool)) &&
            needsDiamondTool.All(block => block.DefaultState.Is(BlockTags.IncorrectForGoldTool)) &&
            needsDiamondTool.All(block => block.DefaultState.Is(BlockTags.IncorrectForStoneTool)) &&
            needsDiamondTool.All(block => block.DefaultState.Is(BlockTags.IncorrectForCopperTool)) &&
            needsDiamondTool.All(block => block.DefaultState.Is(BlockTags.IncorrectForIronTool)),
            "Diamond-tier blocks must remain incorrect for every lower supported tool tier.");

        Require(
            allTierRestrictedBlocks.All(block => block.DefaultState.Is(BlockTags.IncorrectForWoodenTool)) &&
            allTierRestrictedBlocks.All(block => block.DefaultState.Is(BlockTags.IncorrectForGoldTool)) &&
            ironOrBetter.All(block => block.DefaultState.Is(BlockTags.IncorrectForStoneTool)) &&
            ironOrBetter.All(block => block.DefaultState.Is(BlockTags.IncorrectForCopperTool)) &&
            needsDiamondTool.All(block => block.DefaultState.Is(BlockTags.IncorrectForIronTool)) &&
            !new[] { Blocks.STONE, Blocks.GRANITE, Blocks.OBSIDIAN }
                .Where(block => !ReferenceEquals(block, Blocks.OBSIDIAN))
                .Any(block => block.DefaultState.Is(BlockTags.NeedsStoneTool) ||
                              block.DefaultState.Is(BlockTags.NeedsIronTool) ||
                              block.DefaultState.Is(BlockTags.NeedsDiamondTool)),
            "Tool-tier incorrect_for_* tags must match the source data tag closure for supported Asteria blocks.");

        Require(
            new[] { Blocks.STONE, Blocks.GRANITE, Blocks.OBSIDIAN }
                .Where(block => !ReferenceEquals(block, Blocks.OBSIDIAN))
                .All(block => !block.DefaultState.Is(BlockTags.NeedsStoneTool) &&
                              !block.DefaultState.Is(BlockTags.NeedsIronTool) &&
                              !block.DefaultState.Is(BlockTags.NeedsDiamondTool)),
            "Ordinary stone blocks must not inherit a minimum tool tier.");

        Require(
            !allTierRestrictedBlocks.Any(block => block.DefaultState.Is(BlockTags.IncorrectForDiamondTool) ||
                                                    block.DefaultState.Is(BlockTags.IncorrectForNetheriteTool)),
            "Diamond and netherite incorrect-tool tags must remain empty in vanilla 26.3.");

        TagKey<Block> markerTag = TagKey<Block>.Create(
            BuiltInRegistries.Block.Key,
            ResourceLocation.Parse("asteria:test_tag_membership"));
        var definitions = new[]
        {
            new KeyValuePair<TagKey<Block>, IEnumerable<Holder<Block>>>(
                BlockTags.BlocksMotionInHeightmap,
                Array.Empty<Holder<Block>>()),
            new KeyValuePair<TagKey<Block>, IEnumerable<Holder<Block>>>(
                BlockTags.BlocksMotionInHeightmapNoLeaves,
                Array.Empty<Holder<Block>>()),
            new KeyValuePair<TagKey<Block>, IEnumerable<Holder<Block>>>(
                BlockTags.Leaves,
                Array.Empty<Holder<Block>>()),
            new KeyValuePair<TagKey<Block>, IEnumerable<Holder<Block>>>(
                BlockTags.FallDamageResetting,
                Array.Empty<Holder<Block>>()),
            new KeyValuePair<TagKey<Block>, IEnumerable<Holder<Block>>>(
                causesSuffocation,
                Array.Empty<Holder<Block>>()),
            new KeyValuePair<TagKey<Block>, IEnumerable<Holder<Block>>>(
                markerTag,
                new Holder<Block>[] { airHolder })
        };

        PendingTagReload<Block> pending = BuiltInRegistries.Block.PrepareTagReload(definitions);
        Require(pending.Size == definitions.Length, "Pending tag reload must retain each block tag.");
        Require(
            !airHolder.Is(markerTag),
            "Holder tag membership must not change before a pending reload is applied.");

        pending.Apply();

        Require(
            airHolder.Is(markerTag) && Blocks.AIR.DefaultState.Is(markerTag),
            "Applying a tag reload must expose membership through both block holders and block states.");

        int predicateCalls = 0;
        Require(
            Blocks.AIR.DefaultState.Is(markerTag, state => ReferenceEquals(state, Blocks.AIR.DefaultState)),
            "BlockState.Is(tag, predicate) must evaluate the predicate for a matching tag member.");
        Require(
            !Blocks.AIR.DefaultState.Is(markerTag, _ => false),
            "BlockState.Is(tag, predicate) must return false when a matching member fails the predicate.");
        Require(
            !Blocks.STONE.DefaultState.Is(markerTag, _ =>
            {
                predicateCalls++;
                return true;
            }) && predicateCalls == 0,
            "BlockState.Is(tag, predicate) must short-circuit without evaluating the predicate for a non-member.");
        Require(
            !Blocks.AIR.DefaultState.Is(BlockTags.BlocksMotionInHeightmap) &&
            !Blocks.AIR.DefaultState.Is(BlockTags.BlocksMotionInHeightmapNoLeaves) &&
            !Blocks.AIR.DefaultState.Is(BlockTags.Leaves) &&
            !Blocks.STONE.DefaultState.Is(BlockTags.FallDamageResetting),
            "Empty heightmap, leaves and fall-damage reset tags must remain empty rather than inventing built-in membership.");

        var fallDamageContext = new ClipContext(
            new Vec3(0.5, 0.5, 0.5),
            new Vec3(1.5, 0.5, 0.5),
            ClipContext.Block.FallDamageResetting,
            ClipContext.Fluid.None);
        Require(
            fallDamageContext.GetBlockShape(
                Blocks.STONE.DefaultState,
                EmptyBlockGetter.Instance,
                BlockPos.Zero).IsEmpty(),
            "Fall-damage-resetting clipping must ignore blocks outside its tag when no entity context is supplied.");

        Holder<Block>.Reference stoneHolder = Blocks.STONE.BuiltInRegistryHolder ??
            throw new InvalidOperationException("The built-in stone block must own an intrusive registry holder.");
        var fallDamageDefinitions = new[]
        {
            new KeyValuePair<TagKey<Block>, IEnumerable<Holder<Block>>>(
                BlockTags.FallDamageResetting,
                new Holder<Block>[] { stoneHolder }),
            new KeyValuePair<TagKey<Block>, IEnumerable<Holder<Block>>>(
                causesSuffocation,
                Array.Empty<Holder<Block>>())
        };
        BuiltInRegistries.Block.PrepareTagReload(fallDamageDefinitions).Apply();

        Require(
            Shapes.Equal(
                Shapes.Block(),
                fallDamageContext.GetBlockShape(
                    Blocks.STONE.DefaultState,
                    EmptyBlockGetter.Instance,
                    BlockPos.Zero)),
            "Fall-damage-resetting clipping must use a full block shape for tagged blocks.");

        BuiltInRegistries.Block.PrepareTagReload(definitions).Apply();
        BuiltInBlockTags.BindSupportedValues();
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
