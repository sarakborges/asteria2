using Asteria.Content.Registries;

using BuiltInBlocks = Asteria.Content.Blocks.Blocks;

namespace Asteria.Content.Blocks;

/// <summary>
/// Binds the Minecraft 26.3 block-tag closure projected onto block types currently
/// registered by Asteria. Unsupported vanilla block entries are intentionally absent
/// until their block definitions are implemented.
/// </summary>
public static class BuiltInBlockTags
{
    public static void BindSupportedValues()
    {
        Holder<Block>[] motionWithoutLeaves =
        [
            GetHolder(BuiltInBlocks.CHISELED_TUFF),
            GetHolder(BuiltInBlocks.CHISELED_TUFF_BRICKS),
            GetHolder(BuiltInBlocks.POLISHED_TUFF),
            GetHolder(BuiltInBlocks.POLISHED_TUFF_STAIRS),
            GetHolder(BuiltInBlocks.TUFF_BRICKS),
            GetHolder(BuiltInBlocks.TUFF_BRICK_STAIRS),
            GetHolder(BuiltInBlocks.TUFF_SLAB),
            GetHolder(BuiltInBlocks.TUFF_BRICK_SLAB),
            GetHolder(BuiltInBlocks.POLISHED_TUFF_SLAB),
            GetHolder(BuiltInBlocks.COBBLED_DEEPSLATE_SLAB),
            GetHolder(BuiltInBlocks.DEEPSLATE_BRICK_SLAB),
            GetHolder(BuiltInBlocks.DEEPSLATE_TILE_SLAB),
            GetHolder(BuiltInBlocks.POLISHED_DEEPSLATE_SLAB),
            GetHolder(BuiltInBlocks.BRICK_SLAB),
            GetHolder(BuiltInBlocks.STONE_SLAB),
            GetHolder(BuiltInBlocks.SMOOTH_STONE_SLAB),
            GetHolder(BuiltInBlocks.SANDSTONE_SLAB),
            GetHolder(BuiltInBlocks.CUT_SANDSTONE_SLAB),
            GetHolder(BuiltInBlocks.SMOOTH_SANDSTONE_SLAB),
            GetHolder(BuiltInBlocks.DIORITE_SLAB),
            GetHolder(BuiltInBlocks.POLISHED_ANDESITE_SLAB),
            GetHolder(BuiltInBlocks.POLISHED_DIORITE_SLAB),
            GetHolder(BuiltInBlocks.BLACKSTONE_SLAB),
            GetHolder(BuiltInBlocks.POLISHED_BLACKSTONE_SLAB),
            GetHolder(BuiltInBlocks.COBBLESTONE_SLAB),
            GetHolder(BuiltInBlocks.MOSSY_COBBLESTONE_SLAB),
            GetHolder(BuiltInBlocks.STONE_BRICK_SLAB),
            GetHolder(BuiltInBlocks.MOSSY_STONE_BRICK_SLAB),
            GetHolder(BuiltInBlocks.ANDESITE_SLAB),
            GetHolder(BuiltInBlocks.ANDESITE),
            GetHolder(BuiltInBlocks.ANDESITE_STAIRS),
            GetHolder(BuiltInBlocks.DIORITE),
            GetHolder(BuiltInBlocks.DIORITE_STAIRS),
            GetHolder(BuiltInBlocks.POLISHED_ANDESITE),
            GetHolder(BuiltInBlocks.POLISHED_DIORITE),
            GetHolder(BuiltInBlocks.POLISHED_DIORITE_STAIRS),
            GetHolder(BuiltInBlocks.BASALT),
            GetHolder(BuiltInBlocks.POLISHED_BASALT),
            GetHolder(BuiltInBlocks.SMOOTH_BASALT),
            GetHolder(BuiltInBlocks.BLACKSTONE),
            GetHolder(BuiltInBlocks.BLACKSTONE_STAIRS),
            GetHolder(BuiltInBlocks.GILDED_BLACKSTONE),
            GetHolder(BuiltInBlocks.POLISHED_BLACKSTONE),
            GetHolder(BuiltInBlocks.POLISHED_BLACKSTONE_STAIRS),
            GetHolder(BuiltInBlocks.CHISELED_POLISHED_BLACKSTONE),
            GetHolder(BuiltInBlocks.POLISHED_BLACKSTONE_BRICKS),
            GetHolder(BuiltInBlocks.POLISHED_BLACKSTONE_BRICK_STAIRS),
            GetHolder(BuiltInBlocks.CRACKED_POLISHED_BLACKSTONE_BRICKS),
            GetHolder(BuiltInBlocks.COBBLESTONE),
            GetHolder(BuiltInBlocks.COBBLESTONE_STAIRS),
            GetHolder(BuiltInBlocks.MOSSY_COBBLESTONE),
            GetHolder(BuiltInBlocks.MOSSY_COBBLESTONE_STAIRS),
            GetHolder(BuiltInBlocks.STONE_BRICKS),
            GetHolder(BuiltInBlocks.STONE_BRICK_STAIRS),
            GetHolder(BuiltInBlocks.CRACKED_STONE_BRICKS),
            GetHolder(BuiltInBlocks.CHISELED_STONE_BRICKS),
            GetHolder(BuiltInBlocks.MOSSY_STONE_BRICKS),
            GetHolder(BuiltInBlocks.MOSSY_STONE_BRICK_STAIRS),
            GetHolder(BuiltInBlocks.GRANITE_STAIRS),
            GetHolder(BuiltInBlocks.POLISHED_ANDESITE_STAIRS),
            GetHolder(BuiltInBlocks.POLISHED_GRANITE_STAIRS),
            GetHolder(BuiltInBlocks.DRIPSTONE_BLOCK),
            GetHolder(BuiltInBlocks.OBSIDIAN),
            GetHolder(BuiltInBlocks.CRYING_OBSIDIAN),
            GetHolder(BuiltInBlocks.END_STONE),
            GetHolder(BuiltInBlocks.END_STONE_BRICKS),
            GetHolder(BuiltInBlocks.END_STONE_BRICK_STAIRS),
            GetHolder(BuiltInBlocks.END_STONE_BRICK_SLAB),
            GetHolder(BuiltInBlocks.QUARTZ_BLOCK),
            GetHolder(BuiltInBlocks.QUARTZ_STAIRS),
            GetHolder(BuiltInBlocks.CHISELED_QUARTZ_BLOCK),
            GetHolder(BuiltInBlocks.QUARTZ_BRICKS),
            GetHolder(BuiltInBlocks.SMOOTH_QUARTZ),
            GetHolder(BuiltInBlocks.SMOOTH_QUARTZ_STAIRS),
            GetHolder(BuiltInBlocks.QUARTZ_PILLAR),
            GetHolder(BuiltInBlocks.PURPUR_BLOCK),
            GetHolder(BuiltInBlocks.PURPUR_STAIRS),
            GetHolder(BuiltInBlocks.PURPUR_PILLAR),
            GetHolder(BuiltInBlocks.PURPUR_SLAB),
            GetHolder(BuiltInBlocks.PRISMARINE),
            GetHolder(BuiltInBlocks.PRISMARINE_STAIRS),
            GetHolder(BuiltInBlocks.DARK_PRISMARINE),
            GetHolder(BuiltInBlocks.DARK_PRISMARINE_STAIRS),
            GetHolder(BuiltInBlocks.PRISMARINE_BRICKS),
            GetHolder(BuiltInBlocks.PRISMARINE_BRICK_STAIRS),
            GetHolder(BuiltInBlocks.PRISMARINE_SLAB),
            GetHolder(BuiltInBlocks.DARK_PRISMARINE_SLAB),
            GetHolder(BuiltInBlocks.PRISMARINE_BRICK_SLAB),
            GetHolder(BuiltInBlocks.QUARTZ_SLAB),
            GetHolder(BuiltInBlocks.SMOOTH_QUARTZ_SLAB),
            GetHolder(BuiltInBlocks.POLISHED_BLACKSTONE_BRICK_SLAB),
            GetHolder(BuiltInBlocks.NETHERRACK),
            GetHolder(BuiltInBlocks.NETHER_BRICKS),
            GetHolder(BuiltInBlocks.NETHER_BRICK_SLAB),
            GetHolder(BuiltInBlocks.NETHER_BRICK_STAIRS),
            GetHolder(BuiltInBlocks.CRACKED_NETHER_BRICKS),
            GetHolder(BuiltInBlocks.CHISELED_NETHER_BRICKS),
            GetHolder(BuiltInBlocks.RED_NETHER_BRICKS),
            GetHolder(BuiltInBlocks.RED_NETHER_BRICK_STAIRS),
            GetHolder(BuiltInBlocks.RED_NETHER_BRICK_SLAB),
            GetHolder(BuiltInBlocks.BRICKS),
            GetHolder(BuiltInBlocks.BRICK_STAIRS),
            GetHolder(BuiltInBlocks.SMOOTH_STONE),
            GetHolder(BuiltInBlocks.MOSS_BLOCK),
            GetHolder(BuiltInBlocks.CHISELED_SANDSTONE),
            GetHolder(BuiltInBlocks.CUT_SANDSTONE),
            GetHolder(BuiltInBlocks.SMOOTH_SANDSTONE),
            GetHolder(BuiltInBlocks.SMOOTH_SANDSTONE_STAIRS),
            GetHolder(BuiltInBlocks.COBBLED_DEEPSLATE),
            GetHolder(BuiltInBlocks.COBBLED_DEEPSLATE_STAIRS),
            GetHolder(BuiltInBlocks.CHISELED_DEEPSLATE),
            GetHolder(BuiltInBlocks.DEEPSLATE_BRICKS),
            GetHolder(BuiltInBlocks.DEEPSLATE_BRICK_STAIRS),
            GetHolder(BuiltInBlocks.CRACKED_DEEPSLATE_BRICKS),
            GetHolder(BuiltInBlocks.DEEPSLATE_TILES),
            GetHolder(BuiltInBlocks.DEEPSLATE_TILE_STAIRS),
            GetHolder(BuiltInBlocks.CRACKED_DEEPSLATE_TILES),
            GetHolder(BuiltInBlocks.POLISHED_DEEPSLATE),
            GetHolder(BuiltInBlocks.POLISHED_DEEPSLATE_STAIRS),
            GetHolder(BuiltInBlocks.BEDROCK),
            GetHolder(BuiltInBlocks.REINFORCED_DEEPSLATE),
            GetHolder(BuiltInBlocks.CALCITE),
            GetHolder(BuiltInBlocks.CINNABAR),
            GetHolder(BuiltInBlocks.CINNABAR_SLAB),
            GetHolder(BuiltInBlocks.POLISHED_CINNABAR),
            GetHolder(BuiltInBlocks.POLISHED_CINNABAR_SLAB),
            GetHolder(BuiltInBlocks.POLISHED_CINNABAR_STAIRS),
            GetHolder(BuiltInBlocks.CINNABAR_STAIRS),
            GetHolder(BuiltInBlocks.CINNABAR_BRICK_STAIRS),
            GetHolder(BuiltInBlocks.CINNABAR_BRICKS),
            GetHolder(BuiltInBlocks.CINNABAR_BRICK_SLAB),
            GetHolder(BuiltInBlocks.CHISELED_CINNABAR),
            GetHolder(BuiltInBlocks.CHISELED_SULFUR),
            GetHolder(BuiltInBlocks.CLAY),
            GetHolder(BuiltInBlocks.COAL_BLOCK),
            GetHolder(BuiltInBlocks.CRIMSON_STEM),
            GetHolder(BuiltInBlocks.STRIPPED_CRIMSON_STEM),
            GetHolder(BuiltInBlocks.WARPED_STEM),
            GetHolder(BuiltInBlocks.STRIPPED_WARPED_STEM),
            GetHolder(BuiltInBlocks.COARSE_DIRT),
            GetHolder(BuiltInBlocks.DEEPSLATE),
            GetHolder(BuiltInBlocks.DIRT),
            GetHolder(BuiltInBlocks.GRANITE),
            GetHolder(BuiltInBlocks.GRANITE_SLAB),
            GetHolder(BuiltInBlocks.POLISHED_GRANITE),
            GetHolder(BuiltInBlocks.POLISHED_GRANITE_SLAB),
            GetHolder(BuiltInBlocks.GRASS_BLOCK),
            GetHolder(BuiltInBlocks.GRAVEL),
            GetHolder(BuiltInBlocks.GLOWSTONE),
            GetHolder(BuiltInBlocks.SHROOMLIGHT),
            GetHolder(BuiltInBlocks.SEA_LANTERN),
            GetHolder(BuiltInBlocks.LANTERN),
            GetHolder(BuiltInBlocks.SOUL_LANTERN),
            GetHolder(BuiltInBlocks.COPPER_LANTERN),
            GetHolder(BuiltInBlocks.EXPOSED_COPPER_LANTERN),
            GetHolder(BuiltInBlocks.WEATHERED_COPPER_LANTERN),
            GetHolder(BuiltInBlocks.OXIDIZED_COPPER_LANTERN),
            GetHolder(BuiltInBlocks.WAXED_COPPER_LANTERN),
            GetHolder(BuiltInBlocks.WAXED_EXPOSED_COPPER_LANTERN),
            GetHolder(BuiltInBlocks.WAXED_WEATHERED_COPPER_LANTERN),
            GetHolder(BuiltInBlocks.WAXED_OXIDIZED_COPPER_LANTERN),
            GetHolder(BuiltInBlocks.GLASS),
            GetHolder(BuiltInBlocks.GLASS_PANE),
            GetHolder(BuiltInBlocks.ICE),
            GetHolder(BuiltInBlocks.BLUE_ICE),
            GetHolder(BuiltInBlocks.BONE_BLOCK),
            GetHolder(BuiltInBlocks.HAY_BLOCK),
            GetHolder(BuiltInBlocks.AMETHYST_BLOCK),
            GetHolder(BuiltInBlocks.END_ROD),
            GetHolder(BuiltInBlocks.BOOKSHELF),
            GetHolder(BuiltInBlocks.DRIED_KELP_BLOCK),
            GetHolder(BuiltInBlocks.MUD),
            GetHolder(BuiltInBlocks.PACKED_MUD),
            GetHolder(BuiltInBlocks.MUD_BRICKS),
            GetHolder(BuiltInBlocks.MUD_BRICK_SLAB),
            GetHolder(BuiltInBlocks.MUD_BRICK_STAIRS),
            GetHolder(BuiltInBlocks.RESIN_BRICKS),
            GetHolder(BuiltInBlocks.CHISELED_RESIN_BRICKS),
            GetHolder(BuiltInBlocks.RESIN_BRICK_SLAB),
            GetHolder(BuiltInBlocks.RESIN_BRICK_STAIRS),
            GetHolder(BuiltInBlocks.MYCELIUM),
            GetHolder(BuiltInBlocks.OAK_PLANKS),
            GetHolder(BuiltInBlocks.OAK_SLAB),
            GetHolder(BuiltInBlocks.OAK_STAIRS),
            GetHolder(BuiltInBlocks.ACACIA_PLANKS),
            GetHolder(BuiltInBlocks.ACACIA_SLAB),
            GetHolder(BuiltInBlocks.ACACIA_STAIRS),
            GetHolder(BuiltInBlocks.BIRCH_PLANKS),
            GetHolder(BuiltInBlocks.BIRCH_SLAB),
            GetHolder(BuiltInBlocks.BIRCH_STAIRS),
            GetHolder(BuiltInBlocks.CHERRY_PLANKS),
            GetHolder(BuiltInBlocks.CHERRY_SLAB),
            GetHolder(BuiltInBlocks.CHERRY_STAIRS),
            GetHolder(BuiltInBlocks.DARK_OAK_PLANKS),
            GetHolder(BuiltInBlocks.DARK_OAK_SLAB),
            GetHolder(BuiltInBlocks.DARK_OAK_STAIRS),
            GetHolder(BuiltInBlocks.JUNGLE_PLANKS),
            GetHolder(BuiltInBlocks.JUNGLE_SLAB),
            GetHolder(BuiltInBlocks.JUNGLE_STAIRS),
            GetHolder(BuiltInBlocks.SPRUCE_PLANKS),
            GetHolder(BuiltInBlocks.SPRUCE_SLAB),
            GetHolder(BuiltInBlocks.SPRUCE_STAIRS),
            GetHolder(BuiltInBlocks.MANGROVE_PLANKS),
            GetHolder(BuiltInBlocks.MANGROVE_SLAB),
            GetHolder(BuiltInBlocks.MANGROVE_STAIRS),
            GetHolder(BuiltInBlocks.BAMBOO_PLANKS),
            GetHolder(BuiltInBlocks.BAMBOO_SLAB),
            GetHolder(BuiltInBlocks.BAMBOO_STAIRS),
            GetHolder(BuiltInBlocks.BAMBOO_MOSAIC),
            GetHolder(BuiltInBlocks.BAMBOO_MOSAIC_SLAB),
            GetHolder(BuiltInBlocks.BAMBOO_MOSAIC_STAIRS),
            GetHolder(BuiltInBlocks.PALE_OAK_PLANKS),
            GetHolder(BuiltInBlocks.PALE_OAK_STAIRS),
            GetHolder(BuiltInBlocks.POPLAR_PLANKS),
            GetHolder(BuiltInBlocks.POPLAR_STAIRS),
            GetHolder(BuiltInBlocks.CRIMSON_PLANKS),
            GetHolder(BuiltInBlocks.CRIMSON_STAIRS),
            GetHolder(BuiltInBlocks.WARPED_PLANKS),
            GetHolder(BuiltInBlocks.WARPED_STAIRS),
            GetHolder(BuiltInBlocks.OAK_LOG),
            GetHolder(BuiltInBlocks.OAK_WOOD),
            GetHolder(BuiltInBlocks.SPRUCE_LOG),
            GetHolder(BuiltInBlocks.SPRUCE_WOOD),
            GetHolder(BuiltInBlocks.BIRCH_LOG),
            GetHolder(BuiltInBlocks.BIRCH_WOOD),
            GetHolder(BuiltInBlocks.JUNGLE_LOG),
            GetHolder(BuiltInBlocks.JUNGLE_WOOD),
            GetHolder(BuiltInBlocks.ACACIA_LOG),
            GetHolder(BuiltInBlocks.ACACIA_WOOD),
            GetHolder(BuiltInBlocks.DARK_OAK_LOG),
            GetHolder(BuiltInBlocks.DARK_OAK_WOOD),
            GetHolder(BuiltInBlocks.MANGROVE_LOG),
            GetHolder(BuiltInBlocks.MANGROVE_WOOD),
            GetHolder(BuiltInBlocks.CHERRY_LOG),
            GetHolder(BuiltInBlocks.CHERRY_WOOD),
            GetHolder(BuiltInBlocks.PALE_OAK_LOG),
            GetHolder(BuiltInBlocks.PALE_OAK_WOOD),
            GetHolder(BuiltInBlocks.POPLAR_LOG),
            GetHolder(BuiltInBlocks.POPLAR_WOOD),
            GetHolder(BuiltInBlocks.BAMBOO_BLOCK),
            GetHolder(BuiltInBlocks.STRIPPED_POPLAR_LOG),
            GetHolder(BuiltInBlocks.STRIPPED_POPLAR_WOOD),
            GetHolder(BuiltInBlocks.STRIPPED_OAK_LOG),
            GetHolder(BuiltInBlocks.STRIPPED_OAK_WOOD),
            GetHolder(BuiltInBlocks.STRIPPED_SPRUCE_LOG),
            GetHolder(BuiltInBlocks.STRIPPED_SPRUCE_WOOD),
            GetHolder(BuiltInBlocks.STRIPPED_BIRCH_LOG),
            GetHolder(BuiltInBlocks.STRIPPED_BIRCH_WOOD),
            GetHolder(BuiltInBlocks.STRIPPED_JUNGLE_LOG),
            GetHolder(BuiltInBlocks.STRIPPED_JUNGLE_WOOD),
            GetHolder(BuiltInBlocks.STRIPPED_ACACIA_LOG),
            GetHolder(BuiltInBlocks.STRIPPED_ACACIA_WOOD),
            GetHolder(BuiltInBlocks.STRIPPED_DARK_OAK_LOG),
            GetHolder(BuiltInBlocks.STRIPPED_DARK_OAK_WOOD),
            GetHolder(BuiltInBlocks.STRIPPED_MANGROVE_LOG),
            GetHolder(BuiltInBlocks.STRIPPED_MANGROVE_WOOD),
            GetHolder(BuiltInBlocks.STRIPPED_CHERRY_LOG),
            GetHolder(BuiltInBlocks.STRIPPED_CHERRY_WOOD),
            GetHolder(BuiltInBlocks.STRIPPED_PALE_OAK_LOG),
            GetHolder(BuiltInBlocks.STRIPPED_PALE_OAK_WOOD),
            GetHolder(BuiltInBlocks.PACKED_ICE),
            GetHolder(BuiltInBlocks.PODZOL),
            GetHolder(BuiltInBlocks.RAW_COPPER_BLOCK),
            GetHolder(BuiltInBlocks.COPPER_BLOCK),
            GetHolder(BuiltInBlocks.CUT_COPPER),
            GetHolder(BuiltInBlocks.WAXED_CUT_COPPER),
            GetHolder(BuiltInBlocks.WAXED_CUT_COPPER_SLAB),
            GetHolder(BuiltInBlocks.WAXED_CUT_COPPER_STAIRS),
            GetHolder(BuiltInBlocks.EXPOSED_CUT_COPPER),
            GetHolder(BuiltInBlocks.WAXED_EXPOSED_CUT_COPPER),
            GetHolder(BuiltInBlocks.WAXED_EXPOSED_CUT_COPPER_SLAB),
            GetHolder(BuiltInBlocks.WAXED_EXPOSED_CUT_COPPER_STAIRS),
            GetHolder(BuiltInBlocks.EXPOSED_CUT_COPPER_SLAB),
            GetHolder(BuiltInBlocks.WEATHERED_CUT_COPPER),
            GetHolder(BuiltInBlocks.WAXED_WEATHERED_CUT_COPPER),
            GetHolder(BuiltInBlocks.WAXED_WEATHERED_CUT_COPPER_SLAB),
            GetHolder(BuiltInBlocks.WAXED_WEATHERED_CUT_COPPER_STAIRS),
            GetHolder(BuiltInBlocks.OXIDIZED_CUT_COPPER),
            GetHolder(BuiltInBlocks.WAXED_OXIDIZED_CUT_COPPER),
            GetHolder(BuiltInBlocks.WAXED_OXIDIZED_CUT_COPPER_SLAB),
            GetHolder(BuiltInBlocks.WAXED_OXIDIZED_CUT_COPPER_STAIRS),
            GetHolder(BuiltInBlocks.OXIDIZED_CUT_COPPER_SLAB),
            GetHolder(BuiltInBlocks.OXIDIZED_CUT_COPPER_STAIRS),
            GetHolder(BuiltInBlocks.WEATHERED_CUT_COPPER_SLAB),
            GetHolder(BuiltInBlocks.WEATHERED_CUT_COPPER_STAIRS),
            GetHolder(BuiltInBlocks.EXPOSED_CUT_COPPER_STAIRS),
            GetHolder(BuiltInBlocks.CUT_COPPER_STAIRS),
            GetHolder(BuiltInBlocks.CUT_COPPER_SLAB),
            GetHolder(BuiltInBlocks.RAW_IRON_BLOCK),
            GetHolder(BuiltInBlocks.IRON_BLOCK),
            GetHolder(BuiltInBlocks.GOLD_BLOCK),
            GetHolder(BuiltInBlocks.EMERALD_BLOCK),
            GetHolder(BuiltInBlocks.RAW_GOLD_BLOCK),
            GetHolder(BuiltInBlocks.SAND),
            GetHolder(BuiltInBlocks.SANDSTONE),
            GetHolder(BuiltInBlocks.SANDSTONE_STAIRS),
            GetHolder(BuiltInBlocks.SOUL_SAND),
            GetHolder(BuiltInBlocks.SOUL_SOIL),
            GetHolder(BuiltInBlocks.SNOW_BLOCK),
            GetHolder(BuiltInBlocks.SNOW),
            GetHolder(BuiltInBlocks.STONE),
            GetHolder(BuiltInBlocks.STONE_STAIRS),
            GetHolder(BuiltInBlocks.SULFUR),
            GetHolder(BuiltInBlocks.SULFUR_SLAB),
            GetHolder(BuiltInBlocks.SULFUR_STAIRS),
            GetHolder(BuiltInBlocks.SULFUR_BRICKS),
            GetHolder(BuiltInBlocks.SULFUR_BRICK_SLAB),
            GetHolder(BuiltInBlocks.SULFUR_BRICK_STAIRS),
            GetHolder(BuiltInBlocks.POLISHED_SULFUR),
            GetHolder(BuiltInBlocks.POLISHED_SULFUR_SLAB),
            GetHolder(BuiltInBlocks.POLISHED_SULFUR_STAIRS),
            GetHolder(BuiltInBlocks.TERRACOTTA),
            GetHolder(BuiltInBlocks.TUFF),
            GetHolder(BuiltInBlocks.TUFF_STAIRS),
        ];

        Holder<Block>[] fences =
        [
            GetHolder(BuiltInBlocks.NETHER_BRICK_FENCE)
        ];

        Holder<Block>[] walls =
        [
            GetHolder(BuiltInBlocks.COBBLESTONE_WALL),
            GetHolder(BuiltInBlocks.MOSSY_COBBLESTONE_WALL),
            GetHolder(BuiltInBlocks.BRICK_WALL),
            GetHolder(BuiltInBlocks.PRISMARINE_WALL),
            GetHolder(BuiltInBlocks.MOSSY_STONE_BRICK_WALL),
            GetHolder(BuiltInBlocks.GRANITE_WALL),
            GetHolder(BuiltInBlocks.STONE_BRICK_WALL),
            GetHolder(BuiltInBlocks.NETHER_BRICK_WALL),
            GetHolder(BuiltInBlocks.ANDESITE_WALL),
            GetHolder(BuiltInBlocks.RED_NETHER_BRICK_WALL),
            GetHolder(BuiltInBlocks.SANDSTONE_WALL),
            GetHolder(BuiltInBlocks.END_STONE_BRICK_WALL),
            GetHolder(BuiltInBlocks.DIORITE_WALL),
            GetHolder(BuiltInBlocks.BLACKSTONE_WALL),
            GetHolder(BuiltInBlocks.POLISHED_BLACKSTONE_BRICK_WALL),
            GetHolder(BuiltInBlocks.POLISHED_BLACKSTONE_WALL),
            GetHolder(BuiltInBlocks.TUFF_WALL),
            GetHolder(BuiltInBlocks.POLISHED_TUFF_WALL),
            GetHolder(BuiltInBlocks.TUFF_BRICK_WALL),
            GetHolder(BuiltInBlocks.SULFUR_WALL),
            GetHolder(BuiltInBlocks.CINNABAR_WALL),
            GetHolder(BuiltInBlocks.COBBLED_DEEPSLATE_WALL),
            GetHolder(BuiltInBlocks.POLISHED_DEEPSLATE_WALL),
            GetHolder(BuiltInBlocks.DEEPSLATE_TILE_WALL),
            GetHolder(BuiltInBlocks.DEEPSLATE_BRICK_WALL),
            GetHolder(BuiltInBlocks.RESIN_BRICK_WALL),
            GetHolder(BuiltInBlocks.MUD_BRICK_WALL),
            GetHolder(BuiltInBlocks.POLISHED_SULFUR_WALL),
            GetHolder(BuiltInBlocks.SULFUR_BRICK_WALL),
            GetHolder(BuiltInBlocks.POLISHED_CINNABAR_WALL),
            GetHolder(BuiltInBlocks.CINNABAR_BRICK_WALL)
        ];

        Holder<Block>[] bars =
        [
            GetHolder(BuiltInBlocks.IRON_BARS),
            GetHolder(BuiltInBlocks.COPPER_BARS),
            GetHolder(BuiltInBlocks.EXPOSED_COPPER_BARS),
            GetHolder(BuiltInBlocks.WEATHERED_COPPER_BARS),
            GetHolder(BuiltInBlocks.OXIDIZED_COPPER_BARS),
            GetHolder(BuiltInBlocks.WAXED_COPPER_BARS),
            GetHolder(BuiltInBlocks.WAXED_EXPOSED_COPPER_BARS),
            GetHolder(BuiltInBlocks.WAXED_WEATHERED_COPPER_BARS),
            GetHolder(BuiltInBlocks.WAXED_OXIDIZED_COPPER_BARS)
        ];

        Holder<Block>[] dirt =
        [
            GetHolder(BuiltInBlocks.DIRT),
            GetHolder(BuiltInBlocks.COARSE_DIRT),
        ];

        Holder<Block>[] grassBlocks =
        [
            GetHolder(BuiltInBlocks.GRASS_BLOCK),
            GetHolder(BuiltInBlocks.MYCELIUM),
            GetHolder(BuiltInBlocks.PODZOL)
        ];

        Holder<Block>[] mossBlocks =
        [
            GetHolder(BuiltInBlocks.MOSS_BLOCK)
        ];

        Holder<Block>[] mud =
        [
            GetHolder(BuiltInBlocks.MUD)
        ];

        Holder<Block>[] substrateOverworld =
        [
            .. dirt,
            .. grassBlocks,
            .. mossBlocks,
            .. mud
        ];

        Holder<Block>[] supportOverrideSnowLayer =
        [
            GetHolder(BuiltInBlocks.MUD),
            GetHolder(BuiltInBlocks.SOUL_SAND)
        ];

        Holder<Block>[] cannotSupportSnowLayer =
        [
            GetHolder(BuiltInBlocks.ICE),
            GetHolder(BuiltInBlocks.PACKED_ICE)
        ];

        Holder<Block>[] needsStoneTool =
        [
            GetHolder(BuiltInBlocks.RAW_COPPER_BLOCK),
            GetHolder(BuiltInBlocks.COPPER_BLOCK),
            GetHolder(BuiltInBlocks.CUT_COPPER),
            GetHolder(BuiltInBlocks.WAXED_CUT_COPPER),
            GetHolder(BuiltInBlocks.WAXED_CUT_COPPER_SLAB),
            GetHolder(BuiltInBlocks.WAXED_CUT_COPPER_STAIRS),
            GetHolder(BuiltInBlocks.EXPOSED_CUT_COPPER),
            GetHolder(BuiltInBlocks.WAXED_EXPOSED_CUT_COPPER),
            GetHolder(BuiltInBlocks.WAXED_EXPOSED_CUT_COPPER_SLAB),
            GetHolder(BuiltInBlocks.WAXED_EXPOSED_CUT_COPPER_STAIRS),
            GetHolder(BuiltInBlocks.EXPOSED_CUT_COPPER_SLAB),
            GetHolder(BuiltInBlocks.WEATHERED_CUT_COPPER),
            GetHolder(BuiltInBlocks.WAXED_WEATHERED_CUT_COPPER),
            GetHolder(BuiltInBlocks.WAXED_WEATHERED_CUT_COPPER_SLAB),
            GetHolder(BuiltInBlocks.WAXED_WEATHERED_CUT_COPPER_STAIRS),
            GetHolder(BuiltInBlocks.OXIDIZED_CUT_COPPER),
            GetHolder(BuiltInBlocks.WAXED_OXIDIZED_CUT_COPPER),
            GetHolder(BuiltInBlocks.WAXED_OXIDIZED_CUT_COPPER_SLAB),
            GetHolder(BuiltInBlocks.WAXED_OXIDIZED_CUT_COPPER_STAIRS),
            GetHolder(BuiltInBlocks.OXIDIZED_CUT_COPPER_SLAB),
            GetHolder(BuiltInBlocks.OXIDIZED_CUT_COPPER_STAIRS),
            GetHolder(BuiltInBlocks.WEATHERED_CUT_COPPER_SLAB),
            GetHolder(BuiltInBlocks.WEATHERED_CUT_COPPER_STAIRS),
            GetHolder(BuiltInBlocks.EXPOSED_CUT_COPPER_STAIRS),
            GetHolder(BuiltInBlocks.CUT_COPPER_STAIRS),
            GetHolder(BuiltInBlocks.CUT_COPPER_SLAB),
            GetHolder(BuiltInBlocks.RAW_IRON_BLOCK),
            GetHolder(BuiltInBlocks.IRON_BLOCK)
        ];

        Holder<Block>[] needsIronTool =
        [
            GetHolder(BuiltInBlocks.GOLD_BLOCK),
            GetHolder(BuiltInBlocks.EMERALD_BLOCK),
            GetHolder(BuiltInBlocks.RAW_GOLD_BLOCK)
        ];

        Holder<Block>[] needsDiamondTool =
        [
            GetHolder(BuiltInBlocks.OBSIDIAN),
            GetHolder(BuiltInBlocks.CRYING_OBSIDIAN)
        ];

        Holder<Block>[] incorrectForWoodenTool =
        [
            .. needsStoneTool,
            .. needsIronTool,
            .. needsDiamondTool
        ];

        Holder<Block>[] incorrectForGoldTool =
        [
            .. needsStoneTool,
            .. needsIronTool,
            .. needsDiamondTool
        ];

        Holder<Block>[] incorrectForStoneTool =
        [
            .. needsIronTool,
            .. needsDiamondTool
        ];

        Holder<Block>[] incorrectForCopperTool =
        [
            .. needsIronTool,
            .. needsDiamondTool
        ];

        Holder<Block>[] incorrectForIronTool =
        [
            .. needsDiamondTool
        ];

        Holder<Block>[] uncarvable =
        [
            GetHolder(BuiltInBlocks.BEDROCK),
            GetHolder(BuiltInBlocks.REINFORCED_DEEPSLATE)
        ];

        KeyValuePair<TagKey<Block>, IEnumerable<Holder<Block>>>[] definitions =
        [
            new(BlockTags.Uncarvable, uncarvable),
            new(BlockTags.BlocksMotionInHeightmap, motionWithoutLeaves),
            new(BlockTags.BlocksMotionInHeightmapNoLeaves, motionWithoutLeaves),
            new(BlockTags.Leaves, Array.Empty<Holder<Block>>()),
            new(BlockTags.Walls, walls),
            new(BlockTags.Bars, bars),
            new(BlockTags.BlocksFluidFlow, Array.Empty<Holder<Block>>()),
            new(BlockTags.Fences, fences),
            new(BlockTags.WoodenFences, Array.Empty<Holder<Block>>()),
            new(BlockTags.WallPostOverride, Array.Empty<Holder<Block>>()),
            new(BlockTags.Fire, Array.Empty<Holder<Block>>()),
            new(BlockTags.PreventsNearbyLeafDecay, Array.Empty<Holder<Block>>()),
            new(BlockTags.CannotSupportSnowLayer, cannotSupportSnowLayer),
            new(BlockTags.SupportOverrideSnowLayer, supportOverrideSnowLayer),
            new(BlockTags.Dirt, dirt),
            new(BlockTags.GrassBlocks, grassBlocks),
            new(BlockTags.MossBlocks, mossBlocks),
            new(BlockTags.Mud, mud),
            new(BlockTags.SubstrateOverworld, substrateOverworld),
            new(BlockTags.SupportsVegetation, substrateOverworld),
            new(BlockTags.FallDamageResetting, Array.Empty<Holder<Block>>()),
            new(BlockTags.CausesSuffocation, motionWithoutLeaves),
            new(BlockTags.NeedsStoneTool, needsStoneTool),
            new(BlockTags.NeedsIronTool, needsIronTool),
            new(BlockTags.NeedsDiamondTool, needsDiamondTool),
            new(BlockTags.IncorrectForWoodenTool, incorrectForWoodenTool),
            new(BlockTags.IncorrectForGoldTool, incorrectForGoldTool),
            new(BlockTags.IncorrectForStoneTool, incorrectForStoneTool),
            new(BlockTags.IncorrectForCopperTool, incorrectForCopperTool),
            new(BlockTags.IncorrectForIronTool, incorrectForIronTool),
            new(BlockTags.IncorrectForDiamondTool, Array.Empty<Holder<Block>>()),
            new(BlockTags.IncorrectForNetheriteTool, Array.Empty<Holder<Block>>())
        ];

        BuiltInRegistries.Block.PrepareTagReload(definitions).Apply();
    }

    private static Holder<Block> GetHolder(Block block) =>
        block.BuiltInRegistryHolder ??
        throw new InvalidOperationException(
            $"Built-in block {block} must have a registry holder before its tags can be bound.");
}
