using Asteria.Content.Identifiers;
using Asteria.Content.Registries;

namespace Asteria.Content.Blocks;

/// <summary>
/// Built-in block tags consumed by chunk and terrain systems.
/// Tag values are populated by the registry tag-reload lifecycle.
/// </summary>
public static class BlockTags
{
    public static TagKey<Block> Uncarvable { get; } =
        Create("uncarvable");

    public static TagKey<Block> BlocksMotionInHeightmap { get; } =
        Create("blocks_motion_in_heightmap");

    public static TagKey<Block> BlocksMotionInHeightmapNoLeaves { get; } =
        Create("blocks_motion_in_heightmap_no_leaves");

    public static TagKey<Block> Leaves { get; } =
        Create("leaves");

    public static TagKey<Block> Walls { get; } =
        Create("walls");

    public static TagKey<Block> Bars { get; } =
        Create("bars");

    public static TagKey<Block> Fences { get; } =
        Create("fences");

    public static TagKey<Block> WoodenFences { get; } =
        Create("wooden_fences");

    public static TagKey<Block> BlocksFluidFlow { get; } =
        Create("blocks_fluid_flow");

    public static TagKey<Block> Fire { get; } =
        Create("fire");

    public static TagKey<Block> PreventsNearbyLeafDecay { get; } =
        Create("prevents_nearby_leaf_decay");

    public static TagKey<Block> CannotSupportSnowLayer { get; } =
        Create("cannot_support_snow_layer");

    public static TagKey<Block> SupportOverrideSnowLayer { get; } =
        Create("support_override_snow_layer");

    public static TagKey<Block> Dirt { get; } =
        Create("dirt");

    public static TagKey<Block> GrassBlocks { get; } =
        Create("grass_blocks");

    public static TagKey<Block> MossBlocks { get; } =
        Create("moss_blocks");

    public static TagKey<Block> Mud { get; } =
        Create("mud");

    public static TagKey<Block> SubstrateOverworld { get; } =
        Create("substrate_overworld");

    public static TagKey<Block> SupportsVegetation { get; } =
        Create("supports_vegetation");

    public static TagKey<Block> WallPostOverride { get; } =
        Create("wall_post_override");

    public static TagKey<Block> FallDamageResetting { get; } =
        Create("fall_damage_resetting");

    public static TagKey<Block> CausesSuffocation { get; } =
        Create("causes_suffocation");

    public static TagKey<Block> NeedsStoneTool { get; } =
        Create("needs_stone_tool");

    public static TagKey<Block> NeedsIronTool { get; } =
        Create("needs_iron_tool");

    public static TagKey<Block> NeedsDiamondTool { get; } =
        Create("needs_diamond_tool");

    public static TagKey<Block> IncorrectForWoodenTool { get; } =
        Create("incorrect_for_wooden_tool");

    public static TagKey<Block> IncorrectForGoldTool { get; } =
        Create("incorrect_for_gold_tool");

    public static TagKey<Block> IncorrectForStoneTool { get; } =
        Create("incorrect_for_stone_tool");

    public static TagKey<Block> IncorrectForCopperTool { get; } =
        Create("incorrect_for_copper_tool");

    public static TagKey<Block> IncorrectForIronTool { get; } =
        Create("incorrect_for_iron_tool");

    public static TagKey<Block> IncorrectForDiamondTool { get; } =
        Create("incorrect_for_diamond_tool");

    public static TagKey<Block> IncorrectForNetheriteTool { get; } =
        Create("incorrect_for_netherite_tool");

    private static TagKey<Block> Create(string path) =>
        TagKey<Block>.Create(
            BuiltInRegistries.Block.Key,
            ResourceLocation.FromNamespaceAndPath("asteria", path));
}
