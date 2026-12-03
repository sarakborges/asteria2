using Asteria.Content.Blocks;
using Asteria.Content.Blocks.StateProperties;
using Asteria.Content.Fluids;
using Asteria.Content.Materials;
using Asteria.Core;
using Asteria.Core.Shapes;
using Asteria.World;

internal static class SlabBlockChecks
{
    public static void Run()
    {
        (Block Block, MapColor Color, float Hardness, float Resistance)[] slabMaterials =
        [
            (Blocks.ANDESITE_SLAB, MapColor.STONE, 1.5f, 6.0f),
            (Blocks.PETRIFIED_OAK_SLAB, MapColor.WOOD, 2.0f, 6.0f),
            (Blocks.END_STONE_BRICK_SLAB, MapColor.SAND, 3.0f, 9.0f),
            (Blocks.CUT_COPPER_SLAB, MapColor.COLOR_ORANGE, 3.0f, 6.0f),
            (Blocks.WAXED_CUT_COPPER_SLAB, MapColor.COLOR_ORANGE, 3.0f, 6.0f),
            (Blocks.EXPOSED_CUT_COPPER_SLAB, MapColor.TERRACOTTA_LIGHT_GRAY, 3.0f, 6.0f),
            (Blocks.WAXED_EXPOSED_CUT_COPPER_SLAB, MapColor.TERRACOTTA_LIGHT_GRAY, 3.0f, 6.0f),
            (Blocks.WEATHERED_CUT_COPPER_SLAB, MapColor.WARPED_STEM, 3.0f, 6.0f),
            (Blocks.WAXED_WEATHERED_CUT_COPPER_SLAB, MapColor.WARPED_STEM, 3.0f, 6.0f),
            (Blocks.OXIDIZED_CUT_COPPER_SLAB, MapColor.WARPED_NYLIUM, 3.0f, 6.0f),
            (Blocks.WAXED_OXIDIZED_CUT_COPPER_SLAB, MapColor.WARPED_NYLIUM, 3.0f, 6.0f),
            (Blocks.PRISMARINE_SLAB, MapColor.COLOR_CYAN, 1.5f, 6.0f),
            (Blocks.DARK_PRISMARINE_SLAB, MapColor.DIAMOND, 1.5f, 6.0f),
            (Blocks.PRISMARINE_BRICK_SLAB, MapColor.DIAMOND, 1.5f, 6.0f),
            (Blocks.QUARTZ_SLAB, MapColor.QUARTZ, 2.0f, 0.8f),
            (Blocks.SMOOTH_QUARTZ_SLAB, MapColor.QUARTZ, 2.0f, 6.0f),
            (Blocks.POLISHED_BLACKSTONE_BRICK_SLAB, MapColor.COLOR_BLACK, 2.0f, 6.0f),
            (Blocks.POLISHED_GRANITE_SLAB, MapColor.DIRT, 1.5f, 6.0f),
            (Blocks.GRANITE_SLAB, MapColor.DIRT, 1.5f, 6.0f),
            (Blocks.PURPUR_SLAB, MapColor.COLOR_MAGENTA, 2.0f, 6.0f),
            (Blocks.TUFF_SLAB, MapColor.TERRACOTTA_GRAY, 1.5f, 6.0f),
            (Blocks.RED_NETHER_BRICK_SLAB, MapColor.NETHER, 2.0f, 6.0f),
            (Blocks.NETHER_BRICK_SLAB, MapColor.NETHER, 2.0f, 6.0f),
            (Blocks.CINNABAR_SLAB, MapColor.COLOR_RED, 1.5f, 6.0f),
            (Blocks.CINNABAR_BRICK_SLAB, MapColor.COLOR_RED, 1.5f, 6.0f),
            (Blocks.POLISHED_CINNABAR_SLAB, MapColor.COLOR_RED, 1.5f, 6.0f),
            (Blocks.SULFUR_SLAB, MapColor.COLOR_YELLOW, 1.5f, 6.0f),
            (Blocks.SULFUR_BRICK_SLAB, MapColor.COLOR_YELLOW, 1.5f, 6.0f),
            (Blocks.POLISHED_SULFUR_SLAB, MapColor.COLOR_YELLOW, 1.5f, 6.0f),
            (Blocks.MUD_BRICK_SLAB, MapColor.TERRACOTTA_LIGHT_GRAY, 1.5f, 3.0f),
            (Blocks.RESIN_BRICK_SLAB, MapColor.TERRACOTTA_ORANGE, 1.5f, 6.0f),
            (Blocks.BAMBOO_MOSAIC_SLAB, MapColor.COLOR_YELLOW, 2.0f, 3.0f),
            (Blocks.POPLAR_SLAB, MapColor.COLOR_LIGHT_GRAY, 2.0f, 3.0f),
            (Blocks.PALE_OAK_SLAB, MapColor.QUARTZ, 2.0f, 3.0f),
            (Blocks.TUFF_BRICK_SLAB, MapColor.TERRACOTTA_GRAY, 1.5f, 6.0f),
            (Blocks.POLISHED_TUFF_SLAB, MapColor.TERRACOTTA_GRAY, 1.5f, 6.0f),
            (Blocks.COBBLED_DEEPSLATE_SLAB, MapColor.DEEPSLATE, 3.5f, 6.0f),
            (Blocks.DEEPSLATE_BRICK_SLAB, MapColor.DEEPSLATE, 3.5f, 6.0f),
            (Blocks.DEEPSLATE_TILE_SLAB, MapColor.DEEPSLATE, 3.5f, 6.0f),
            (Blocks.POLISHED_DEEPSLATE_SLAB, MapColor.DEEPSLATE, 3.5f, 6.0f),
            (Blocks.BRICK_SLAB, MapColor.COLOR_RED, 2.0f, 6.0f),
            (Blocks.STONE_SLAB, MapColor.STONE, 2.0f, 6.0f),
            (Blocks.SMOOTH_STONE_SLAB, MapColor.STONE, 2.0f, 6.0f),
            (Blocks.SANDSTONE_SLAB, MapColor.SAND, 0.8f, 0.8f),
            (Blocks.CUT_SANDSTONE_SLAB, MapColor.SAND, 0.8f, 0.8f),
            (Blocks.SMOOTH_SANDSTONE_SLAB, MapColor.SAND, 2.0f, 6.0f),
            (Blocks.DIORITE_SLAB, MapColor.QUARTZ, 1.5f, 6.0f),
            (Blocks.POLISHED_ANDESITE_SLAB, MapColor.STONE, 1.5f, 6.0f),
            (Blocks.POLISHED_DIORITE_SLAB, MapColor.QUARTZ, 1.5f, 6.0f),
            (Blocks.BLACKSTONE_SLAB, MapColor.COLOR_BLACK, 1.5f, 6.0f),
            (Blocks.POLISHED_BLACKSTONE_SLAB, MapColor.COLOR_BLACK, 1.5f, 6.0f),
            (Blocks.COBBLESTONE_SLAB, MapColor.STONE, 2.0f, 6.0f),
            (Blocks.MOSSY_COBBLESTONE_SLAB, MapColor.STONE, 2.0f, 6.0f),
            (Blocks.STONE_BRICK_SLAB, MapColor.STONE, 1.5f, 6.0f),
            (Blocks.MOSSY_STONE_BRICK_SLAB, MapColor.STONE, 1.5f, 6.0f)
        ];

        foreach ((Block block, MapColor color, float hardness, float resistance) in slabMaterials)
        {
            Require(
                block is SlabBlock &&
                block.StateDefinition.PossibleStates.Count == 6 &&
                ReferenceEquals(block.GetDefaultMapColor(), color) &&
                block.DefaultState.DestroySpeed == hardness &&
                block.DefaultState.RequiresCorrectToolForDrops &&
                block.ExplosionResistance == resistance,
                "Each slab variant must retain its material properties and six shared slab states.");
        }

        (Block Block, MapColor MapColor, bool RequiresTool, bool IgnitedByLava, string Name)[] woodenSlabs =
        [
            (Blocks.BAMBOO_SLAB, MapColor.COLOR_YELLOW, false, true, "Bamboo"),
            (Blocks.OAK_SLAB, MapColor.WOOD, false, true, "Oak"),
            (Blocks.ACACIA_SLAB, MapColor.COLOR_ORANGE, false, true, "Acacia"),
            (Blocks.BIRCH_SLAB, MapColor.SAND, false, true, "Birch"),
            (Blocks.CHERRY_SLAB, MapColor.TERRACOTTA_WHITE, false, true, "Cherry"),
            (Blocks.DARK_OAK_SLAB, MapColor.COLOR_BROWN, false, true, "Dark oak"),
            (Blocks.JUNGLE_SLAB, MapColor.DIRT, false, true, "Jungle"),
            (Blocks.SPRUCE_SLAB, MapColor.PODZOL, false, true, "Spruce"),
            (Blocks.MANGROVE_SLAB, MapColor.COLOR_RED, false, true, "Mangrove"),
            (Blocks.POPLAR_SLAB, MapColor.COLOR_LIGHT_GRAY, false, true, "Poplar"),
            (Blocks.PALE_OAK_SLAB, MapColor.QUARTZ, false, true, "Pale oak"),
            (Blocks.CRIMSON_SLAB, MapColor.CRIMSON_STEM, false, false, "Crimson"),
            (Blocks.WARPED_SLAB, MapColor.WARPED_STEM, false, false, "Warped")
        ];

        foreach ((Block block, MapColor mapColor, bool requiresTool, bool ignitedByLava, string name) in woodenSlabs)
        {
            Require(
                block is SlabBlock &&
                block.StateDefinition.PossibleStates.Count == 6 &&
                ReferenceEquals(block.GetDefaultMapColor(), mapColor) &&
                block.DefaultState.DestroySpeed == 2.0f &&
                block.DefaultState.RequiresCorrectToolForDrops == requiresTool &&
                block.ExplosionResistance == 3.0f &&
                block.Properties.IgnitedByLavaValue == ignitedByLava,
                $"{name} slab must preserve its six states, map color, hardness, resistance, tool requirement and lava ignition.");
        }

        Block slab = Blocks.ANDESITE_SLAB;
        BlockState bottom = slab.DefaultState;
        BlockState top = bottom.SetValue(SlabBlock.TYPE, SlabType.TOP);
        BlockState doubled = bottom.SetValue(SlabBlock.TYPE, SlabType.DOUBLE);
        BlockState waterlogged = bottom.SetValue(SlabBlock.WATERLOGGED, true);

        Require(
            slab.StateDefinition.Properties.Count == 2 &&
            slab.StateDefinition.PossibleStates.Count == 6 &&
            bottom.GetValue(SlabBlock.TYPE) == SlabType.BOTTOM &&
            !bottom.GetValue(SlabBlock.WATERLOGGED),
            "Slabs must expose type and waterlogged properties with six states and a bottom, dry default.");

        Require(
            Shapes.Equal(Shapes.Box(0.0, 0.0, 0.0, 1.0, 0.5, 1.0), bottom.GetShape(EmptyBlockGetter.Instance, BlockPos.Zero)) &&
            Shapes.Equal(Shapes.Box(0.0, 0.5, 0.0, 1.0, 1.0, 1.0), top.GetShape(EmptyBlockGetter.Instance, BlockPos.Zero)) &&
            Shapes.Equal(Shapes.Block(), doubled.GetShape(EmptyBlockGetter.Instance, BlockPos.Zero)),
            "Slab collision shapes must match bottom, top and double variants.");

        Require(
            bottom.OcclusionShape.IsEmpty() &&
            top.OcclusionShape.IsEmpty() &&
            Shapes.Equal(Shapes.Block(), doubled.OcclusionShape) &&
            bottom.UseShapeForLightOcclusion &&
            top.UseShapeForLightOcclusion &&
            !doubled.UseShapeForLightOcclusion,
            "Slab occlusion and light-shape behavior must distinguish half and double states.");

        Require(
            ReferenceEquals(bottom.GetFluidState().Fluid, global::Asteria.Content.Fluids.Fluids.EMPTY) &&
            ReferenceEquals(waterlogged.GetFluidState().Fluid, global::Asteria.Content.Fluids.Fluids.WATER),
            "Waterlogged slabs must contain water; dry slabs must contain the empty fluid.");

        Require(
            ReferenceEquals(slab.GetDefaultMapColor(), MapColor.STONE) &&
            bottom.DestroySpeed == 1.5f &&
            bottom.RequiresCorrectToolForDrops &&
            slab.ExplosionResistance == 6.0f,
            "Andesite slabs must retain the parent material's map color, hardness, resistance and tool requirement.");
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
