using Asteria.Content.Blocks.StateProperties;
using Asteria.Content.Fluids;
using Asteria.Core;
using Asteria.Core.Shapes;
using Asteria.World;

namespace Asteria.Content.Blocks;

/// <summary>
/// Minecraft Java 26.3 slab state and shape behavior.
/// Placement and item interaction remain outside the current block-content scope.
/// </summary>
public sealed class SlabBlock : Block
{
    public static readonly EnumProperty<SlabType> TYPE = BlockStateProperties.SLAB_TYPE;
    public static readonly BooleanProperty WATERLOGGED = BlockStateProperties.WATERLOGGED;

    private static readonly VoxelShape BOTTOM_SHAPE =
        Shapes.Box(0.0, 0.0, 0.0, 1.0, 0.5, 1.0);

    private static readonly VoxelShape TOP_SHAPE =
        Shapes.Box(0.0, 0.5, 0.0, 1.0, 1.0, 1.0);

    public SlabBlock(BlockProperties properties)
        : base(properties.DynamicShape())
    {
        RegisterDefaultState(
            DefaultState
                .SetValue(TYPE, SlabType.BOTTOM)
                .SetValue(WATERLOGGED, false));
    }

    protected override void CreateBlockStateDefinition(StateDefinitionBuilder builder)
    {
        builder.Add(TYPE);
        builder.Add(WATERLOGGED);
    }

    public override VoxelShape GetShape(BlockState state, BlockGetter level, BlockPos position) =>
        state.GetValue(TYPE) switch
        {
            SlabType.DOUBLE => Shapes.Block(),
            SlabType.TOP => TOP_SHAPE,
            _ => BOTTOM_SHAPE
        };

    public override VoxelShape GetOcclusionShape(BlockState state) =>
        state.GetValue(TYPE) == SlabType.DOUBLE
            ? Shapes.Block()
            : Shapes.Empty();

    public override bool UseShapeForLightOcclusion(BlockState state) =>
        state.GetValue(TYPE) != SlabType.DOUBLE;

    public override FluidState GetFluidState(BlockState state) =>
        state.GetValue(WATERLOGGED)
            ? global::Asteria.Content.Fluids.Fluids.WATER.DefaultFluidState
            : global::Asteria.Content.Fluids.Fluids.EMPTY.DefaultFluidState;
}
