using Asteria.Content.Blocks.StateProperties;
using Asteria.Core;

internal static class BlockStatePropertyChecks
{
    public static void Run()
    {
        Require(
            BlockStateProperties.AXIS.PossibleValues.SequenceEqual(
                new[] { Direction.Axis.X, Direction.Axis.Y, Direction.Axis.Z }) &&
            BlockStateProperties.AXIS.PossibleValues.Select(BlockStateProperties.AXIS.GetName)
                .SequenceEqual(new[] { "x", "y", "z" }),
            "Axis values must preserve the 26.3 x/y/z order and serialized names.");

        Require(
            BlockStateProperties.HORIZONTAL_FACING.PossibleValues.SequenceEqual(
                new[] { Direction.NORTH, Direction.SOUTH, Direction.WEST, Direction.EAST }),
            "Horizontal facing values must preserve the 26.3 north/south/west/east order.");

        Require(
            BlockStateProperties.HALF.PossibleValues.SequenceEqual(
                new[] { StairHalf.TOP, StairHalf.BOTTOM }) &&
            BlockStateProperties.HALF.PossibleValues.Select(BlockStateProperties.HALF.GetName)
                .SequenceEqual(new[] { "top", "bottom" }),
            "Stair half values must preserve top/bottom order and serialized names.");

        Require(
            BlockStateProperties.STAIR_SHAPE.PossibleValues.SequenceEqual(new[]
            {
                StairsShape.STRAIGHT,
                StairsShape.INNER_LEFT,
                StairsShape.INNER_RIGHT,
                StairsShape.OUTER_LEFT,
                StairsShape.OUTER_RIGHT
            }) &&
            BlockStateProperties.STAIR_SHAPE.PossibleValues.Select(BlockStateProperties.STAIR_SHAPE.GetName)
                .SequenceEqual(new[] { "straight", "inner_left", "inner_right", "outer_left", "outer_right" }),
            "Stair shape values must preserve the 26.3 straight/inner/outer declaration order.");

        Require(
            BlockStateProperties.AXIS.ValueCount == 3 &&
            BlockStateProperties.HORIZONTAL_FACING.ValueCount == 4 &&
            BlockStateProperties.HALF.ValueCount == 2 &&
            BlockStateProperties.STAIR_SHAPE.ValueCount == 5 &&
            BlockStateProperties.WATERLOGGED.ValueCount == 2,
            "Stair state properties must expose four facings, two halves, five shapes and waterlogged.");

        Require(
            BlockStateProperties.NORTH.Name == "north" &&
            BlockStateProperties.EAST.Name == "east" &&
            BlockStateProperties.SOUTH.Name == "south" &&
            BlockStateProperties.WEST.Name == "west" &&
            BlockStateProperties.NORTH.ValueCount == 2 &&
            BlockStateProperties.EAST.ValueCount == 2 &&
            BlockStateProperties.SOUTH.ValueCount == 2 &&
            BlockStateProperties.WEST.ValueCount == 2,
            "Cross-collision directional properties must use the four vanilla boolean names.");

        Require(
            BlockStateProperties.DOUBLE_BLOCK_HALF.Name == "half" &&
            BlockStateProperties.DOUBLE_BLOCK_HALF.ValueCount == 2,
            "Double-plant halves must use the vanilla enum property.");

        Require(
            BlockStateProperties.FALLING.Name == "falling" &&
            BlockStateProperties.FALLING.ValueCount == 2 &&
            BlockStateProperties.LEVEL_FLOWING.Name == "level" &&
            BlockStateProperties.LEVEL_FLOWING.ValueCount == 8 &&
            BlockStateProperties.LIQUID_LEVEL.Name == "level" &&
            BlockStateProperties.LIQUID_LEVEL.ValueCount == 16,
            "Fluid state properties must expose falling, flow levels one through eight and liquid block levels zero through fifteen.");

        Require(
            BlockStateProperties.LAYERS.Name == "layers" &&
            BlockStateProperties.LAYERS.ValueCount == 8,
            "Snow layers must use the vanilla integer property range 1 through 8.");

        Require(
            BlockStateProperties.DISTANCE.Name == "distance" &&
            BlockStateProperties.DISTANCE.ValueCount == 7 &&
            BlockStateProperties.PERSISTENT.Name == "persistent" &&
            BlockStateProperties.PERSISTENT.ValueCount == 2,
            "Leaves distance and persistence properties must use the vanilla names and ranges.");

        Require(
            BlockStateProperties.OPEN.Name == "open" &&
            BlockStateProperties.IN_WALL.Name == "in_wall" &&
            BlockStateProperties.OPEN.ValueCount == 2 &&
            BlockStateProperties.IN_WALL.ValueCount == 2,
            "Fence-gate open and in-wall properties must use the vanilla boolean names.");

        EnumProperty<WallSide> wallSide = EnumProperty<WallSide>.Create("side");
        Require(
            wallSide.PossibleValues.SequenceEqual(new[] { WallSide.NONE, WallSide.LOW, WallSide.TALL }) &&
            wallSide.PossibleValues.Select(wallSide.GetName)
                .SequenceEqual(new[] { "none", "low", "tall" }),
            "Wall side values must preserve the 26.3 none/low/tall order and serialized names.");

        Require(
            BlockStateProperties.EAST_WALL.Name == "east" &&
            BlockStateProperties.NORTH_WALL.Name == "north" &&
            BlockStateProperties.SOUTH_WALL.Name == "south" &&
            BlockStateProperties.WEST_WALL.Name == "west" &&
            BlockStateProperties.UP.Name == "up" &&
            BlockStateProperties.DOWN.Name == "down" &&
            BlockStateProperties.DOWN.ValueCount == 2 &&
            BlockStateProperties.EAST_WALL.ValueCount == 3 &&
            BlockStateProperties.NORTH_WALL.ValueCount == 3 &&
            BlockStateProperties.SOUTH_WALL.ValueCount == 3 &&
            BlockStateProperties.WEST_WALL.ValueCount == 3 &&
            BlockStateProperties.UP.ValueCount == 2,
            "Wall properties must expose four directional side values and the up boolean with vanilla serialized names.");
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
