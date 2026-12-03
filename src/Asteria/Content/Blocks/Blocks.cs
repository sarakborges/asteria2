using Asteria.Content.Identifiers;
using Asteria.Content.Registries;
using Asteria.Content.Materials;
using BuiltInFluids = Asteria.Content.Fluids.Fluids;
using Asteria.Core;
using Asteria.Core.Shapes;
using Asteria.World;

namespace Asteria.Content.Blocks;

/// <summary>
/// Built-in Asteria block definitions.
/// </summary>
public static class Blocks
{
    public static Block AIR { get; } = new AirBlock(
        BlockProperties.Of().Replaceable().NoCollision().Air());

    public static Block VOID_AIR { get; } = new AirBlock(
        BlockProperties.Of().Replaceable().NoCollision().Air());

    public static Block STONE { get; } = new(
        BlockProperties.Of().MapColor(MapColor.STONE).RequiresCorrectToolForDrops().Strength(1.5f, 6.0f));

    public static Block STONE_STAIRS { get; } = new StairBlock(
        STONE.DefaultState,
        BlockProperties.OfFullCopy(STONE));

    public static Block DIRT { get; } = new(
        BlockProperties.Of().MapColor(MapColor.DIRT).Strength(0.5f));

    public static Block GRASS_BLOCK { get; } = new(
        BlockProperties.Of().MapColor(MapColor.GRASS).RandomTicks().Strength(0.6f));

    public static Block WATER { get; } = new LiquidBlock(
        CreateLiquidProperties(MapColor.WATER),
        BuiltInFluids.WATER);

    public static Block LAVA { get; } = new LiquidBlock(
        CreateLiquidProperties(MapColor.FIRE).LightLevel(static _ => Asteria.Content.Fluids.LavaFluid.LIGHT_EMISSION),
        BuiltInFluids.LAVA);


    public static Block BEDROCK { get; } = new(
        BlockProperties.Of().MapColor(MapColor.STONE).Strength(-1.0f, 3_600_000.0f));

    public static Block GRANITE { get; } = new(
        BlockProperties.Of().MapColor(MapColor.DIRT).RequiresCorrectToolForDrops().Strength(1.5f, 6.0f));

    public static Block GRANITE_SLAB { get; } = new SlabBlock(
        BlockProperties.OfFullCopy(GRANITE));

    public static Block GRANITE_STAIRS { get; } = new StairBlock(
        GRANITE.DefaultState,
        BlockProperties.Of().MapColor(MapColor.DIRT).RequiresCorrectToolForDrops().Strength(1.5f, 6.0f));

    public static Block POLISHED_GRANITE { get; } = new(
        BlockProperties.Of().MapColor(MapColor.DIRT).RequiresCorrectToolForDrops().Strength(1.5f, 6.0f));

    public static Block POLISHED_GRANITE_STAIRS { get; } = new StairBlock(
        POLISHED_GRANITE.DefaultState,
        BlockProperties.Of().MapColor(MapColor.DIRT).RequiresCorrectToolForDrops().Strength(1.5f, 6.0f));

    public static Block POLISHED_GRANITE_SLAB { get; } = new SlabBlock(
        BlockProperties.Of().MapColor(MapColor.DIRT).RequiresCorrectToolForDrops().Strength(1.5f, 6.0f));

    public static Block COAL_BLOCK { get; } = new(
        BlockProperties.Of().MapColor(MapColor.COLOR_BLACK).RequiresCorrectToolForDrops().Strength(5.0f, 6.0f));

    public static Block RAW_COPPER_BLOCK { get; } = new(
        BlockProperties.Of().MapColor(MapColor.COLOR_ORANGE).RequiresCorrectToolForDrops().Strength(5.0f, 6.0f));

    public static Block COPPER_BLOCK { get; } = new(
        BlockProperties.Of().MapColor(MapColor.COLOR_ORANGE).RequiresCorrectToolForDrops().Strength(3.0f, 6.0f));

    public static Block CUT_COPPER { get; } = new(
        BlockProperties.Of().MapColor(MapColor.COLOR_ORANGE).RequiresCorrectToolForDrops().Strength(3.0f, 6.0f));

    public static Block WAXED_CUT_COPPER { get; } = new(
        BlockProperties.OfFullCopy(CUT_COPPER));

    public static Block WAXED_CUT_COPPER_STAIRS { get; } = new StairBlock(
        WAXED_CUT_COPPER.DefaultState,
        BlockProperties.OfFullCopy(WAXED_CUT_COPPER));

    public static Block WAXED_CUT_COPPER_SLAB { get; } = new SlabBlock(
        BlockProperties.OfFullCopy(WAXED_CUT_COPPER));

    public static Block EXPOSED_CUT_COPPER { get; } = new(
        BlockProperties.Of().MapColor(MapColor.TERRACOTTA_LIGHT_GRAY).RequiresCorrectToolForDrops().Strength(3.0f, 6.0f));

    public static Block WAXED_EXPOSED_CUT_COPPER { get; } = new(
        BlockProperties.OfFullCopy(EXPOSED_CUT_COPPER));

    public static Block WAXED_EXPOSED_CUT_COPPER_STAIRS { get; } = new StairBlock(
        WAXED_EXPOSED_CUT_COPPER.DefaultState,
        BlockProperties.OfFullCopy(WAXED_EXPOSED_CUT_COPPER));

    public static Block WAXED_EXPOSED_CUT_COPPER_SLAB { get; } = new SlabBlock(
        BlockProperties.OfFullCopy(WAXED_EXPOSED_CUT_COPPER));

    public static Block EXPOSED_CUT_COPPER_SLAB { get; } = new SlabBlock(
        BlockProperties.OfFullCopy(EXPOSED_CUT_COPPER));

    public static Block WEATHERED_CUT_COPPER { get; } = new(
        BlockProperties.Of().MapColor(MapColor.WARPED_STEM).RequiresCorrectToolForDrops().Strength(3.0f, 6.0f));

    public static Block WAXED_WEATHERED_CUT_COPPER { get; } = new(
        BlockProperties.OfFullCopy(WEATHERED_CUT_COPPER));

    public static Block WAXED_WEATHERED_CUT_COPPER_STAIRS { get; } = new StairBlock(
        WAXED_WEATHERED_CUT_COPPER.DefaultState,
        BlockProperties.OfFullCopy(WAXED_WEATHERED_CUT_COPPER));

    public static Block WAXED_WEATHERED_CUT_COPPER_SLAB { get; } = new SlabBlock(
        BlockProperties.OfFullCopy(WAXED_WEATHERED_CUT_COPPER));

    public static Block OXIDIZED_CUT_COPPER { get; } = new(
        BlockProperties.Of().MapColor(MapColor.WARPED_NYLIUM).RequiresCorrectToolForDrops().Strength(3.0f, 6.0f));

    public static Block WAXED_OXIDIZED_CUT_COPPER { get; } = new(
        BlockProperties.OfFullCopy(OXIDIZED_CUT_COPPER));

    public static Block WAXED_OXIDIZED_CUT_COPPER_STAIRS { get; } = new StairBlock(
        WAXED_OXIDIZED_CUT_COPPER.DefaultState,
        BlockProperties.OfFullCopy(WAXED_OXIDIZED_CUT_COPPER));

    public static Block WAXED_OXIDIZED_CUT_COPPER_SLAB { get; } = new SlabBlock(
        BlockProperties.OfFullCopy(WAXED_OXIDIZED_CUT_COPPER));

    public static Block OXIDIZED_CUT_COPPER_SLAB { get; } = new SlabBlock(
        BlockProperties.OfFullCopy(OXIDIZED_CUT_COPPER));

    public static Block OXIDIZED_CUT_COPPER_STAIRS { get; } = new StairBlock(
        OXIDIZED_CUT_COPPER.DefaultState,
        BlockProperties.OfFullCopy(OXIDIZED_CUT_COPPER));

    public static Block WEATHERED_CUT_COPPER_SLAB { get; } = new SlabBlock(
        BlockProperties.OfFullCopy(WEATHERED_CUT_COPPER));

    public static Block WEATHERED_CUT_COPPER_STAIRS { get; } = new StairBlock(
        WEATHERED_CUT_COPPER.DefaultState,
        BlockProperties.OfFullCopy(WEATHERED_CUT_COPPER));

    public static Block EXPOSED_CUT_COPPER_STAIRS { get; } = new StairBlock(
        EXPOSED_CUT_COPPER.DefaultState,
        BlockProperties.OfFullCopy(EXPOSED_CUT_COPPER));

    public static Block CUT_COPPER_STAIRS { get; } = new StairBlock(
        CUT_COPPER.DefaultState,
        BlockProperties.OfFullCopy(CUT_COPPER));

    public static Block CUT_COPPER_SLAB { get; } = new SlabBlock(
        BlockProperties.OfFullCopy(CUT_COPPER));

    public static Block GRAVEL { get; } = new ColoredFallingBlock(-8356741,
        BlockProperties.Of().MapColor(MapColor.STONE).Strength(0.6f));

    public static Block RAW_IRON_BLOCK { get; } = new(
        BlockProperties.Of().MapColor(MapColor.RAW_IRON).RequiresCorrectToolForDrops().Strength(5.0f, 6.0f));

    public static Block IRON_BLOCK { get; } = new(
        BlockProperties.Of().MapColor(MapColor.METAL).RequiresCorrectToolForDrops().Strength(5.0f, 6.0f));

    public static Block GOLD_BLOCK { get; } = new(
        BlockProperties.Of().MapColor(MapColor.GOLD).RequiresCorrectToolForDrops().Strength(3.0f, 6.0f));

    public static Block EMERALD_BLOCK { get; } = new(
        BlockProperties.Of().MapColor(MapColor.EMERALD).RequiresCorrectToolForDrops().Strength(5.0f, 6.0f));

    public static Block RAW_GOLD_BLOCK { get; } = new(
        BlockProperties.Of().MapColor(MapColor.GOLD).RequiresCorrectToolForDrops().Strength(5.0f, 6.0f));

    public static Block TUFF { get; } = new(
        BlockProperties.Of().MapColor(MapColor.TERRACOTTA_GRAY).RequiresCorrectToolForDrops().Strength(1.5f, 6.0f));

    public static Block TUFF_STAIRS { get; } = new StairBlock(
        TUFF.DefaultState,
        BlockProperties.OfFullCopy(TUFF));

    public static Block POWDER_SNOW { get; } = new(
        BlockProperties.Of().MapColor(MapColor.SNOW).Strength(0.25f).DynamicShape().NoOcclusion()
            .IsRedstoneConductor(static (_, _, _) => false));

    public static Block SAND { get; } = new SandBlock(
        14406560,
        BlockProperties.Of().MapColor(MapColor.SAND).Strength(0.5f));

    public static Block SANDSTONE { get; } = new(
        BlockProperties.Of().MapColor(MapColor.SAND).RequiresCorrectToolForDrops().Strength(0.8f));

    public static Block SANDSTONE_STAIRS { get; } = new StairBlock(
        SANDSTONE.DefaultState,
        BlockProperties.OfFullCopy(SANDSTONE));

    public static Block CINNABAR { get; } = new(
        BlockProperties.Of().MapColor(MapColor.COLOR_RED).RequiresCorrectToolForDrops().Strength(1.5f, 6.0f));

    public static Block CINNABAR_SLAB { get; } = new SlabBlock(
        BlockProperties.OfFullCopy(CINNABAR));

    public static Block CINNABAR_STAIRS { get; } = new StairBlock(
        CINNABAR.DefaultState,
        BlockProperties.OfFullCopy(CINNABAR));

    public static Block SULFUR { get; } = new(
        BlockProperties.Of().MapColor(MapColor.COLOR_YELLOW).RequiresCorrectToolForDrops().Strength(1.5f, 6.0f));

    public static Block SULFUR_SLAB { get; } = new SlabBlock(
        BlockProperties.OfFullCopy(SULFUR));

    public static Block SULFUR_STAIRS { get; } = new StairBlock(
        SULFUR.DefaultState,
        BlockProperties.OfFullCopy(SULFUR));

    public static Block CHISELED_CINNABAR { get; } = new(
        BlockProperties.Of().MapColor(MapColor.COLOR_RED).RequiresCorrectToolForDrops().Strength(1.5f, 6.0f));

    public static Block CHISELED_SULFUR { get; } = new(
        BlockProperties.Of().MapColor(MapColor.COLOR_YELLOW).RequiresCorrectToolForDrops().Strength(1.5f, 6.0f));

    public static Block COARSE_DIRT { get; } = new(
        BlockProperties.Of().MapColor(MapColor.DIRT).Strength(0.5f));

    public static Block TERRACOTTA { get; } = new(
        BlockProperties.Of().MapColor(MapColor.COLOR_ORANGE).RequiresCorrectToolForDrops().Strength(1.25f, 4.2f));

    public static Block DEEPSLATE { get; } = new(
        BlockProperties.Of().MapColor(MapColor.DEEPSLATE).RequiresCorrectToolForDrops().Strength(3.0f, 6.0f));

    public static Block ICE { get; } = new IceBlock(
        BlockProperties.Of().MapColor(MapColor.ICE).Friction(0.98f).RandomTicks().Strength(0.5f).NoOcclusion());

    public static Block PACKED_ICE { get; } = new(
        BlockProperties.Of().MapColor(MapColor.ICE).Friction(0.98f).Strength(0.5f));

    public static Block BLUE_ICE { get; } = new(
        BlockProperties.Of().MapColor(MapColor.ICE).Friction(0.989f).Strength(2.8f, 2.8f));

    public static Block GLOWSTONE { get; } = new(
        BlockProperties.Of().MapColor(MapColor.SAND).Strength(0.3f).LightLevel(static _ => 15));

    public static Block SHROOMLIGHT { get; } = new(
        BlockProperties.Of().MapColor(MapColor.COLOR_RED).Strength(1.0f, 1.0f).LightLevel(static _ => 15));

    public static Block SEA_LANTERN { get; } = new(
        BlockProperties.Of().MapColor(MapColor.QUARTZ).Strength(0.3f).LightLevel(static _ => 15));

    public static Block LANTERN { get; } = new LanternBlock(CreateCopperLanternProperties());

    public static Block SOUL_LANTERN { get; } = new LanternBlock(CreateSoulLanternProperties());

    public static Block DRIED_KELP_BLOCK { get; } = new(
        BlockProperties.Of().MapColor(MapColor.COLOR_GREEN).Strength(0.5f, 2.5f));

    public static Block GLASS { get; } = new GlassBlock(
        BlockProperties.Of().MapColor(MapColor.NONE).Strength(0.3f).NoOcclusion());

    public static Block GLASS_PANE { get; } = new IronBarsBlock(
        BlockProperties.Of().MapColor(MapColor.NONE).Strength(0.3f).NoOcclusion());

    public static Block GLOW_LICHEN { get; } = new GlowLichenBlock(
        BlockProperties.Of().MapColor(MapColor.GLOW_LICHEN).Strength(0.2f).LightLevel(static _ => 7)
            .NoCollision().IgnitedByLava());

    public static Block SNOW_BLOCK { get; } = new(
        BlockProperties.Of().MapColor(MapColor.SNOW).RequiresCorrectToolForDrops().Strength(0.2f));

    public static Block SNOW { get; } = new SnowLayerBlock(
        BlockProperties.Of().MapColor(MapColor.SNOW).Strength(0.1f).NoOcclusion().RandomTicks().Replaceable());

    public static Block MUD { get; } = new(
        BlockProperties.Of().MapColor(MapColor.TERRACOTTA_CYAN).Strength(0.5f));

    public static Block MYCELIUM { get; } = new(
        BlockProperties.Of().MapColor(MapColor.COLOR_PURPLE).RandomTicks().Strength(0.6f));

    public static Block PODZOL { get; } = new(
        BlockProperties.Of().MapColor(MapColor.PODZOL).Strength(0.5f));

    public static Block CALCITE { get; } = new(
        BlockProperties.Of().MapColor(MapColor.TERRACOTTA_WHITE).RequiresCorrectToolForDrops().Strength(0.75f));

    public static Block CHISELED_TUFF { get; } = new(
        BlockProperties.Of().MapColor(MapColor.TERRACOTTA_GRAY).RequiresCorrectToolForDrops().Strength(1.5f, 6.0f));

    public static Block CHISELED_TUFF_BRICKS { get; } = new(
        BlockProperties.Of().MapColor(MapColor.TERRACOTTA_GRAY).RequiresCorrectToolForDrops().Strength(1.5f, 6.0f));

    public static Block POLISHED_TUFF { get; } = new(
        BlockProperties.Of().MapColor(MapColor.TERRACOTTA_GRAY).RequiresCorrectToolForDrops().Strength(1.5f, 6.0f));

    public static Block POLISHED_TUFF_STAIRS { get; } = new StairBlock(
        POLISHED_TUFF.DefaultState,
        BlockProperties.OfFullCopy(POLISHED_TUFF));

    public static Block TUFF_BRICKS { get; } = new(
        BlockProperties.Of().MapColor(MapColor.TERRACOTTA_GRAY).RequiresCorrectToolForDrops().Strength(1.5f, 6.0f));

    public static Block TUFF_BRICK_STAIRS { get; } = new StairBlock(
        TUFF_BRICKS.DefaultState,
        BlockProperties.OfFullCopy(TUFF_BRICKS));

    public static Block TUFF_SLAB { get; } = new SlabBlock(
        BlockProperties.Of().MapColor(MapColor.TERRACOTTA_GRAY).RequiresCorrectToolForDrops().Strength(1.5f, 6.0f));

    public static Block TUFF_BRICK_SLAB { get; } = new SlabBlock(
        BlockProperties.Of().MapColor(MapColor.TERRACOTTA_GRAY).RequiresCorrectToolForDrops().Strength(1.5f, 6.0f));

    public static Block POLISHED_TUFF_SLAB { get; } = new SlabBlock(
        BlockProperties.Of().MapColor(MapColor.TERRACOTTA_GRAY).RequiresCorrectToolForDrops().Strength(1.5f, 6.0f));

    public static Block COBBLED_DEEPSLATE_SLAB { get; } = new SlabBlock(
        BlockProperties.Of().MapColor(MapColor.DEEPSLATE).RequiresCorrectToolForDrops().Strength(3.5f, 6.0f));

    public static Block DEEPSLATE_BRICK_SLAB { get; } = new SlabBlock(
        BlockProperties.Of().MapColor(MapColor.DEEPSLATE).RequiresCorrectToolForDrops().Strength(3.5f, 6.0f));

    public static Block DEEPSLATE_TILE_SLAB { get; } = new SlabBlock(
        BlockProperties.Of().MapColor(MapColor.DEEPSLATE).RequiresCorrectToolForDrops().Strength(3.5f, 6.0f));

    public static Block POLISHED_DEEPSLATE_SLAB { get; } = new SlabBlock(
        BlockProperties.Of().MapColor(MapColor.DEEPSLATE).RequiresCorrectToolForDrops().Strength(3.5f, 6.0f));

    public static Block BRICK_SLAB { get; } = new SlabBlock(
        BlockProperties.Of().MapColor(MapColor.COLOR_RED).RequiresCorrectToolForDrops().Strength(2.0f, 6.0f));

    public static Block STONE_SLAB { get; } = new SlabBlock(
        BlockProperties.Of().MapColor(MapColor.STONE).RequiresCorrectToolForDrops().Strength(2.0f, 6.0f));

    public static Block SMOOTH_STONE_SLAB { get; } = new SlabBlock(
        BlockProperties.Of().MapColor(MapColor.STONE).RequiresCorrectToolForDrops().Strength(2.0f, 6.0f));

    public static Block SANDSTONE_SLAB { get; } = new SlabBlock(
        BlockProperties.Of().MapColor(MapColor.SAND).RequiresCorrectToolForDrops().Strength(0.8f, 0.8f));

    public static Block CUT_SANDSTONE_SLAB { get; } = new SlabBlock(
        BlockProperties.Of().MapColor(MapColor.SAND).RequiresCorrectToolForDrops().Strength(0.8f, 0.8f));

    public static Block SMOOTH_SANDSTONE_SLAB { get; } = new SlabBlock(
        BlockProperties.Of().MapColor(MapColor.SAND).RequiresCorrectToolForDrops().Strength(2.0f, 6.0f));

    public static Block DIORITE_SLAB { get; } = new SlabBlock(
        BlockProperties.Of().MapColor(MapColor.QUARTZ).RequiresCorrectToolForDrops().Strength(1.5f, 6.0f));

    public static Block POLISHED_ANDESITE_SLAB { get; } = new SlabBlock(
        BlockProperties.Of().MapColor(MapColor.STONE).RequiresCorrectToolForDrops().Strength(1.5f, 6.0f));

    public static Block POLISHED_DIORITE_SLAB { get; } = new SlabBlock(
        BlockProperties.Of().MapColor(MapColor.QUARTZ).RequiresCorrectToolForDrops().Strength(1.5f, 6.0f));

    public static Block BLACKSTONE_SLAB { get; } = new SlabBlock(
        BlockProperties.Of().MapColor(MapColor.COLOR_BLACK).RequiresCorrectToolForDrops().Strength(1.5f, 6.0f));

    public static Block POLISHED_BLACKSTONE_SLAB { get; } = new SlabBlock(
        BlockProperties.Of().MapColor(MapColor.COLOR_BLACK).RequiresCorrectToolForDrops().Strength(1.5f, 6.0f));

    public static Block COBBLESTONE_SLAB { get; } = new SlabBlock(
        BlockProperties.Of().MapColor(MapColor.STONE).RequiresCorrectToolForDrops().Strength(2.0f, 6.0f));

    public static Block MOSSY_COBBLESTONE_SLAB { get; } = new SlabBlock(
        BlockProperties.Of().MapColor(MapColor.STONE).RequiresCorrectToolForDrops().Strength(2.0f, 6.0f));

    public static Block STONE_BRICK_SLAB { get; } = new SlabBlock(
        BlockProperties.Of().MapColor(MapColor.STONE).RequiresCorrectToolForDrops().Strength(1.5f, 6.0f));

    public static Block MOSSY_STONE_BRICK_SLAB { get; } = new SlabBlock(
        BlockProperties.Of().MapColor(MapColor.STONE).RequiresCorrectToolForDrops().Strength(1.5f, 6.0f));

    public static Block ANDESITE_SLAB { get; } = new SlabBlock(
        BlockProperties.Of().MapColor(MapColor.STONE).RequiresCorrectToolForDrops().Strength(1.5f, 6.0f));

    public static Block ANDESITE { get; } = new(
        BlockProperties.Of().MapColor(MapColor.STONE).RequiresCorrectToolForDrops().Strength(1.5f, 6.0f));

    public static Block ANDESITE_STAIRS { get; } = new StairBlock(
        ANDESITE.DefaultState,
        BlockProperties.OfFullCopy(ANDESITE));

    public static Block DIORITE { get; } = new(
        BlockProperties.Of().MapColor(MapColor.QUARTZ).RequiresCorrectToolForDrops().Strength(1.5f, 6.0f));

    public static Block DIORITE_STAIRS { get; } = new StairBlock(
        DIORITE.DefaultState,
        BlockProperties.OfFullCopy(DIORITE));

    public static Block POLISHED_ANDESITE { get; } = new(
        BlockProperties.Of().MapColor(MapColor.STONE).RequiresCorrectToolForDrops().Strength(1.5f, 6.0f));

    public static Block POLISHED_ANDESITE_STAIRS { get; } = new StairBlock(
        POLISHED_ANDESITE.DefaultState,
        BlockProperties.Of().MapColor(MapColor.STONE).RequiresCorrectToolForDrops().Strength(1.5f, 6.0f));

    public static Block POLISHED_DIORITE { get; } = new(
        BlockProperties.Of().MapColor(MapColor.QUARTZ).RequiresCorrectToolForDrops().Strength(1.5f, 6.0f));

    public static Block POLISHED_DIORITE_STAIRS { get; } = new StairBlock(
        POLISHED_DIORITE.DefaultState,
        BlockProperties.OfFullCopy(POLISHED_DIORITE));

    public static Block BASALT { get; } = new(
        BlockProperties.Of().MapColor(MapColor.COLOR_BLACK).RequiresCorrectToolForDrops().Strength(1.25f, 4.2f));

    public static Block POLISHED_BASALT { get; } = new(
        BlockProperties.Of().MapColor(MapColor.COLOR_BLACK).RequiresCorrectToolForDrops().Strength(1.25f, 4.2f));

    public static Block SMOOTH_BASALT { get; } = new(
        BlockProperties.Of().MapColor(MapColor.COLOR_BLACK).RequiresCorrectToolForDrops().Strength(1.25f, 4.2f));

    public static Block BLACKSTONE { get; } = new(
        BlockProperties.Of().MapColor(MapColor.COLOR_BLACK).RequiresCorrectToolForDrops().Strength(1.5f, 6.0f));

    public static Block BLACKSTONE_STAIRS { get; } = new StairBlock(
        BLACKSTONE.DefaultState,
        BlockProperties.OfFullCopy(BLACKSTONE));

    public static Block GILDED_BLACKSTONE { get; } = new(
        BlockProperties.Of().MapColor(MapColor.COLOR_BLACK).RequiresCorrectToolForDrops().Strength(1.5f, 6.0f));

    public static Block POLISHED_BLACKSTONE { get; } = new(
        BlockProperties.Of().MapColor(MapColor.COLOR_BLACK).RequiresCorrectToolForDrops().Strength(2.0f, 6.0f));

    public static Block POLISHED_BLACKSTONE_STAIRS { get; } = new StairBlock(
        POLISHED_BLACKSTONE.DefaultState,
        BlockProperties.OfFullCopy(POLISHED_BLACKSTONE));

    public static Block CHISELED_POLISHED_BLACKSTONE { get; } = new(
        BlockProperties.Of().MapColor(MapColor.COLOR_BLACK).RequiresCorrectToolForDrops().Strength(1.5f, 6.0f));

    public static Block POLISHED_BLACKSTONE_BRICKS { get; } = new(
        BlockProperties.Of().MapColor(MapColor.COLOR_BLACK).RequiresCorrectToolForDrops().Strength(1.5f, 6.0f));

    public static Block POLISHED_BLACKSTONE_BRICK_STAIRS { get; } = new StairBlock(
        POLISHED_BLACKSTONE_BRICKS.DefaultState,
        BlockProperties.OfFullCopy(POLISHED_BLACKSTONE_BRICKS));

    public static Block CRACKED_POLISHED_BLACKSTONE_BRICKS { get; } = new(
        BlockProperties.Of().MapColor(MapColor.COLOR_BLACK).RequiresCorrectToolForDrops().Strength(1.5f, 6.0f));

    public static Block COBBLESTONE { get; } = new(
        BlockProperties.Of().MapColor(MapColor.STONE).RequiresCorrectToolForDrops().Strength(2.0f, 6.0f));

    public static Block COBBLESTONE_STAIRS { get; } = new StairBlock(
        COBBLESTONE.DefaultState,
        BlockProperties.Of().MapColor(MapColor.STONE).RequiresCorrectToolForDrops().Strength(2.0f, 6.0f));

    public static Block MOSSY_COBBLESTONE { get; } = new(
        BlockProperties.Of().MapColor(MapColor.STONE).RequiresCorrectToolForDrops().Strength(2.0f, 6.0f));

    public static Block COBBLESTONE_WALL { get; } = new WallBlock(
        BlockProperties.Of().MapColor(MapColor.STONE).RequiresCorrectToolForDrops().Strength(2.0f, 6.0f));

    public static Block MOSSY_COBBLESTONE_WALL { get; } = new WallBlock(
        BlockProperties.Of().MapColor(MapColor.STONE).RequiresCorrectToolForDrops().Strength(2.0f, 6.0f));

    public static Block BRICK_WALL { get; } = new WallBlock(
        BlockProperties.Of().MapColor(MapColor.COLOR_RED).RequiresCorrectToolForDrops().Strength(2.0f, 6.0f));

    public static Block PRISMARINE_WALL { get; } = new WallBlock(
        BlockProperties.Of().MapColor(MapColor.COLOR_CYAN).RequiresCorrectToolForDrops().Strength(1.5f, 6.0f));

    public static Block MOSSY_STONE_BRICK_WALL { get; } = new WallBlock(
        BlockProperties.Of().MapColor(MapColor.STONE).RequiresCorrectToolForDrops().Strength(1.5f, 6.0f));

    public static Block GRANITE_WALL { get; } = new WallBlock(
        BlockProperties.Of().MapColor(MapColor.STONE).RequiresCorrectToolForDrops().Strength(1.5f, 6.0f));

    public static Block STONE_BRICK_WALL { get; } = new WallBlock(
        BlockProperties.Of().MapColor(MapColor.STONE).RequiresCorrectToolForDrops().Strength(1.5f, 6.0f));

    public static Block NETHER_BRICK_WALL { get; } = new WallBlock(
        BlockProperties.Of().MapColor(MapColor.NETHER).RequiresCorrectToolForDrops().Strength(2.0f, 6.0f));

    public static Block ANDESITE_WALL { get; } = new WallBlock(
        BlockProperties.Of().MapColor(MapColor.STONE).RequiresCorrectToolForDrops().Strength(1.5f, 6.0f));

    public static Block RED_NETHER_BRICK_WALL { get; } = new WallBlock(
        BlockProperties.Of().MapColor(MapColor.NETHER).RequiresCorrectToolForDrops().Strength(2.0f, 6.0f));

    public static Block SANDSTONE_WALL { get; } = new WallBlock(
        BlockProperties.Of().MapColor(MapColor.SAND).RequiresCorrectToolForDrops().Strength(0.8f, 0.8f));

    public static Block TUFF_WALL { get; } = new WallBlock(
        BlockProperties.Of().MapColor(MapColor.TERRACOTTA_GRAY).RequiresCorrectToolForDrops().Strength(1.5f, 6.0f));

    public static Block POLISHED_TUFF_WALL { get; } = new WallBlock(
        BlockProperties.Of().MapColor(MapColor.TERRACOTTA_GRAY).RequiresCorrectToolForDrops().Strength(1.5f, 6.0f));

    public static Block TUFF_BRICK_WALL { get; } = new WallBlock(
        BlockProperties.Of().MapColor(MapColor.TERRACOTTA_GRAY).RequiresCorrectToolForDrops().Strength(1.5f, 6.0f));

    public static Block SULFUR_WALL { get; } = new WallBlock(
        BlockProperties.Of().MapColor(MapColor.COLOR_YELLOW).RequiresCorrectToolForDrops().Strength(1.5f, 6.0f));

    public static Block CINNABAR_WALL { get; } = new WallBlock(
        BlockProperties.Of().MapColor(MapColor.COLOR_RED).RequiresCorrectToolForDrops().Strength(1.5f, 6.0f));

    public static Block COBBLED_DEEPSLATE_WALL { get; } = new WallBlock(
        BlockProperties.Of().MapColor(MapColor.DEEPSLATE).RequiresCorrectToolForDrops().Strength(3.5f, 6.0f));

    public static Block POLISHED_DEEPSLATE_WALL { get; } = new WallBlock(
        BlockProperties.Of().MapColor(MapColor.DEEPSLATE).RequiresCorrectToolForDrops().Strength(3.5f, 6.0f));

    public static Block DEEPSLATE_TILE_WALL { get; } = new WallBlock(
        BlockProperties.Of().MapColor(MapColor.DEEPSLATE).RequiresCorrectToolForDrops().Strength(3.5f, 6.0f));

    public static Block DEEPSLATE_BRICK_WALL { get; } = new WallBlock(
        BlockProperties.Of().MapColor(MapColor.DEEPSLATE).RequiresCorrectToolForDrops().Strength(3.5f, 6.0f));

    public static Block IRON_BARS { get; } = new IronBarsBlock(
        BlockProperties.Of().RequiresCorrectToolForDrops().Strength(5.0f, 6.0f).NoOcclusion());

    public static Block COPPER_BARS { get; } = new IronBarsBlock(
        BlockProperties.OfFullCopy(COPPER_BLOCK).NoOcclusion());

    public static Block EXPOSED_COPPER_BARS { get; } = new IronBarsBlock(
        BlockProperties.OfFullCopy(COPPER_BARS).MapColor(MapColor.TERRACOTTA_LIGHT_GRAY));

    public static Block WEATHERED_COPPER_BARS { get; } = new IronBarsBlock(
        BlockProperties.OfFullCopy(COPPER_BARS).MapColor(MapColor.WARPED_STEM));

    public static Block OXIDIZED_COPPER_BARS { get; } = new IronBarsBlock(
        BlockProperties.OfFullCopy(COPPER_BARS).MapColor(MapColor.WARPED_NYLIUM));

    public static Block WAXED_COPPER_BARS { get; } = new IronBarsBlock(
        BlockProperties.OfFullCopy(COPPER_BARS));

    public static Block WAXED_EXPOSED_COPPER_BARS { get; } = new IronBarsBlock(
        BlockProperties.OfFullCopy(EXPOSED_COPPER_BARS));

    public static Block WAXED_WEATHERED_COPPER_BARS { get; } = new IronBarsBlock(
        BlockProperties.OfFullCopy(WEATHERED_COPPER_BARS));

    public static Block WAXED_OXIDIZED_COPPER_BARS { get; } = new IronBarsBlock(
        BlockProperties.OfFullCopy(OXIDIZED_COPPER_BARS));

    public static Block COPPER_CHAIN { get; } = new ChainBlock(
        BlockProperties.OfFullCopy(COPPER_BLOCK).NoOcclusion());

    public static Block EXPOSED_COPPER_CHAIN { get; } = new ChainBlock(
        BlockProperties.OfFullCopy(COPPER_CHAIN).MapColor(MapColor.TERRACOTTA_LIGHT_GRAY));

    public static Block WEATHERED_COPPER_CHAIN { get; } = new ChainBlock(
        BlockProperties.OfFullCopy(COPPER_CHAIN).MapColor(MapColor.WARPED_STEM));

    public static Block OXIDIZED_COPPER_CHAIN { get; } = new ChainBlock(
        BlockProperties.OfFullCopy(COPPER_CHAIN).MapColor(MapColor.WARPED_NYLIUM));

    public static Block WAXED_COPPER_CHAIN { get; } = new ChainBlock(
        BlockProperties.OfFullCopy(COPPER_CHAIN));

    public static Block WAXED_EXPOSED_COPPER_CHAIN { get; } = new ChainBlock(
        BlockProperties.OfFullCopy(EXPOSED_COPPER_CHAIN));

    public static Block WAXED_WEATHERED_COPPER_CHAIN { get; } = new ChainBlock(
        BlockProperties.OfFullCopy(WEATHERED_COPPER_CHAIN));

    public static Block WAXED_OXIDIZED_COPPER_CHAIN { get; } = new ChainBlock(
        BlockProperties.OfFullCopy(OXIDIZED_COPPER_CHAIN));

    public static Block IRON_CHAIN { get; } = new ChainBlock(
        BlockProperties.Of()
            .ForceSolidOn()
            .RequiresCorrectToolForDrops()
            .Strength(5.0f, 6.0f)
            .NoOcclusion());

    public static Block COPPER_GRATE { get; } = new WaterloggedTransparentBlock(
        BlockProperties.Of()
            .MapColor(MapColor.COLOR_ORANGE)
            .Strength(3.0f, 6.0f)
            .NoOcclusion()
            .RequiresCorrectToolForDrops()
            .IsRedstoneConductor(static (_, _, _) => false)
            .IsSuffocating(static (_, _, _) => false)
            .IsViewBlocking(static (_, _, _, _) => false));

    public static Block EXPOSED_COPPER_GRATE { get; } = new WaterloggedTransparentBlock(
        BlockProperties.OfFullCopy(COPPER_GRATE).MapColor(MapColor.TERRACOTTA_LIGHT_GRAY));

    public static Block WEATHERED_COPPER_GRATE { get; } = new WaterloggedTransparentBlock(
        BlockProperties.OfFullCopy(COPPER_GRATE).MapColor(MapColor.WARPED_STEM));

    public static Block OXIDIZED_COPPER_GRATE { get; } = new WaterloggedTransparentBlock(
        BlockProperties.OfFullCopy(COPPER_GRATE).MapColor(MapColor.WARPED_NYLIUM));

    public static Block WAXED_COPPER_GRATE { get; } = new WaterloggedTransparentBlock(
        BlockProperties.OfFullCopy(COPPER_GRATE));

    public static Block WAXED_EXPOSED_COPPER_GRATE { get; } = new WaterloggedTransparentBlock(
        BlockProperties.OfFullCopy(EXPOSED_COPPER_GRATE));

    public static Block WAXED_WEATHERED_COPPER_GRATE { get; } = new WaterloggedTransparentBlock(
        BlockProperties.OfFullCopy(WEATHERED_COPPER_GRATE));

    public static Block WAXED_OXIDIZED_COPPER_GRATE { get; } = new WaterloggedTransparentBlock(
        BlockProperties.OfFullCopy(OXIDIZED_COPPER_GRATE));

    public static Block EXPOSED_COPPER { get; } = new(
        BlockProperties.OfFullCopy(COPPER_BLOCK).MapColor(MapColor.TERRACOTTA_LIGHT_GRAY));

    public static Block WEATHERED_COPPER { get; } = new(
        BlockProperties.OfFullCopy(COPPER_BLOCK).MapColor(MapColor.WARPED_STEM));

    public static Block OXIDIZED_COPPER { get; } = new(
        BlockProperties.OfFullCopy(COPPER_BLOCK).MapColor(MapColor.WARPED_NYLIUM));

    public static Block WAXED_COPPER_BLOCK { get; } = new(
        BlockProperties.OfFullCopy(COPPER_BLOCK));

    public static Block WAXED_EXPOSED_COPPER { get; } = new(
        BlockProperties.OfFullCopy(EXPOSED_COPPER));

    public static Block WAXED_WEATHERED_COPPER { get; } = new(
        BlockProperties.OfFullCopy(WEATHERED_COPPER));

    public static Block WAXED_OXIDIZED_COPPER { get; } = new(
        BlockProperties.OfFullCopy(OXIDIZED_COPPER));

    public static Block COPPER_LANTERN { get; } = new LanternBlock(CreateCopperLanternProperties());

    public static Block EXPOSED_COPPER_LANTERN { get; } = new LanternBlock(CreateCopperLanternProperties());

    public static Block WEATHERED_COPPER_LANTERN { get; } = new LanternBlock(CreateCopperLanternProperties());

    public static Block OXIDIZED_COPPER_LANTERN { get; } = new LanternBlock(CreateCopperLanternProperties());

    public static Block WAXED_COPPER_LANTERN { get; } = new LanternBlock(CreateCopperLanternProperties());

    public static Block WAXED_EXPOSED_COPPER_LANTERN { get; } = new LanternBlock(CreateCopperLanternProperties());

    public static Block WAXED_WEATHERED_COPPER_LANTERN { get; } = new LanternBlock(CreateCopperLanternProperties());

    public static Block WAXED_OXIDIZED_COPPER_LANTERN { get; } = new LanternBlock(CreateCopperLanternProperties());

    public static Block CHISELED_COPPER { get; } = new(
        BlockProperties.OfFullCopy(COPPER_BLOCK));

    public static Block EXPOSED_CHISELED_COPPER { get; } = new(
        BlockProperties.OfFullCopy(CHISELED_COPPER).MapColor(MapColor.TERRACOTTA_LIGHT_GRAY));

    public static Block WEATHERED_CHISELED_COPPER { get; } = new(
        BlockProperties.OfFullCopy(CHISELED_COPPER).MapColor(MapColor.WARPED_STEM));

    public static Block OXIDIZED_CHISELED_COPPER { get; } = new(
        BlockProperties.OfFullCopy(CHISELED_COPPER).MapColor(MapColor.WARPED_NYLIUM));

    public static Block WAXED_CHISELED_COPPER { get; } = new(
        BlockProperties.OfFullCopy(CHISELED_COPPER));

    public static Block WAXED_EXPOSED_CHISELED_COPPER { get; } = new(
        BlockProperties.OfFullCopy(EXPOSED_CHISELED_COPPER));

    public static Block WAXED_WEATHERED_CHISELED_COPPER { get; } = new(
        BlockProperties.OfFullCopy(WEATHERED_CHISELED_COPPER));

    public static Block WAXED_OXIDIZED_CHISELED_COPPER { get; } = new(
        BlockProperties.OfFullCopy(OXIDIZED_CHISELED_COPPER));

    public static Block RESIN_BRICKS { get; } = new(
        BlockProperties.Of().MapColor(MapColor.TERRACOTTA_ORANGE).RequiresCorrectToolForDrops().Strength(1.5f, 6.0f));

    public static Block CHISELED_RESIN_BRICKS { get; } = new(
        BlockProperties.OfFullCopy(RESIN_BRICKS));

    public static Block RESIN_BRICK_SLAB { get; } = new SlabBlock(
        BlockProperties.OfFullCopy(RESIN_BRICKS));

    public static Block RESIN_BRICK_STAIRS { get; } = new StairBlock(
        RESIN_BRICKS.DefaultState,
        BlockProperties.OfFullCopy(RESIN_BRICKS));

    public static Block RESIN_BRICK_WALL { get; } = new WallBlock(
        BlockProperties.Of().MapColor(MapColor.TERRACOTTA_ORANGE).RequiresCorrectToolForDrops().Strength(1.5f, 6.0f));

    public static Block PACKED_MUD { get; } = new(
        BlockProperties.Of().MapColor(MapColor.DIRT).Strength(1.0f, 3.0f));

    public static Block MUD_BRICKS { get; } = new(
        BlockProperties.Of().MapColor(MapColor.TERRACOTTA_LIGHT_GRAY).RequiresCorrectToolForDrops().Strength(1.5f, 3.0f));

    public static Block MUD_BRICK_SLAB { get; } = new SlabBlock(
        BlockProperties.OfFullCopy(MUD_BRICKS));

    public static Block MUD_BRICK_STAIRS { get; } = new StairBlock(
        MUD_BRICKS.DefaultState,
        BlockProperties.OfFullCopy(MUD_BRICKS));

    public static Block MUD_BRICK_WALL { get; } = new WallBlock(
        BlockProperties.Of().MapColor(MapColor.TERRACOTTA_LIGHT_GRAY).RequiresCorrectToolForDrops().Strength(1.5f, 3.0f));

    public static Block OAK_LOG { get; } = new RotatedPillarBlock(
        CreateLogProperties(MapColor.WOOD, MapColor.PODZOL));

    public static Block OAK_WOOD { get; } = new RotatedPillarBlock(
        CreateWoodProperties(MapColor.WOOD));

    public static Block SPRUCE_LOG { get; } = new RotatedPillarBlock(
        CreateLogProperties(MapColor.PODZOL, MapColor.COLOR_BROWN));

    public static Block SPRUCE_WOOD { get; } = new RotatedPillarBlock(
        CreateWoodProperties(MapColor.PODZOL));

    public static Block BIRCH_LOG { get; } = new RotatedPillarBlock(
        CreateLogProperties(MapColor.SAND, MapColor.QUARTZ));

    public static Block BIRCH_WOOD { get; } = new RotatedPillarBlock(
        CreateWoodProperties(MapColor.SAND));

    public static Block JUNGLE_LOG { get; } = new RotatedPillarBlock(
        CreateLogProperties(MapColor.DIRT, MapColor.PODZOL));

    public static Block JUNGLE_WOOD { get; } = new RotatedPillarBlock(
        CreateWoodProperties(MapColor.DIRT));

    public static Block ACACIA_LOG { get; } = new RotatedPillarBlock(
        CreateLogProperties(MapColor.COLOR_ORANGE, MapColor.STONE));

    public static Block ACACIA_WOOD { get; } = new RotatedPillarBlock(
        CreateWoodProperties(MapColor.COLOR_GRAY));

    public static Block DARK_OAK_LOG { get; } = new RotatedPillarBlock(
        CreateLogProperties(MapColor.COLOR_BROWN, MapColor.COLOR_BROWN));

    public static Block DARK_OAK_WOOD { get; } = new RotatedPillarBlock(
        CreateWoodProperties(MapColor.COLOR_BROWN));

    public static Block MANGROVE_LOG { get; } = new RotatedPillarBlock(
        CreateLogProperties(MapColor.COLOR_RED, MapColor.PODZOL));

    public static Block MANGROVE_WOOD { get; } = new RotatedPillarBlock(
        CreateWoodProperties(MapColor.COLOR_RED));

    public static Block CHERRY_LOG { get; } = new RotatedPillarBlock(
        CreateLogProperties(MapColor.TERRACOTTA_WHITE, MapColor.TERRACOTTA_GRAY));

    public static Block CHERRY_WOOD { get; } = new RotatedPillarBlock(
        CreateWoodProperties(MapColor.TERRACOTTA_GRAY));

    public static Block CRIMSON_STEM { get; } = new RotatedPillarBlock(
        BlockProperties.Of().MapColor(MapColor.CRIMSON_STEM).Strength(2.0f, 2.0f));

    public static Block STRIPPED_CRIMSON_STEM { get; } = new RotatedPillarBlock(
        BlockProperties.Of().MapColor(MapColor.CRIMSON_HYPHAE).Strength(2.0f, 2.0f));

    public static Block WARPED_STEM { get; } = new RotatedPillarBlock(
        BlockProperties.Of().MapColor(MapColor.WARPED_STEM).Strength(2.0f, 2.0f));

    public static Block STRIPPED_WARPED_STEM { get; } = new RotatedPillarBlock(
        BlockProperties.Of().MapColor(MapColor.WARPED_HYPHAE).Strength(2.0f, 2.0f));

    public static Block OAK_LEAVES { get; } = new LeavesBlock(CreateLeavesProperties());

    public static Block SPRUCE_LEAVES { get; } = new LeavesBlock(CreateLeavesProperties());

    public static Block BIRCH_LEAVES { get; } = new LeavesBlock(CreateLeavesProperties());

    public static Block JUNGLE_LEAVES { get; } = new LeavesBlock(CreateLeavesProperties());

    public static Block ACACIA_LEAVES { get; } = new LeavesBlock(CreateLeavesProperties());

    public static Block DARK_OAK_LEAVES { get; } = new LeavesBlock(CreateLeavesProperties());

    public static Block CHERRY_LEAVES { get; } = new LeavesBlock(CreateCherryLeavesProperties());

    public static Block PALE_OAK_LEAVES { get; } = new LeavesBlock(CreatePaleOakLeavesProperties());

    public static Block MANGROVE_LEAVES { get; } = new LeavesBlock(CreateLeavesProperties());

    public static Block AZALEA_LEAVES { get; } = new LeavesBlock(CreateLeavesProperties());

    public static Block FLOWERING_AZALEA_LEAVES { get; } = new LeavesBlock(CreateLeavesProperties());

    public static Block RED_POPLAR_LEAVES { get; } = new LeavesBlock(CreateLeavesProperties(MapColor.COLOR_RED));

    public static Block ORANGE_POPLAR_LEAVES { get; } = new LeavesBlock(CreateLeavesProperties(MapColor.COLOR_ORANGE));

    public static Block YELLOW_POPLAR_LEAVES { get; } = new LeavesBlock(CreateLeavesProperties(MapColor.COLOR_YELLOW));

    public static Block OAK_PLANKS { get; } = new(
        BlockProperties.Of().MapColor(MapColor.WOOD).Strength(2.0f, 3.0f).IgnitedByLava());

    public static Block OAK_SLAB { get; } = new SlabBlock(
        BlockProperties.OfFullCopy(OAK_PLANKS));

    public static Block PETRIFIED_OAK_SLAB { get; } = new SlabBlock(
        BlockProperties.Of()
            .MapColor(MapColor.WOOD)
            .RequiresCorrectToolForDrops()
            .Strength(2.0f, 6.0f));

    public static Block OAK_STAIRS { get; } = new StairBlock(
        OAK_PLANKS.DefaultState,
        BlockProperties.OfFullCopy(OAK_PLANKS));

    public static Block ACACIA_PLANKS { get; } = new(
        BlockProperties.Of().MapColor(MapColor.COLOR_ORANGE).Strength(2.0f, 3.0f).IgnitedByLava());

    public static Block ACACIA_SLAB { get; } = new SlabBlock(
        BlockProperties.OfFullCopy(ACACIA_PLANKS));

    public static Block ACACIA_STAIRS { get; } = new StairBlock(
        ACACIA_PLANKS.DefaultState,
        BlockProperties.OfFullCopy(ACACIA_PLANKS));

    public static Block BIRCH_PLANKS { get; } = new(
        BlockProperties.Of().MapColor(MapColor.SAND).Strength(2.0f, 3.0f).IgnitedByLava());

    public static Block BIRCH_SLAB { get; } = new SlabBlock(
        BlockProperties.OfFullCopy(BIRCH_PLANKS));

    public static Block BIRCH_STAIRS { get; } = new StairBlock(
        BIRCH_PLANKS.DefaultState,
        BlockProperties.OfFullCopy(BIRCH_PLANKS));

    public static Block CHERRY_PLANKS { get; } = new(
        BlockProperties.Of().MapColor(MapColor.TERRACOTTA_WHITE).Strength(2.0f, 3.0f).IgnitedByLava());

    public static Block CHERRY_SLAB { get; } = new SlabBlock(
        BlockProperties.OfFullCopy(CHERRY_PLANKS));

    public static Block CHERRY_STAIRS { get; } = new StairBlock(
        CHERRY_PLANKS.DefaultState,
        BlockProperties.OfFullCopy(CHERRY_PLANKS));

    public static Block DARK_OAK_PLANKS { get; } = new(
        BlockProperties.Of().MapColor(MapColor.COLOR_BROWN).Strength(2.0f, 3.0f).IgnitedByLava());

    public static Block DARK_OAK_SLAB { get; } = new SlabBlock(
        BlockProperties.OfFullCopy(DARK_OAK_PLANKS));

    public static Block DARK_OAK_STAIRS { get; } = new StairBlock(
        DARK_OAK_PLANKS.DefaultState,
        BlockProperties.OfFullCopy(DARK_OAK_PLANKS));

    public static Block JUNGLE_PLANKS { get; } = new(
        BlockProperties.Of().MapColor(MapColor.DIRT).Strength(2.0f, 3.0f).IgnitedByLava());

    public static Block JUNGLE_SLAB { get; } = new SlabBlock(
        BlockProperties.OfFullCopy(JUNGLE_PLANKS));

    public static Block JUNGLE_STAIRS { get; } = new StairBlock(
        JUNGLE_PLANKS.DefaultState,
        BlockProperties.OfFullCopy(JUNGLE_PLANKS));

    public static Block SPRUCE_PLANKS { get; } = new(
        BlockProperties.Of().MapColor(MapColor.PODZOL).Strength(2.0f, 3.0f).IgnitedByLava());

    public static Block SPRUCE_SLAB { get; } = new SlabBlock(
        BlockProperties.OfFullCopy(SPRUCE_PLANKS));

    public static Block SPRUCE_STAIRS { get; } = new StairBlock(
        SPRUCE_PLANKS.DefaultState,
        BlockProperties.OfFullCopy(SPRUCE_PLANKS));

    public static Block MANGROVE_PLANKS { get; } = new(
        BlockProperties.Of().MapColor(MapColor.COLOR_RED).Strength(2.0f, 3.0f).IgnitedByLava());

    public static Block MANGROVE_SLAB { get; } = new SlabBlock(
        BlockProperties.OfFullCopy(MANGROVE_PLANKS));

    public static Block MANGROVE_STAIRS { get; } = new StairBlock(
        MANGROVE_PLANKS.DefaultState,
        BlockProperties.OfFullCopy(MANGROVE_PLANKS));

    public static Block BAMBOO_BLOCK { get; } = new RotatedPillarBlock(
        CreateLogProperties(MapColor.COLOR_YELLOW, MapColor.PLANT));

    public static Block BAMBOO_PLANKS { get; } = new(
        BlockProperties.Of().MapColor(MapColor.COLOR_YELLOW).Strength(2.0f, 3.0f).IgnitedByLava());

    public static Block BAMBOO_SLAB { get; } = new SlabBlock(
        BlockProperties.OfFullCopy(BAMBOO_PLANKS));

    public static Block BAMBOO_STAIRS { get; } = new StairBlock(
        BAMBOO_PLANKS.DefaultState,
        BlockProperties.OfFullCopy(BAMBOO_PLANKS));

    public static Block BAMBOO_MOSAIC { get; } = new(
        BlockProperties.Of().MapColor(MapColor.COLOR_YELLOW).RequiresCorrectToolForDrops().Strength(2.0f, 3.0f).IgnitedByLava());

    public static Block BAMBOO_MOSAIC_SLAB { get; } = new SlabBlock(
        BlockProperties.OfFullCopy(BAMBOO_MOSAIC));

    public static Block BAMBOO_MOSAIC_STAIRS { get; } = new StairBlock(
        BAMBOO_MOSAIC.DefaultState,
        BlockProperties.OfFullCopy(BAMBOO_MOSAIC));

    public static Block PALE_OAK_PLANKS { get; } = new(
        BlockProperties.Of().MapColor(MapColor.QUARTZ).Strength(2.0f, 3.0f).IgnitedByLava());

    public static Block PALE_OAK_SLAB { get; } = new SlabBlock(
        BlockProperties.OfFullCopy(PALE_OAK_PLANKS));

    public static Block POPLAR_PLANKS { get; } = new(
        BlockProperties.Of().MapColor(MapColor.COLOR_LIGHT_GRAY).Strength(2.0f, 3.0f).IgnitedByLava());

    public static Block POPLAR_SLAB { get; } = new SlabBlock(
        BlockProperties.OfFullCopy(POPLAR_PLANKS));

    public static Block PALE_OAK_WOOD { get; } = new RotatedPillarBlock(
        CreateWoodProperties(MapColor.STONE));

    public static Block POPLAR_LOG { get; } = new RotatedPillarBlock(
        CreateLogProperties(MapColor.COLOR_BROWN, MapColor.COLOR_BROWN));

    public static Block POPLAR_WOOD { get; } = new RotatedPillarBlock(
        CreateWoodProperties(MapColor.COLOR_BROWN));

    public static Block PALE_OAK_LOG { get; } = new RotatedPillarBlock(
        CreateLogProperties(PALE_OAK_PLANKS.GetDefaultMapColor(), MapColor.STONE));

    public static Block STRIPPED_OAK_LOG { get; } = new RotatedPillarBlock(
        CreateLogProperties(MapColor.WOOD, MapColor.WOOD));

    public static Block STRIPPED_OAK_WOOD { get; } = new RotatedPillarBlock(
        CreateWoodProperties(MapColor.WOOD));

    public static Block STRIPPED_SPRUCE_LOG { get; } = new RotatedPillarBlock(
        CreateLogProperties(MapColor.PODZOL, MapColor.PODZOL));

    public static Block STRIPPED_SPRUCE_WOOD { get; } = new RotatedPillarBlock(
        CreateWoodProperties(MapColor.PODZOL));

    public static Block STRIPPED_BIRCH_LOG { get; } = new RotatedPillarBlock(
        CreateLogProperties(MapColor.SAND, MapColor.SAND));

    public static Block STRIPPED_BIRCH_WOOD { get; } = new RotatedPillarBlock(
        CreateWoodProperties(MapColor.SAND));

    public static Block STRIPPED_JUNGLE_LOG { get; } = new RotatedPillarBlock(
        CreateLogProperties(MapColor.DIRT, MapColor.DIRT));

    public static Block STRIPPED_JUNGLE_WOOD { get; } = new RotatedPillarBlock(
        CreateWoodProperties(MapColor.DIRT));

    public static Block STRIPPED_ACACIA_LOG { get; } = new RotatedPillarBlock(
        CreateLogProperties(MapColor.COLOR_ORANGE, MapColor.COLOR_ORANGE));

    public static Block STRIPPED_ACACIA_WOOD { get; } = new RotatedPillarBlock(
        CreateWoodProperties(MapColor.COLOR_ORANGE));

    public static Block STRIPPED_DARK_OAK_LOG { get; } = new RotatedPillarBlock(
        CreateLogProperties(MapColor.COLOR_BROWN, MapColor.COLOR_BROWN));

    public static Block STRIPPED_DARK_OAK_WOOD { get; } = new RotatedPillarBlock(
        CreateWoodProperties(MapColor.COLOR_BROWN));

    public static Block STRIPPED_MANGROVE_LOG { get; } = new RotatedPillarBlock(
        CreateLogProperties(MapColor.COLOR_RED, MapColor.COLOR_RED));

    public static Block STRIPPED_MANGROVE_WOOD { get; } = new RotatedPillarBlock(
        CreateWoodProperties(MapColor.COLOR_RED));

    public static Block STRIPPED_CHERRY_LOG { get; } = new RotatedPillarBlock(
        CreateLogProperties(MapColor.TERRACOTTA_WHITE, MapColor.TERRACOTTA_PINK));

    public static Block STRIPPED_CHERRY_WOOD { get; } = new RotatedPillarBlock(
        CreateWoodProperties(MapColor.TERRACOTTA_PINK));

    public static Block STRIPPED_PALE_OAK_LOG { get; } = new RotatedPillarBlock(
        CreateLogProperties(PALE_OAK_PLANKS.GetDefaultMapColor(), PALE_OAK_PLANKS.GetDefaultMapColor()));

    public static Block STRIPPED_PALE_OAK_WOOD { get; } = new RotatedPillarBlock(
        CreateWoodProperties(PALE_OAK_PLANKS.GetDefaultMapColor()));

    public static Block STRIPPED_POPLAR_LOG { get; } = new RotatedPillarBlock(
        CreateLogProperties(MapColor.COLOR_LIGHT_GRAY, MapColor.COLOR_LIGHT_GRAY));

    public static Block STRIPPED_POPLAR_WOOD { get; } = new RotatedPillarBlock(
        CreateWoodProperties(MapColor.COLOR_LIGHT_GRAY));

    public static Block PALE_OAK_STAIRS { get; } = new StairBlock(
        PALE_OAK_PLANKS.DefaultState,
        BlockProperties.OfFullCopy(PALE_OAK_PLANKS));

    public static Block POPLAR_STAIRS { get; } = new StairBlock(
        POPLAR_PLANKS.DefaultState,
        BlockProperties.OfFullCopy(POPLAR_PLANKS));

    public static Block CRIMSON_PLANKS { get; } = new(
        BlockProperties.Of().MapColor(MapColor.CRIMSON_STEM).Strength(2.0f, 3.0f));

    public static Block CRIMSON_SLAB { get; } = new SlabBlock(
        BlockProperties.OfFullCopy(CRIMSON_PLANKS));

    public static Block CRIMSON_STAIRS { get; } = new StairBlock(
        CRIMSON_PLANKS.DefaultState,
        BlockProperties.OfFullCopy(CRIMSON_PLANKS));

    public static Block WARPED_PLANKS { get; } = new(
        BlockProperties.Of().MapColor(MapColor.WARPED_STEM).Strength(2.0f, 3.0f));

    public static Block WARPED_SLAB { get; } = new SlabBlock(
        BlockProperties.OfFullCopy(WARPED_PLANKS));

    public static Block WARPED_STAIRS { get; } = new StairBlock(
        WARPED_PLANKS.DefaultState,
        BlockProperties.OfFullCopy(WARPED_PLANKS));

    public static Block POLISHED_SULFUR { get; } = new(BlockProperties.OfFullCopy(SULFUR));
    public static Block POLISHED_SULFUR_SLAB { get; } = new SlabBlock(
        BlockProperties.OfFullCopy(POLISHED_SULFUR));
    public static Block POLISHED_SULFUR_STAIRS { get; } = new StairBlock(
        POLISHED_SULFUR.DefaultState,
        BlockProperties.OfFullCopy(POLISHED_SULFUR));
    public static Block SULFUR_BRICKS { get; } = new(BlockProperties.OfFullCopy(SULFUR));
    public static Block SULFUR_BRICK_SLAB { get; } = new SlabBlock(
        BlockProperties.OfFullCopy(SULFUR_BRICKS));
    public static Block SULFUR_BRICK_STAIRS { get; } = new StairBlock(
        SULFUR_BRICKS.DefaultState,
        BlockProperties.OfFullCopy(SULFUR_BRICKS));

    public static Block POLISHED_SULFUR_WALL { get; } = new WallBlock(BlockProperties.OfFullCopy(SULFUR));
    public static Block SULFUR_BRICK_WALL { get; } = new WallBlock(BlockProperties.OfFullCopy(SULFUR));

    public static Block POLISHED_CINNABAR { get; } = new(BlockProperties.OfFullCopy(CINNABAR));
    public static Block POLISHED_CINNABAR_SLAB { get; } = new SlabBlock(
        BlockProperties.OfFullCopy(POLISHED_CINNABAR));
    public static Block POLISHED_CINNABAR_STAIRS { get; } = new StairBlock(
        POLISHED_CINNABAR.DefaultState,
        BlockProperties.OfFullCopy(POLISHED_CINNABAR));
    public static Block CINNABAR_BRICKS { get; } = new(BlockProperties.OfFullCopy(CINNABAR));
    public static Block CINNABAR_BRICK_SLAB { get; } = new SlabBlock(
        BlockProperties.OfFullCopy(CINNABAR_BRICKS));
    public static Block CINNABAR_BRICK_STAIRS { get; } = new StairBlock(
        CINNABAR_BRICKS.DefaultState,
        BlockProperties.OfFullCopy(CINNABAR_BRICKS));

    public static Block POLISHED_CINNABAR_WALL { get; } = new WallBlock(BlockProperties.OfFullCopy(CINNABAR));
    public static Block CINNABAR_BRICK_WALL { get; } = new WallBlock(BlockProperties.OfFullCopy(CINNABAR));

    public static Block END_STONE_BRICK_WALL { get; } = new WallBlock(
        BlockProperties.Of().MapColor(MapColor.SAND).RequiresCorrectToolForDrops().Strength(3.0f, 9.0f));

    public static Block DIORITE_WALL { get; } = new WallBlock(
        BlockProperties.Of().MapColor(MapColor.QUARTZ).RequiresCorrectToolForDrops().Strength(1.5f, 6.0f));

    public static Block BLACKSTONE_WALL { get; } = new WallBlock(
        BlockProperties.Of().MapColor(MapColor.COLOR_BLACK).RequiresCorrectToolForDrops().Strength(1.5f, 6.0f));

    public static Block POLISHED_BLACKSTONE_BRICK_WALL { get; } = new WallBlock(
        BlockProperties.Of().MapColor(MapColor.COLOR_BLACK).RequiresCorrectToolForDrops().Strength(1.5f, 6.0f));

    public static Block POLISHED_BLACKSTONE_WALL { get; } = new WallBlock(
        BlockProperties.Of().MapColor(MapColor.COLOR_BLACK).RequiresCorrectToolForDrops().Strength(2.0f, 6.0f));

    public static Block MOSSY_COBBLESTONE_STAIRS { get; } = new StairBlock(
        MOSSY_COBBLESTONE.DefaultState,
        BlockProperties.Of().MapColor(MapColor.STONE).RequiresCorrectToolForDrops().Strength(2.0f, 6.0f));

    public static Block STONE_BRICKS { get; } = new(
        BlockProperties.Of().MapColor(MapColor.STONE).RequiresCorrectToolForDrops().Strength(1.5f, 6.0f));

    public static Block STONE_BRICK_STAIRS { get; } = new StairBlock(
        STONE_BRICKS.DefaultState,
        BlockProperties.Of().MapColor(MapColor.STONE).RequiresCorrectToolForDrops().Strength(1.5f, 6.0f));

    public static Block CRACKED_STONE_BRICKS { get; } = new(
        BlockProperties.Of().MapColor(MapColor.STONE).RequiresCorrectToolForDrops().Strength(1.5f, 6.0f));

    public static Block CHISELED_STONE_BRICKS { get; } = new(
        BlockProperties.Of().MapColor(MapColor.STONE).RequiresCorrectToolForDrops().Strength(1.5f, 6.0f));

    public static Block MOSSY_STONE_BRICKS { get; } = new(
        BlockProperties.Of().MapColor(MapColor.STONE).RequiresCorrectToolForDrops().Strength(1.5f, 6.0f));

    public static Block MOSSY_STONE_BRICK_STAIRS { get; } = new StairBlock(
        MOSSY_STONE_BRICKS.DefaultState,
        BlockProperties.Of().MapColor(MapColor.STONE).RequiresCorrectToolForDrops().Strength(1.5f, 6.0f));

    public static Block END_STONE { get; } = new(
        BlockProperties.Of().MapColor(MapColor.SAND).RequiresCorrectToolForDrops().Strength(3.0f, 9.0f));

    public static Block END_STONE_BRICKS { get; } = new(
        BlockProperties.Of().MapColor(MapColor.SAND).RequiresCorrectToolForDrops().Strength(3.0f, 9.0f));

    public static Block END_STONE_BRICK_STAIRS { get; } = new StairBlock(
        END_STONE_BRICKS.DefaultState,
        BlockProperties.OfFullCopy(END_STONE_BRICKS));

    public static Block END_STONE_BRICK_SLAB { get; } = new SlabBlock(
        BlockProperties.Of().MapColor(MapColor.SAND).RequiresCorrectToolForDrops().Strength(3.0f, 9.0f));

    public static Block QUARTZ_BLOCK { get; } = new(
        BlockProperties.Of().MapColor(MapColor.QUARTZ).RequiresCorrectToolForDrops().Strength(0.8f, 0.8f));

    public static Block QUARTZ_STAIRS { get; } = new StairBlock(
        QUARTZ_BLOCK.DefaultState,
        BlockProperties.OfFullCopy(QUARTZ_BLOCK));

    public static Block CHISELED_QUARTZ_BLOCK { get; } = new(
        BlockProperties.Of().MapColor(MapColor.QUARTZ).RequiresCorrectToolForDrops().Strength(0.8f, 0.8f));

    public static Block QUARTZ_BRICKS { get; } = new(
        BlockProperties.Of().MapColor(MapColor.QUARTZ).RequiresCorrectToolForDrops().Strength(0.8f, 0.8f));

    public static Block SMOOTH_QUARTZ { get; } = new(
        BlockProperties.Of().MapColor(MapColor.QUARTZ).RequiresCorrectToolForDrops().Strength(2.0f, 6.0f));

    public static Block SMOOTH_QUARTZ_STAIRS { get; } = new StairBlock(
        SMOOTH_QUARTZ.DefaultState,
        BlockProperties.OfFullCopy(SMOOTH_QUARTZ));

    public static Block QUARTZ_PILLAR { get; } = new PillarBlock(
        BlockProperties.Of().MapColor(MapColor.QUARTZ).RequiresCorrectToolForDrops().Strength(0.8f, 0.8f));

    public static Block BONE_BLOCK { get; } = new RotatedPillarBlock(
        BlockProperties.Of().MapColor(MapColor.SAND).RequiresCorrectToolForDrops().Strength(2.0f, 2.0f));

    public static Block HAY_BLOCK { get; } = new RotatedPillarBlock(
        BlockProperties.Of().MapColor(MapColor.COLOR_YELLOW).Strength(0.5f, 0.5f));

    public static Block AMETHYST_BLOCK { get; } = new(
        BlockProperties.Of().MapColor(MapColor.COLOR_PURPLE).RequiresCorrectToolForDrops().Strength(1.5f, 1.5f));

    public static Block END_ROD { get; } = new EndRodBlock(
        BlockProperties.Of().MapColor(MapColor.NONE).Strength(0.0f, 0.0f).LightLevel(static _ => 14).NoOcclusion());

    public static Block BOOKSHELF { get; } = new(
        BlockProperties.Of().MapColor(MapColor.WOOD).Strength(1.5f, 1.5f).IgnitedByLava());

    public static Block PURPUR_BLOCK { get; } = new(
        BlockProperties.Of().MapColor(MapColor.COLOR_MAGENTA).RequiresCorrectToolForDrops().Strength(1.5f, 6.0f));

    public static Block PURPUR_STAIRS { get; } = new StairBlock(
        PURPUR_BLOCK.DefaultState,
        BlockProperties.OfFullCopy(PURPUR_BLOCK));

    public static Block PURPUR_PILLAR { get; } = new PillarBlock(
        BlockProperties.Of().MapColor(MapColor.COLOR_MAGENTA).RequiresCorrectToolForDrops().Strength(1.5f, 6.0f));

    public static Block PURPUR_SLAB { get; } = new SlabBlock(
        BlockProperties.Of().MapColor(MapColor.COLOR_MAGENTA).RequiresCorrectToolForDrops().Strength(2.0f, 6.0f));

    public static Block PRISMARINE { get; } = new(
        BlockProperties.Of().MapColor(MapColor.COLOR_CYAN).RequiresCorrectToolForDrops().Strength(1.5f, 6.0f));

    public static Block PRISMARINE_STAIRS { get; } = new StairBlock(
        PRISMARINE.DefaultState,
        BlockProperties.OfFullCopy(PRISMARINE));

    public static Block DARK_PRISMARINE { get; } = new(
        BlockProperties.Of().MapColor(MapColor.DIAMOND).RequiresCorrectToolForDrops().Strength(1.5f, 6.0f));

    public static Block DARK_PRISMARINE_STAIRS { get; } = new StairBlock(
        DARK_PRISMARINE.DefaultState,
        BlockProperties.OfFullCopy(DARK_PRISMARINE));

    public static Block PRISMARINE_BRICKS { get; } = new(
        BlockProperties.Of().MapColor(MapColor.DIAMOND).RequiresCorrectToolForDrops().Strength(1.5f, 6.0f));

    public static Block PRISMARINE_BRICK_STAIRS { get; } = new StairBlock(
        PRISMARINE_BRICKS.DefaultState,
        BlockProperties.OfFullCopy(PRISMARINE_BRICKS));

    public static Block PRISMARINE_SLAB { get; } = new SlabBlock(
        BlockProperties.Of().MapColor(MapColor.COLOR_CYAN).RequiresCorrectToolForDrops().Strength(1.5f, 6.0f));

    public static Block DARK_PRISMARINE_SLAB { get; } = new SlabBlock(
        BlockProperties.Of().MapColor(MapColor.DIAMOND).RequiresCorrectToolForDrops().Strength(1.5f, 6.0f));

    public static Block PRISMARINE_BRICK_SLAB { get; } = new SlabBlock(
        BlockProperties.Of().MapColor(MapColor.DIAMOND).RequiresCorrectToolForDrops().Strength(1.5f, 6.0f));

    public static Block QUARTZ_SLAB { get; } = new SlabBlock(
        BlockProperties.Of().MapColor(MapColor.QUARTZ).RequiresCorrectToolForDrops().Strength(2.0f, 0.8f));

    public static Block SMOOTH_QUARTZ_SLAB { get; } = new SlabBlock(
        BlockProperties.Of().MapColor(MapColor.QUARTZ).RequiresCorrectToolForDrops().Strength(2.0f, 6.0f));

    public static Block POLISHED_BLACKSTONE_BRICK_SLAB { get; } = new SlabBlock(
        BlockProperties.Of().MapColor(MapColor.COLOR_BLACK).RequiresCorrectToolForDrops().Strength(2.0f, 6.0f));

    public static Block NETHERRACK { get; } = new(
        BlockProperties.Of().MapColor(MapColor.NETHER).RequiresCorrectToolForDrops().Strength(0.4f, 0.4f));

    public static Block NETHER_BRICKS { get; } = new(
        BlockProperties.Of().MapColor(MapColor.NETHER).RequiresCorrectToolForDrops().Strength(2.0f, 6.0f));

    public static Block NETHER_BRICK_FENCE { get; } = new FenceBlock(
        BlockProperties.Of().MapColor(MapColor.NETHER).RequiresCorrectToolForDrops()
            .Strength(2.0f, 6.0f).NoOcclusion());

    public static Block NETHER_BRICK_SLAB { get; } = new SlabBlock(
        BlockProperties.OfFullCopy(NETHER_BRICKS));

    public static Block NETHER_BRICK_STAIRS { get; } = new StairBlock(
        NETHER_BRICKS.DefaultState,
        BlockProperties.OfFullCopy(NETHER_BRICKS));

    public static Block CRACKED_NETHER_BRICKS { get; } = new(
        BlockProperties.Of().MapColor(MapColor.NETHER).RequiresCorrectToolForDrops().Strength(2.0f, 6.0f));

    public static Block CHISELED_NETHER_BRICKS { get; } = new(
        BlockProperties.Of().MapColor(MapColor.NETHER).RequiresCorrectToolForDrops().Strength(2.0f, 6.0f));

    public static Block RED_NETHER_BRICKS { get; } = new(
        BlockProperties.Of().MapColor(MapColor.NETHER).RequiresCorrectToolForDrops().Strength(2.0f, 6.0f));

    public static Block RED_NETHER_BRICK_STAIRS { get; } = new StairBlock(
        RED_NETHER_BRICKS.DefaultState,
        BlockProperties.OfFullCopy(RED_NETHER_BRICKS));

    public static Block RED_NETHER_BRICK_SLAB { get; } = new SlabBlock(
        BlockProperties.Of().MapColor(MapColor.NETHER).RequiresCorrectToolForDrops().Strength(2.0f, 6.0f));

    public static Block COBBLED_DEEPSLATE { get; } = new(
        BlockProperties.Of().MapColor(MapColor.DEEPSLATE).RequiresCorrectToolForDrops().Strength(3.5f, 6.0f));

    public static Block COBBLED_DEEPSLATE_STAIRS { get; } = new StairBlock(
        COBBLED_DEEPSLATE.DefaultState,
        BlockProperties.OfFullCopy(COBBLED_DEEPSLATE));

    public static Block CHISELED_DEEPSLATE { get; } = new(
        BlockProperties.Of().MapColor(MapColor.DEEPSLATE).RequiresCorrectToolForDrops().Strength(3.5f, 6.0f));

    public static Block DEEPSLATE_BRICKS { get; } = new(
        BlockProperties.Of().MapColor(MapColor.DEEPSLATE).RequiresCorrectToolForDrops().Strength(3.5f, 6.0f));

    public static Block DEEPSLATE_BRICK_STAIRS { get; } = new StairBlock(
        DEEPSLATE_BRICKS.DefaultState,
        BlockProperties.OfFullCopy(DEEPSLATE_BRICKS));

    public static Block CRACKED_DEEPSLATE_BRICKS { get; } = new(
        BlockProperties.Of().MapColor(MapColor.DEEPSLATE).RequiresCorrectToolForDrops().Strength(3.5f, 6.0f));

    public static Block DEEPSLATE_TILES { get; } = new(
        BlockProperties.Of().MapColor(MapColor.DEEPSLATE).RequiresCorrectToolForDrops().Strength(3.5f, 6.0f));

    public static Block DEEPSLATE_TILE_STAIRS { get; } = new StairBlock(
        DEEPSLATE_TILES.DefaultState,
        BlockProperties.OfFullCopy(DEEPSLATE_TILES));

    public static Block CRACKED_DEEPSLATE_TILES { get; } = new(
        BlockProperties.Of().MapColor(MapColor.DEEPSLATE).RequiresCorrectToolForDrops().Strength(3.5f, 6.0f));

    public static Block POLISHED_DEEPSLATE { get; } = new(
        BlockProperties.Of().MapColor(MapColor.DEEPSLATE).RequiresCorrectToolForDrops().Strength(3.5f, 6.0f));

    public static Block POLISHED_DEEPSLATE_STAIRS { get; } = new StairBlock(
        POLISHED_DEEPSLATE.DefaultState,
        BlockProperties.OfFullCopy(POLISHED_DEEPSLATE));

    public static Block DRIPSTONE_BLOCK { get; } = new(
        BlockProperties.Of().MapColor(MapColor.TERRACOTTA_BROWN).RequiresCorrectToolForDrops().Strength(1.5f, 1.0f));

    public static Block OBSIDIAN { get; } = new(
        BlockProperties.Of().MapColor(MapColor.COLOR_BLACK).RequiresCorrectToolForDrops().Strength(50.0f, 1200.0f));

    public static Block CRYING_OBSIDIAN { get; } = new(
        BlockProperties.Of().MapColor(MapColor.COLOR_PURPLE).RequiresCorrectToolForDrops().Strength(50.0f, 1200.0f)
            .LightLevel(static _ => 10));

    public static Block REINFORCED_DEEPSLATE { get; } = new(
        BlockProperties.Of().MapColor(MapColor.DEEPSLATE).Strength(55.0f, 1200.0f)
            .PushReaction(PushReaction.IMMOVEABLE));

    public static Block BRICKS { get; } = new(
        BlockProperties.Of().MapColor(MapColor.COLOR_RED).RequiresCorrectToolForDrops().Strength(2.0f, 6.0f));

    public static Block BRICK_STAIRS { get; } = new StairBlock(
        BRICKS.DefaultState,
        BlockProperties.OfFullCopy(BRICKS));

    public static Block SMOOTH_STONE { get; } = new(
        BlockProperties.Of().MapColor(MapColor.STONE).RequiresCorrectToolForDrops().Strength(2.0f, 6.0f));

    public static Block MOSS_BLOCK { get; } = new(
        BlockProperties.Of().MapColor(MapColor.COLOR_GREEN).Strength(0.1f, 0.1f));

    public static Block CHISELED_SANDSTONE { get; } = new(
        BlockProperties.Of().MapColor(MapColor.SAND).RequiresCorrectToolForDrops().Strength(0.8f, 0.8f));

    public static Block CUT_SANDSTONE { get; } = new(
        BlockProperties.Of().MapColor(MapColor.SAND).RequiresCorrectToolForDrops().Strength(0.8f, 0.8f));

    public static Block SMOOTH_SANDSTONE { get; } = new(
        BlockProperties.Of().MapColor(MapColor.SAND).RequiresCorrectToolForDrops().Strength(2.0f, 6.0f));

    public static Block SMOOTH_SANDSTONE_STAIRS { get; } = new StairBlock(
        SMOOTH_SANDSTONE.DefaultState,
        BlockProperties.OfFullCopy(SMOOTH_SANDSTONE));

    public static Block CLAY { get; } = new(
        BlockProperties.Of().MapColor(MapColor.CLAY).Strength(0.6f));

    public static Block SOUL_SAND { get; } = new SoulSandBlock(
        BlockProperties.Of().MapColor(MapColor.COLOR_BROWN).Strength(0.5f).SpeedFactor(0.4f));

    public static Block SOUL_SOIL { get; } = new(
        BlockProperties.Of().MapColor(MapColor.COLOR_BROWN).Strength(0.5f));

    private static BlockProperties CreateLiquidProperties(MapColor mapColor)
    {
#pragma warning disable CS0618
        return BlockProperties.Of()
            .MapColor(mapColor)
            .Strength(100.0f)
            .Replaceable()
            .NoCollision()
            .Liquid();
#pragma warning restore CS0618
    }

    internal static void RegisterAll()
    {
        Register("air", AIR);
        Register("void_air", VOID_AIR);
        Register("stone", STONE);
        Register("stone_stairs", STONE_STAIRS);
        Register("dirt", DIRT);
        Register("grass_block", GRASS_BLOCK);
        Register("water", WATER);
        Register("lava", LAVA);

        Register("bedrock", BEDROCK);
        Register("granite", GRANITE);
        Register("granite_slab", GRANITE_SLAB);
        Register("granite_stairs", GRANITE_STAIRS);
        Register("granite_polished", POLISHED_GRANITE);
        Register("granite_polished_stairs", POLISHED_GRANITE_STAIRS);
        Register("granite_polished_slab", POLISHED_GRANITE_SLAB);
        Register("raw_copper_block", RAW_COPPER_BLOCK);
        Register("copper_block", COPPER_BLOCK);
        Register("copper_cut", CUT_COPPER);
        Register("copper_cut_waxed", WAXED_CUT_COPPER);
        Register("copper_cut_waxed_slab", WAXED_CUT_COPPER_SLAB);
        Register("copper_cut_waxed_stairs", WAXED_CUT_COPPER_STAIRS);
        Register("copper_cut_exposed", EXPOSED_CUT_COPPER);
        Register("copper_cut_exposed_waxed", WAXED_EXPOSED_CUT_COPPER);
        Register("copper_cut_exposed_waxed_slab", WAXED_EXPOSED_CUT_COPPER_SLAB);
        Register("copper_cut_exposed_waxed_stairs", WAXED_EXPOSED_CUT_COPPER_STAIRS);
        Register("copper_cut_exposed_slab", EXPOSED_CUT_COPPER_SLAB);
        Register("copper_cut_weathered", WEATHERED_CUT_COPPER);
        Register("copper_cut_weathered_waxed", WAXED_WEATHERED_CUT_COPPER);
        Register("copper_cut_weathered_waxed_slab", WAXED_WEATHERED_CUT_COPPER_SLAB);
        Register("copper_cut_weathered_waxed_stairs", WAXED_WEATHERED_CUT_COPPER_STAIRS);
        Register("copper_cut_oxidized", OXIDIZED_CUT_COPPER);
        Register("copper_cut_oxidized_waxed", WAXED_OXIDIZED_CUT_COPPER);
        Register("copper_cut_oxidized_waxed_slab", WAXED_OXIDIZED_CUT_COPPER_SLAB);
        Register("copper_cut_oxidized_waxed_stairs", WAXED_OXIDIZED_CUT_COPPER_STAIRS);
        Register("copper_cut_oxidized_slab", OXIDIZED_CUT_COPPER_SLAB);
        Register("copper_cut_oxidized_stairs", OXIDIZED_CUT_COPPER_STAIRS);
        Register("copper_cut_weathered_slab", WEATHERED_CUT_COPPER_SLAB);
        Register("copper_cut_weathered_stairs", WEATHERED_CUT_COPPER_STAIRS);
        Register("copper_cut_exposed_stairs", EXPOSED_CUT_COPPER_STAIRS);
        Register("copper_cut_stairs", CUT_COPPER_STAIRS);
        Register("copper_cut_slab", CUT_COPPER_SLAB);
        Register("gravel", GRAVEL);
        Register("coal_block", COAL_BLOCK);
        Register("raw_iron_block", RAW_IRON_BLOCK);
        Register("iron_block", IRON_BLOCK);
        Register("gold_block", GOLD_BLOCK);
        Register("emerald_block", EMERALD_BLOCK);
        Register("raw_gold_block", RAW_GOLD_BLOCK);
        Register("tuff", TUFF);
        Register("tuff_stairs", TUFF_STAIRS);
        Register("powder_snow", POWDER_SNOW);
        Register("sand", SAND);
        Register("sandstone", SANDSTONE);
        Register("sandstone_stairs", SANDSTONE_STAIRS);
        Register("cinnabar", CINNABAR);
        Register("cinnabar_slab", CINNABAR_SLAB);
        Register("cinnabar_stairs", CINNABAR_STAIRS);
        Register("cinnabar_chiseled", CHISELED_CINNABAR);
        Register("sulfur", SULFUR);
        Register("sulfur_slab", SULFUR_SLAB);
        Register("sulfur_stairs", SULFUR_STAIRS);
        Register("sulfur_chiseled", CHISELED_SULFUR);
        Register("coarse_dirt", COARSE_DIRT);
        Register("terracotta", TERRACOTTA);
        Register("deepslate", DEEPSLATE);
        Register("ice", ICE);
        Register("packed_ice", PACKED_ICE);
        Register("blue_ice", BLUE_ICE);
        Register("glowstone", GLOWSTONE);
        Register("shroomlight", SHROOMLIGHT);
        Register("sea_lantern", SEA_LANTERN);
        Register("lantern", LANTERN);
        Register("soul_lantern", SOUL_LANTERN);
        Register("dried_kelp_block", DRIED_KELP_BLOCK);
        Register("glass", GLASS);
        Register("glass_pane", GLASS_PANE);
        Register("glow_lichen", GLOW_LICHEN);
        Register("snow_block", SNOW_BLOCK);
        Register("snow", SNOW);
        Register("mud", MUD);
        Register("mycelium", MYCELIUM);
        Register("podzol", PODZOL);
        Register("calcite", CALCITE);
        Register("deepslate_cobbled", COBBLED_DEEPSLATE);
        Register("deepslate_cobbled_stairs", COBBLED_DEEPSLATE_STAIRS);
        Register("deepslate_chiseled", CHISELED_DEEPSLATE);
        Register("deepslate_bricks", DEEPSLATE_BRICKS);
        Register("deepslate_brick_stairs", DEEPSLATE_BRICK_STAIRS);
        Register("deepslate_bricks_cracked", CRACKED_DEEPSLATE_BRICKS);
        Register("deepslate_tiles", DEEPSLATE_TILES);
        Register("deepslate_tile_stairs", DEEPSLATE_TILE_STAIRS);
        Register("deepslate_tiles_cracked", CRACKED_DEEPSLATE_TILES);
        Register("deepslate_polished", POLISHED_DEEPSLATE);
        Register("deepslate_polished_stairs", POLISHED_DEEPSLATE_STAIRS);
        Register("dripstone_block", DRIPSTONE_BLOCK);
        Register("obsidian", OBSIDIAN);
        Register("crying_obsidian", CRYING_OBSIDIAN);
        Register("deepslate_reinforced", REINFORCED_DEEPSLATE);
        Register("end_stone", END_STONE);
        Register("end_stone_bricks", END_STONE_BRICKS);
        Register("end_stone_brick_stairs", END_STONE_BRICK_STAIRS);
        Register("end_stone_brick_slab", END_STONE_BRICK_SLAB);
        Register("quartz_block", QUARTZ_BLOCK);
        Register("quartz_stairs", QUARTZ_STAIRS);
        Register("quartz_block_chiseled", CHISELED_QUARTZ_BLOCK);
        Register("quartz_bricks", QUARTZ_BRICKS);
        Register("quartz_smooth", SMOOTH_QUARTZ);
        Register("quartz_smooth_stairs", SMOOTH_QUARTZ_STAIRS);
        Register("quartz_pillar", QUARTZ_PILLAR);
        Register("bone_block", BONE_BLOCK);
        Register("hay_block", HAY_BLOCK);
        Register("amethyst_block", AMETHYST_BLOCK);
        Register("end_rod", END_ROD);
        Register("bookshelf", BOOKSHELF);
        Register("purpur_block", PURPUR_BLOCK);
        Register("purpur_stairs", PURPUR_STAIRS);
        Register("purpur_pillar", PURPUR_PILLAR);
        Register("purpur_slab", PURPUR_SLAB);
        Register("prismarine", PRISMARINE);
        Register("prismarine_stairs", PRISMARINE_STAIRS);
        Register("dark_prismarine", DARK_PRISMARINE);
        Register("dark_prismarine_stairs", DARK_PRISMARINE_STAIRS);
        Register("prismarine_bricks", PRISMARINE_BRICKS);
        Register("prismarine_brick_stairs", PRISMARINE_BRICK_STAIRS);
        Register("prismarine_slab", PRISMARINE_SLAB);
        Register("dark_prismarine_slab", DARK_PRISMARINE_SLAB);
        Register("prismarine_brick_slab", PRISMARINE_BRICK_SLAB);
        Register("quartz_slab", QUARTZ_SLAB);
        Register("quartz_smooth_slab", SMOOTH_QUARTZ_SLAB);
        Register("blackstone_polished_brick_slab", POLISHED_BLACKSTONE_BRICK_SLAB);
        Register("netherrack", NETHERRACK);
        Register("nether_bricks", NETHER_BRICKS);
        Register("nether_brick_fence", NETHER_BRICK_FENCE);
        Register("nether_brick_slab", NETHER_BRICK_SLAB);
        Register("nether_brick_stairs", NETHER_BRICK_STAIRS);
        Register("nether_bricks_cracked", CRACKED_NETHER_BRICKS);
        Register("nether_bricks_chiseled", CHISELED_NETHER_BRICKS);
        Register("red_nether_bricks", RED_NETHER_BRICKS);
        Register("red_nether_brick_stairs", RED_NETHER_BRICK_STAIRS);
        Register("red_nether_brick_slab", RED_NETHER_BRICK_SLAB);
        Register("sandstone_chiseled", CHISELED_SANDSTONE);
        Register("sandstone_cut", CUT_SANDSTONE);
        Register("sandstone_smooth", SMOOTH_SANDSTONE);
        Register("sandstone_smooth_stairs", SMOOTH_SANDSTONE_STAIRS);
        Register("moss_block", MOSS_BLOCK);
        Register("bricks", BRICKS);
        Register("brick_stairs", BRICK_STAIRS);
        Register("stone_smooth", SMOOTH_STONE);
        Register("stone_bricks", STONE_BRICKS);
        Register("stone_brick_stairs", STONE_BRICK_STAIRS);
        Register("stone_bricks_cracked", CRACKED_STONE_BRICKS);
        Register("stone_bricks_chiseled", CHISELED_STONE_BRICKS);
        Register("stone_bricks_mossy", MOSSY_STONE_BRICKS);
        Register("stone_bricks_mossy_stairs", MOSSY_STONE_BRICK_STAIRS);
        Register("cobblestone", COBBLESTONE);
        Register("cobblestone_wall", COBBLESTONE_WALL);
        Register("cobblestone_stairs", COBBLESTONE_STAIRS);
        Register("cobblestone_mossy", MOSSY_COBBLESTONE);
        Register("cobblestone_mossy_wall", MOSSY_COBBLESTONE_WALL);
        Register("brick_wall", BRICK_WALL);
        Register("prismarine_wall", PRISMARINE_WALL);
        Register("stone_bricks_mossy_wall", MOSSY_STONE_BRICK_WALL);
        Register("granite_wall", GRANITE_WALL);
        Register("stone_brick_wall", STONE_BRICK_WALL);
        Register("nether_brick_wall", NETHER_BRICK_WALL);
        Register("andesite_wall", ANDESITE_WALL);
        Register("red_nether_brick_wall", RED_NETHER_BRICK_WALL);
        Register("sandstone_wall", SANDSTONE_WALL);
        Register("tuff_wall", TUFF_WALL);
        Register("tuff_polished_wall", POLISHED_TUFF_WALL);
        Register("tuff_brick_wall", TUFF_BRICK_WALL);
        Register("sulfur_wall", SULFUR_WALL);
        Register("cinnabar_wall", CINNABAR_WALL);
        Register("deepslate_cobbled_wall", COBBLED_DEEPSLATE_WALL);
        Register("deepslate_polished_wall", POLISHED_DEEPSLATE_WALL);
        Register("deepslate_tile_wall", DEEPSLATE_TILE_WALL);
        Register("deepslate_brick_wall", DEEPSLATE_BRICK_WALL);
        Register("end_stone_brick_wall", END_STONE_BRICK_WALL);
        Register("diorite_wall", DIORITE_WALL);
        Register("blackstone_wall", BLACKSTONE_WALL);
        Register("blackstone_polished_brick_wall", POLISHED_BLACKSTONE_BRICK_WALL);
        Register("blackstone_polished_wall", POLISHED_BLACKSTONE_WALL);
        Register("cobblestone_mossy_stairs", MOSSY_COBBLESTONE_STAIRS);
        Register("blackstone", BLACKSTONE);
        Register("blackstone_stairs", BLACKSTONE_STAIRS);
        Register("blackstone_gilded", GILDED_BLACKSTONE);
        Register("blackstone_polished", POLISHED_BLACKSTONE);
        Register("blackstone_polished_stairs", POLISHED_BLACKSTONE_STAIRS);
        Register("blackstone_polished_chiseled", CHISELED_POLISHED_BLACKSTONE);
        Register("blackstone_polished_bricks", POLISHED_BLACKSTONE_BRICKS);
        Register("blackstone_polished_brick_stairs", POLISHED_BLACKSTONE_BRICK_STAIRS);
        Register("blackstone_polished_bricks_cracked", CRACKED_POLISHED_BLACKSTONE_BRICKS);
        Register("basalt", BASALT);
        Register("basalt_polished", POLISHED_BASALT);
        Register("basalt_smooth", SMOOTH_BASALT);
        Register("tuff_chiseled", CHISELED_TUFF);
        Register("tuff_bricks_chiseled", CHISELED_TUFF_BRICKS);
        Register("tuff_polished", POLISHED_TUFF);
        Register("tuff_polished_stairs", POLISHED_TUFF_STAIRS);
        Register("tuff_bricks", TUFF_BRICKS);
        Register("tuff_brick_stairs", TUFF_BRICK_STAIRS);
        Register("tuff_slab", TUFF_SLAB);
        Register("tuff_brick_slab", TUFF_BRICK_SLAB);
        Register("tuff_polished_slab", POLISHED_TUFF_SLAB);
        Register("deepslate_cobbled_slab", COBBLED_DEEPSLATE_SLAB);
        Register("deepslate_brick_slab", DEEPSLATE_BRICK_SLAB);
        Register("deepslate_tile_slab", DEEPSLATE_TILE_SLAB);
        Register("deepslate_polished_slab", POLISHED_DEEPSLATE_SLAB);
        Register("brick_slab", BRICK_SLAB);
        Register("stone_slab", STONE_SLAB);
        Register("stone_smooth_slab", SMOOTH_STONE_SLAB);
        Register("sandstone_slab", SANDSTONE_SLAB);
        Register("sandstone_cut_slab", CUT_SANDSTONE_SLAB);
        Register("sandstone_smooth_slab", SMOOTH_SANDSTONE_SLAB);
        Register("diorite_slab", DIORITE_SLAB);
        Register("andesite_polished_slab", POLISHED_ANDESITE_SLAB);
        Register("diorite_polished_slab", POLISHED_DIORITE_SLAB);
        Register("blackstone_slab", BLACKSTONE_SLAB);
        Register("blackstone_polished_slab", POLISHED_BLACKSTONE_SLAB);
        Register("cobblestone_slab", COBBLESTONE_SLAB);
        Register("cobblestone_mossy_slab", MOSSY_COBBLESTONE_SLAB);
        Register("stone_brick_slab", STONE_BRICK_SLAB);
        Register("stone_bricks_mossy_slab", MOSSY_STONE_BRICK_SLAB);
        Register("andesite_slab", ANDESITE_SLAB);
        Register("andesite", ANDESITE);
        Register("andesite_stairs", ANDESITE_STAIRS);
        Register("diorite", DIORITE);
        Register("diorite_stairs", DIORITE_STAIRS);
        Register("andesite_polished", POLISHED_ANDESITE);
        Register("andesite_polished_stairs", POLISHED_ANDESITE_STAIRS);
        Register("diorite_polished", POLISHED_DIORITE);
        Register("diorite_polished_stairs", POLISHED_DIORITE_STAIRS);
        Register("clay", CLAY);
        Register("soul_sand", SOUL_SAND);
        Register("soul_soil", SOUL_SOIL);
        Register("resin_bricks", RESIN_BRICKS);
        Register("resin_bricks_chiseled", CHISELED_RESIN_BRICKS);
        Register("resin_brick_slab", RESIN_BRICK_SLAB);
        Register("resin_brick_stairs", RESIN_BRICK_STAIRS);
        Register("resin_brick_wall", RESIN_BRICK_WALL);
        Register("packed_mud", PACKED_MUD);
        Register("mud_bricks", MUD_BRICKS);
        Register("mud_brick_slab", MUD_BRICK_SLAB);
        Register("mud_brick_stairs", MUD_BRICK_STAIRS);
        Register("mud_brick_wall", MUD_BRICK_WALL);
        Register("oak_log", OAK_LOG);
        Register("oak_wood", OAK_WOOD);
        Register("spruce_log", SPRUCE_LOG);
        Register("spruce_wood", SPRUCE_WOOD);
        Register("birch_log", BIRCH_LOG);
        Register("birch_wood", BIRCH_WOOD);
        Register("jungle_log", JUNGLE_LOG);
        Register("jungle_wood", JUNGLE_WOOD);
        Register("acacia_log", ACACIA_LOG);
        Register("acacia_wood", ACACIA_WOOD);
        Register("dark_oak_log", DARK_OAK_LOG);
        Register("dark_oak_wood", DARK_OAK_WOOD);
        Register("mangrove_log", MANGROVE_LOG);
        Register("mangrove_wood", MANGROVE_WOOD);
        Register("cherry_log", CHERRY_LOG);
        Register("cherry_wood", CHERRY_WOOD);
        Register("crimson_stem", CRIMSON_STEM);
        Register("stripped_crimson_stem", STRIPPED_CRIMSON_STEM);
        Register("warped_stem", WARPED_STEM);
        Register("stripped_warped_stem", STRIPPED_WARPED_STEM);
        Register("oak_leaves", OAK_LEAVES);
        Register("spruce_leaves", SPRUCE_LEAVES);
        Register("birch_leaves", BIRCH_LEAVES);
        Register("jungle_leaves", JUNGLE_LEAVES);
        Register("acacia_leaves", ACACIA_LEAVES);
        Register("dark_oak_leaves", DARK_OAK_LEAVES);
        Register("cherry_leaves", CHERRY_LEAVES);
        Register("pale_oak_leaves", PALE_OAK_LEAVES);
        Register("mangrove_leaves", MANGROVE_LEAVES);
        Register("azalea_leaves", AZALEA_LEAVES);
        Register("flowering_azalea_leaves", FLOWERING_AZALEA_LEAVES);
        Register("red_poplar_leaves", RED_POPLAR_LEAVES);
        Register("orange_poplar_leaves", ORANGE_POPLAR_LEAVES);
        Register("yellow_poplar_leaves", YELLOW_POPLAR_LEAVES);
        Register("oak_planks", OAK_PLANKS);
        Register("oak_slab", OAK_SLAB);
        Register("petrified_oak_slab", PETRIFIED_OAK_SLAB);
        Register("oak_stairs", OAK_STAIRS);
        Register("acacia_planks", ACACIA_PLANKS);
        Register("acacia_slab", ACACIA_SLAB);
        Register("acacia_stairs", ACACIA_STAIRS);
        Register("birch_planks", BIRCH_PLANKS);
        Register("birch_slab", BIRCH_SLAB);
        Register("birch_stairs", BIRCH_STAIRS);
        Register("cherry_planks", CHERRY_PLANKS);
        Register("cherry_slab", CHERRY_SLAB);
        Register("cherry_stairs", CHERRY_STAIRS);
        Register("dark_oak_planks", DARK_OAK_PLANKS);
        Register("dark_oak_slab", DARK_OAK_SLAB);
        Register("dark_oak_stairs", DARK_OAK_STAIRS);
        Register("jungle_planks", JUNGLE_PLANKS);
        Register("jungle_slab", JUNGLE_SLAB);
        Register("jungle_stairs", JUNGLE_STAIRS);
        Register("spruce_planks", SPRUCE_PLANKS);
        Register("spruce_slab", SPRUCE_SLAB);
        Register("spruce_stairs", SPRUCE_STAIRS);
        Register("mangrove_planks", MANGROVE_PLANKS);
        Register("mangrove_slab", MANGROVE_SLAB);
        Register("mangrove_stairs", MANGROVE_STAIRS);
        Register("bamboo_planks", BAMBOO_PLANKS);
        Register("bamboo_slab", BAMBOO_SLAB);
        Register("bamboo_stairs", BAMBOO_STAIRS);
        Register("bamboo_mosaic", BAMBOO_MOSAIC);
        Register("bamboo_mosaic_slab", BAMBOO_MOSAIC_SLAB);
        Register("bamboo_mosaic_stairs", BAMBOO_MOSAIC_STAIRS);
        Register("pale_oak_planks", PALE_OAK_PLANKS);
        Register("pale_oak_slab", PALE_OAK_SLAB);
        Register("poplar_planks", POPLAR_PLANKS);
        Register("poplar_slab", POPLAR_SLAB);
        Register("pale_oak_log", PALE_OAK_LOG);
        Register("pale_oak_wood", PALE_OAK_WOOD);
        Register("poplar_log", POPLAR_LOG);
        Register("poplar_wood", POPLAR_WOOD);
        Register("stripped_oak_log", STRIPPED_OAK_LOG);
        Register("stripped_oak_wood", STRIPPED_OAK_WOOD);
        Register("stripped_spruce_log", STRIPPED_SPRUCE_LOG);
        Register("stripped_spruce_wood", STRIPPED_SPRUCE_WOOD);
        Register("stripped_birch_log", STRIPPED_BIRCH_LOG);
        Register("stripped_birch_wood", STRIPPED_BIRCH_WOOD);
        Register("stripped_jungle_log", STRIPPED_JUNGLE_LOG);
        Register("stripped_jungle_wood", STRIPPED_JUNGLE_WOOD);
        Register("stripped_acacia_log", STRIPPED_ACACIA_LOG);
        Register("stripped_acacia_wood", STRIPPED_ACACIA_WOOD);
        Register("stripped_dark_oak_log", STRIPPED_DARK_OAK_LOG);
        Register("stripped_dark_oak_wood", STRIPPED_DARK_OAK_WOOD);
        Register("stripped_mangrove_log", STRIPPED_MANGROVE_LOG);
        Register("stripped_mangrove_wood", STRIPPED_MANGROVE_WOOD);
        Register("stripped_cherry_log", STRIPPED_CHERRY_LOG);
        Register("stripped_cherry_wood", STRIPPED_CHERRY_WOOD);
        Register("stripped_pale_oak_log", STRIPPED_PALE_OAK_LOG);
        Register("stripped_pale_oak_wood", STRIPPED_PALE_OAK_WOOD);
        Register("stripped_poplar_log", STRIPPED_POPLAR_LOG);
        Register("stripped_poplar_wood", STRIPPED_POPLAR_WOOD);
        Register("bamboo_block", BAMBOO_BLOCK);
        Register("pale_oak_stairs", PALE_OAK_STAIRS);
        Register("poplar_stairs", POPLAR_STAIRS);
        Register("crimson_planks", CRIMSON_PLANKS);
        Register("crimson_slab", CRIMSON_SLAB);
        Register("crimson_stairs", CRIMSON_STAIRS);
        Register("warped_planks", WARPED_PLANKS);
        Register("warped_slab", WARPED_SLAB);
        Register("warped_stairs", WARPED_STAIRS);
        Register("sulfur_polished", POLISHED_SULFUR);
        Register("sulfur_polished_slab", POLISHED_SULFUR_SLAB);
        Register("sulfur_polished_stairs", POLISHED_SULFUR_STAIRS);
        Register("sulfur_bricks", SULFUR_BRICKS);
        Register("sulfur_brick_slab", SULFUR_BRICK_SLAB);
        Register("sulfur_brick_stairs", SULFUR_BRICK_STAIRS);
        Register("sulfur_polished_wall", POLISHED_SULFUR_WALL);
        Register("sulfur_brick_wall", SULFUR_BRICK_WALL);
        Register("cinnabar_polished", POLISHED_CINNABAR);
        Register("cinnabar_polished_slab", POLISHED_CINNABAR_SLAB);
        Register("cinnabar_polished_stairs", POLISHED_CINNABAR_STAIRS);
        Register("cinnabar_bricks", CINNABAR_BRICKS);
        Register("cinnabar_brick_slab", CINNABAR_BRICK_SLAB);
        Register("cinnabar_brick_stairs", CINNABAR_BRICK_STAIRS);
        Register("cinnabar_polished_wall", POLISHED_CINNABAR_WALL);
        Register("cinnabar_brick_wall", CINNABAR_BRICK_WALL);
        Register("iron_bars", IRON_BARS);
        Register("iron_chain", IRON_CHAIN);
        Register("copper_bars", COPPER_BARS);
        Register("copper_exposed_bars", EXPOSED_COPPER_BARS);
        Register("copper_weathered_bars", WEATHERED_COPPER_BARS);
        Register("copper_oxidized_bars", OXIDIZED_COPPER_BARS);
        Register("copper_waxed_bars", WAXED_COPPER_BARS);
        Register("copper_exposed_waxed_bars", WAXED_EXPOSED_COPPER_BARS);
        Register("copper_weathered_waxed_bars", WAXED_WEATHERED_COPPER_BARS);
        Register("copper_oxidized_waxed_bars", WAXED_OXIDIZED_COPPER_BARS);
        Register("copper_chain", COPPER_CHAIN);
        Register("copper_exposed_chain", EXPOSED_COPPER_CHAIN);
        Register("copper_weathered_chain", WEATHERED_COPPER_CHAIN);
        Register("copper_oxidized_chain", OXIDIZED_COPPER_CHAIN);
        Register("copper_waxed_chain", WAXED_COPPER_CHAIN);
        Register("copper_exposed_waxed_chain", WAXED_EXPOSED_COPPER_CHAIN);
        Register("copper_weathered_waxed_chain", WAXED_WEATHERED_COPPER_CHAIN);
        Register("copper_oxidized_waxed_chain", WAXED_OXIDIZED_COPPER_CHAIN);
        Register("copper_grate", COPPER_GRATE);
        Register("copper_exposed_grate", EXPOSED_COPPER_GRATE);
        Register("copper_weathered_grate", WEATHERED_COPPER_GRATE);
        Register("copper_oxidized_grate", OXIDIZED_COPPER_GRATE);
        Register("copper_waxed_grate", WAXED_COPPER_GRATE);
        Register("copper_exposed_waxed_grate", WAXED_EXPOSED_COPPER_GRATE);
        Register("copper_weathered_waxed_grate", WAXED_WEATHERED_COPPER_GRATE);
        Register("copper_oxidized_waxed_grate", WAXED_OXIDIZED_COPPER_GRATE);
        Register("copper_exposed", EXPOSED_COPPER);
        Register("copper_weathered", WEATHERED_COPPER);
        Register("copper_oxidized", OXIDIZED_COPPER);
        Register("copper_waxed_block", WAXED_COPPER_BLOCK);
        Register("copper_exposed_waxed", WAXED_EXPOSED_COPPER);
        Register("copper_weathered_waxed", WAXED_WEATHERED_COPPER);
        Register("copper_oxidized_waxed", WAXED_OXIDIZED_COPPER);
        Register("copper_lantern", COPPER_LANTERN);
        Register("copper_exposed_lantern", EXPOSED_COPPER_LANTERN);
        Register("copper_weathered_lantern", WEATHERED_COPPER_LANTERN);
        Register("copper_oxidized_lantern", OXIDIZED_COPPER_LANTERN);
        Register("copper_waxed_lantern", WAXED_COPPER_LANTERN);
        Register("copper_exposed_waxed_lantern", WAXED_EXPOSED_COPPER_LANTERN);
        Register("copper_weathered_waxed_lantern", WAXED_WEATHERED_COPPER_LANTERN);
        Register("copper_oxidized_waxed_lantern", WAXED_OXIDIZED_COPPER_LANTERN);
        Register("copper_chiseled", CHISELED_COPPER);
        Register("copper_chiseled_exposed", EXPOSED_CHISELED_COPPER);
        Register("copper_chiseled_weathered", WEATHERED_CHISELED_COPPER);
        Register("copper_chiseled_oxidized", OXIDIZED_CHISELED_COPPER);
        Register("copper_chiseled_waxed", WAXED_CHISELED_COPPER);
        Register("copper_chiseled_exposed_waxed", WAXED_EXPOSED_CHISELED_COPPER);
        Register("copper_chiseled_weathered_waxed", WAXED_WEATHERED_CHISELED_COPPER);
        Register("copper_chiseled_oxidized_waxed", WAXED_OXIDIZED_CHISELED_COPPER);
    }

    private static BlockProperties CreateCopperLanternProperties() =>
        BlockProperties.Of()
            .MapColor(MapColor.METAL)
            .ForceSolidOn()
            .Strength(3.5f)
            .LightLevel(static _ => 15)
            .NoOcclusion()
            .PushReaction(PushReaction.DESTROY);

    private static BlockProperties CreateSoulLanternProperties() =>
        CreateCopperLanternProperties().LightLevel(static _ => 10);

    private static BlockProperties CreateLeavesProperties() =>
        CreateLeavesProperties(MapColor.PLANT);

    private static BlockProperties CreateLeavesProperties(MapColor mapColor) =>
        BlockProperties.Of()
            .MapColor(mapColor)
            .Strength(0.2f)
            .RandomTicks()
            .NoOcclusion()
            .IsRedstoneConductor(static (_, _, _) => false)
            .IsSuffocating(static (_, _, _) => false)
            .IsViewBlocking(static (_, _, _, _) => false)
            .IgnitedByLava()
            .PushReaction(PushReaction.DESTROY);

    private static BlockProperties CreateCherryLeavesProperties() =>
        CreateLeavesProperties(MapColor.COLOR_PINK);

    private static BlockProperties CreatePaleOakLeavesProperties() =>
        CreateLeavesProperties(MapColor.METAL);

    private static BlockProperties CreateLogProperties(MapColor sideColor, MapColor endColor) =>
        BlockProperties.Of()
            .MapColor(state =>
                ReferenceEquals(state.GetValue(RotatedPillarBlock.AXIS), Direction.Axis.Y)
                    ? endColor
                    : sideColor)
            .Strength(2.0f)
            .IgnitedByLava();

    private static BlockProperties CreateWoodProperties(MapColor mapColor) =>
        BlockProperties.Of()
            .MapColor(mapColor)
            .Strength(2.0f)
            .IgnitedByLava();

    private static void Register(string path, Block block) =>
        Registry.Register(
            BuiltInRegistries.Block,
            ResourceLocation.FromNamespaceAndPath("asteria", path),
            block);

    private sealed class AirBlock : Block
    {
        public AirBlock(BlockProperties properties)
            : base(properties)
        {
        }

        public override VoxelShape GetShape(BlockState state, BlockGetter level, BlockPos position) =>
            Shapes.Empty();
    }
}
