using Asteria.Content.Blocks;
using Asteria.Content.Materials;
using Asteria.Core;

internal static class RotatedWoodBlockChecks
{
    public static void Run()
    {
        CheckLog(Blocks.OAK_LOG, MapColor.WOOD, MapColor.PODZOL);
        CheckWood(Blocks.OAK_WOOD, MapColor.WOOD);
        CheckLog(Blocks.SPRUCE_LOG, MapColor.PODZOL, MapColor.COLOR_BROWN);
        CheckWood(Blocks.SPRUCE_WOOD, MapColor.PODZOL);
        CheckLog(Blocks.BIRCH_LOG, MapColor.SAND, MapColor.QUARTZ);
        CheckWood(Blocks.BIRCH_WOOD, MapColor.SAND);
        CheckLog(Blocks.JUNGLE_LOG, MapColor.DIRT, MapColor.PODZOL);
        CheckWood(Blocks.JUNGLE_WOOD, MapColor.DIRT);
        CheckLog(Blocks.ACACIA_LOG, MapColor.COLOR_ORANGE, MapColor.STONE);
        CheckWood(Blocks.ACACIA_WOOD, MapColor.COLOR_GRAY);
        CheckLog(Blocks.DARK_OAK_LOG, MapColor.COLOR_BROWN, MapColor.COLOR_BROWN);
        CheckWood(Blocks.DARK_OAK_WOOD, MapColor.COLOR_BROWN);
        CheckLog(Blocks.MANGROVE_LOG, MapColor.COLOR_RED, MapColor.PODZOL);
        CheckWood(Blocks.MANGROVE_WOOD, MapColor.COLOR_RED);
        CheckLog(Blocks.CHERRY_LOG, MapColor.TERRACOTTA_WHITE, MapColor.TERRACOTTA_GRAY);
        CheckWood(Blocks.CHERRY_WOOD, MapColor.TERRACOTTA_GRAY);
        CheckNetherStem(Blocks.CRIMSON_STEM, MapColor.CRIMSON_STEM);
        CheckNetherStem(Blocks.STRIPPED_CRIMSON_STEM, MapColor.CRIMSON_HYPHAE);
        CheckNetherStem(Blocks.WARPED_STEM, MapColor.WARPED_STEM);
        CheckNetherStem(Blocks.STRIPPED_WARPED_STEM, MapColor.WARPED_HYPHAE);
        CheckLog(Blocks.PALE_OAK_LOG, Blocks.PALE_OAK_PLANKS.GetDefaultMapColor(), MapColor.STONE);
        CheckWood(Blocks.PALE_OAK_WOOD, MapColor.STONE);
        CheckLog(Blocks.POPLAR_LOG, MapColor.COLOR_BROWN, MapColor.COLOR_BROWN);
        CheckWood(Blocks.POPLAR_WOOD, MapColor.COLOR_BROWN);
        CheckLog(Blocks.BAMBOO_BLOCK, MapColor.COLOR_YELLOW, MapColor.PLANT);
        CheckLog(Blocks.STRIPPED_POPLAR_LOG, MapColor.COLOR_LIGHT_GRAY, MapColor.COLOR_LIGHT_GRAY);
        CheckWood(Blocks.STRIPPED_POPLAR_WOOD, MapColor.COLOR_LIGHT_GRAY);
        CheckLog(Blocks.STRIPPED_OAK_LOG, MapColor.WOOD, MapColor.WOOD);
        CheckWood(Blocks.STRIPPED_OAK_WOOD, MapColor.WOOD);
        CheckLog(Blocks.STRIPPED_SPRUCE_LOG, MapColor.PODZOL, MapColor.PODZOL);
        CheckWood(Blocks.STRIPPED_SPRUCE_WOOD, MapColor.PODZOL);
        CheckLog(Blocks.STRIPPED_BIRCH_LOG, MapColor.SAND, MapColor.SAND);
        CheckWood(Blocks.STRIPPED_BIRCH_WOOD, MapColor.SAND);
        CheckLog(Blocks.STRIPPED_JUNGLE_LOG, MapColor.DIRT, MapColor.DIRT);
        CheckWood(Blocks.STRIPPED_JUNGLE_WOOD, MapColor.DIRT);
        CheckLog(Blocks.STRIPPED_ACACIA_LOG, MapColor.COLOR_ORANGE, MapColor.COLOR_ORANGE);
        CheckWood(Blocks.STRIPPED_ACACIA_WOOD, MapColor.COLOR_ORANGE);
        CheckLog(Blocks.STRIPPED_DARK_OAK_LOG, MapColor.COLOR_BROWN, MapColor.COLOR_BROWN);
        CheckWood(Blocks.STRIPPED_DARK_OAK_WOOD, MapColor.COLOR_BROWN);
        CheckLog(Blocks.STRIPPED_MANGROVE_LOG, MapColor.COLOR_RED, MapColor.COLOR_RED);
        CheckWood(Blocks.STRIPPED_MANGROVE_WOOD, MapColor.COLOR_RED);
        CheckLog(Blocks.STRIPPED_CHERRY_LOG, MapColor.TERRACOTTA_WHITE, MapColor.TERRACOTTA_PINK);
        CheckWood(Blocks.STRIPPED_CHERRY_WOOD, MapColor.TERRACOTTA_PINK);
        CheckLog(Blocks.STRIPPED_PALE_OAK_LOG, Blocks.PALE_OAK_PLANKS.GetDefaultMapColor(), Blocks.PALE_OAK_PLANKS.GetDefaultMapColor());
        CheckWood(Blocks.STRIPPED_PALE_OAK_WOOD, Blocks.PALE_OAK_PLANKS.GetDefaultMapColor());
    }

    private static void CheckNetherStem(Block block, MapColor mapColor)
    {
        RotatedPillarBlock pillar = block as RotatedPillarBlock ??
            throw new InvalidOperationException($"{block} must use RotatedPillarBlock.");

        Direction.Axis[] axes = [Direction.Axis.X, Direction.Axis.Y, Direction.Axis.Z];
        Require(
            pillar.StateDefinition.PossibleStates.Count == 3 &&
            axes.All(axis =>
                ReferenceEquals(
                    pillar.Properties.MapColorValue(
                        pillar.DefaultState.SetValue(RotatedPillarBlock.AXIS, axis)),
                    mapColor)) &&
            pillar.Properties.DestroyTimeValue == 2.0f &&
            pillar.Properties.ExplosionResistanceValue == 2.0f &&
            !pillar.DefaultState.RequiresCorrectToolForDrops &&
            !pillar.Properties.IgnitedByLavaValue,
            $"{block} must preserve its uniform nether map color, 2.0 hardness/resistance, and fire resistance.");
    }

    private static void CheckLog(Block block, MapColor sideColor, MapColor endColor)
    {
        RotatedPillarBlock pillar = block as RotatedPillarBlock ??
            throw new InvalidOperationException($"{block} must use RotatedPillarBlock.");

        BlockState x = pillar.DefaultState.SetValue(RotatedPillarBlock.AXIS, Direction.Axis.X);
        BlockState y = pillar.DefaultState.SetValue(RotatedPillarBlock.AXIS, Direction.Axis.Y);
        BlockState z = pillar.DefaultState.SetValue(RotatedPillarBlock.AXIS, Direction.Axis.Z);

        Require(
            pillar.StateDefinition.PossibleStates.Count == 3 &&
            y.GetValue(RotatedPillarBlock.AXIS) == Direction.Axis.Y &&
            ReferenceEquals(pillar.Properties.MapColorValue(x), sideColor) &&
            ReferenceEquals(pillar.Properties.MapColorValue(y), endColor) &&
            ReferenceEquals(pillar.Properties.MapColorValue(z), sideColor),
            $"{block} must use side map color on horizontal axes and end map color on the vertical axis.");

        CheckWoodProperties(pillar, sideColor);
    }

    private static void CheckWood(Block block, MapColor mapColor)
    {
        RotatedPillarBlock pillar = block as RotatedPillarBlock ??
            throw new InvalidOperationException($"{block} must use RotatedPillarBlock.");

        Direction.Axis[] axes = [Direction.Axis.X, Direction.Axis.Y, Direction.Axis.Z];
        Require(
            pillar.StateDefinition.PossibleStates.Count == 3 &&
            axes.All(axis =>
                ReferenceEquals(
                    pillar.Properties.MapColorValue(
                        pillar.DefaultState.SetValue(RotatedPillarBlock.AXIS, axis)),
                    mapColor)),
            $"{block} must preserve its uniform map color across all three axes.");

        CheckWoodProperties(pillar, mapColor);
    }

    private static void CheckWoodProperties(RotatedPillarBlock pillar, MapColor expectedMapColor)
    {
        Require(
            pillar.Properties.DestroyTimeValue == 2.0f &&
            pillar.Properties.ExplosionResistanceValue == 2.0f &&
            pillar.Properties.IgnitedByLavaValue &&
            ReferenceEquals(pillar.Properties.MapColorValue(pillar.DefaultState), expectedMapColor),
            $"{pillar} must preserve 2.0 strength, flammability and its default map color.");
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
