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

    public static readonly BooleanProperty NORTH = BooleanProperty.Create("north");

    public static readonly BooleanProperty EAST = BooleanProperty.Create("east");

    public static readonly BooleanProperty SOUTH = BooleanProperty.Create("south");

    public static readonly BooleanProperty WEST = BooleanProperty.Create("west");

    public static readonly EnumProperty<WallSide> EAST_WALL =
        EnumProperty<WallSide>.Create("east");

    public static readonly EnumProperty<WallSide> NORTH_WALL =
        EnumProperty<WallSide>.Create("north");

    public static readonly EnumProperty<WallSide> SOUTH_WALL =
        EnumProperty<WallSide>.Create("south");

    public static readonly EnumProperty<WallSide> WEST_WALL =
        EnumProperty<WallSide>.Create("west");

    public static readonly BooleanProperty UP =
        BooleanProperty.Create("up");

    public static readonly BooleanProperty DOWN =
        BooleanProperty.Create("down");

    public static readonly IntegerProperty DISTANCE = IntegerProperty.Create("distance", 1, 7);

    public static readonly IntegerProperty LAYERS = IntegerProperty.Create("layers", 1, 8);

    public static readonly BooleanProperty FALLING = BooleanProperty.Create("falling");

    public static readonly IntegerProperty LEVEL_FLOWING = IntegerProperty.Create("level", 1, 8);

    public static readonly IntegerProperty LIQUID_LEVEL = IntegerProperty.Create("level", 0, 15);

    public static readonly EnumProperty<DoubleBlockHalf> DOUBLE_BLOCK_HALF =
        EnumProperty<DoubleBlockHalf>.Create("half");

    public static readonly BooleanProperty PERSISTENT = BooleanProperty.Create("persistent");

    public static readonly BooleanProperty OPEN = BooleanProperty.Create("open");

    public static readonly BooleanProperty IN_WALL = BooleanProperty.Create("in_wall");

    public static readonly EnumProperty<StairHalf> HALF =
        EnumProperty<StairHalf>.Create("half");

    public static readonly EnumProperty<StairsShape> STAIR_SHAPE =
        EnumProperty<StairsShape>.Create("shape");

    public static readonly BooleanProperty HANGING = BooleanProperty.Create("hanging");

    public static readonly BooleanProperty WATERLOGGED =
        BooleanProperty.Create("waterlogged");
}
