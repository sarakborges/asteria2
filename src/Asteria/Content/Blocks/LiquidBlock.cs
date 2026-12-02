using Asteria.Content.Blocks.StateProperties;
using Asteria.Content.Fluids;
using Asteria.Core;
using Asteria.Core.Shapes;
using Asteria.World;

namespace Asteria.Content.Blocks;

/// <summary>
/// A non-colliding block whose legacy level maps to a source or flowing fluid state.
/// </summary>
public sealed class LiquidBlock : Block
{
    public static readonly IntegerProperty LEVEL = BlockStateProperties.LIQUID_LEVEL;

    private readonly FlowingFluid _fluid;

    public LiquidBlock(BlockProperties properties, FlowingFluid fluid)
        : base(properties)
    {
        _fluid = fluid ?? throw new ArgumentNullException(nameof(fluid));
        RegisterDefaultState(DefaultState.SetValue(LEVEL, 0));
    }

    protected override void CreateBlockStateDefinition(StateDefinitionBuilder builder) =>
        builder.Add(LEVEL);

    public override FluidState GetFluidState(BlockState state)
    {
        int level = state.GetValue(LEVEL);
        return level == 0
            ? _fluid.GetSource().DefaultFluidState
            : _fluid.GetFlowing(8 - (level & 7), level >= 8);
    }

    public override RenderShape GetRenderShape(BlockState state) =>
        RenderShape.INVISIBLE;

    public override VoxelShape GetShape(BlockState state, BlockGetter level, BlockPos position) =>
        Shapes.Empty();
}
