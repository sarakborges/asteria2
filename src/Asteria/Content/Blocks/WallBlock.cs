using Asteria.Content.Blocks.StateProperties;
using Asteria.Content.Fluids;
using Asteria.World;

namespace Asteria.Content.Blocks;

/// <summary>
/// Minecraft Java 26.3 wall state model. Geometry and neighbour updates are implemented
/// separately so the complete state contract can be validated first.
/// </summary>
public sealed class WallBlock : Block
{
    public static readonly EnumProperty<WallSide> EAST_WALL = BlockStateProperties.EAST_WALL;
    public static readonly EnumProperty<WallSide> NORTH_WALL = BlockStateProperties.NORTH_WALL;
    public static readonly EnumProperty<WallSide> SOUTH_WALL = BlockStateProperties.SOUTH_WALL;
    public static readonly EnumProperty<WallSide> WEST_WALL = BlockStateProperties.WEST_WALL;
    public static readonly BooleanProperty UP = BlockStateProperties.UP;
    public static readonly BooleanProperty WATERLOGGED = BlockStateProperties.WATERLOGGED;

    public WallBlock(BlockProperties properties)
        : this(properties, createIntrusiveRegistryHolder: true)
    {
    }

    internal WallBlock(BlockProperties properties, bool createIntrusiveRegistryHolder)
        : base(properties, createIntrusiveRegistryHolder)
    {
        RegisterDefaultState(
            DefaultState
                .SetValue(UP, true)
                .SetValue(EAST_WALL, WallSide.NONE)
                .SetValue(NORTH_WALL, WallSide.NONE)
                .SetValue(SOUTH_WALL, WallSide.NONE)
                .SetValue(WEST_WALL, WallSide.NONE)
                .SetValue(WATERLOGGED, false));
    }

    protected override void CreateBlockStateDefinition(StateDefinitionBuilder builder)
    {
        builder.Add(UP);
        builder.Add(EAST_WALL);
        builder.Add(NORTH_WALL);
        builder.Add(SOUTH_WALL);
        builder.Add(WEST_WALL);
        builder.Add(WATERLOGGED);
    }

    public override FluidState GetFluidState(BlockState state) =>
        state.GetValue(WATERLOGGED)
            ? global::Asteria.Content.Fluids.Fluids.WATER.DefaultFluidState
            : global::Asteria.Content.Fluids.Fluids.EMPTY.DefaultFluidState;
}
