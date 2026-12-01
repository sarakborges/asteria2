using Asteria.Core;

namespace Asteria.Content.Blocks.StateProperties;

public static class BlockStateProperties
{
    public static readonly EnumProperty<Direction.Axis> AXIS =
        EnumProperty<Direction.Axis>.Create(
            "axis",
            new[] { Direction.Axis.X, Direction.Axis.Y, Direction.Axis.Z },
            static axis => axis.GetName());

    public static readonly EnumProperty<SlabType> SLAB_TYPE =
        EnumProperty<SlabType>.Create("type");

    public static readonly EnumProperty<Direction> HORIZONTAL_FACING =
        EnumProperty<Direction>.Create(
            "facing",
            new[] { Direction.NORTH, Direction.SOUTH, Direction.WEST, Direction.EAST },
            static direction => direction.GetName());

    public static readonly EnumProperty<StairHalf> HALF =
        EnumProperty<StairHalf>.Create("half");

    public static readonly EnumProperty<StairsShape> STAIR_SHAPE =
        EnumProperty<StairsShape>.Create("shape");

    public static readonly BooleanProperty WATERLOGGED =
        BooleanProperty.Create("waterlogged");
}
