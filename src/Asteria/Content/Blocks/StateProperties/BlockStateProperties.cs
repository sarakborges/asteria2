namespace Asteria.Content.Blocks.StateProperties;

public static class BlockStateProperties
{
    public static readonly EnumProperty<SlabType> SLAB_TYPE =
        EnumProperty<SlabType>.Create("type");

    public static readonly BooleanProperty WATERLOGGED =
        BooleanProperty.Create("waterlogged");
}
