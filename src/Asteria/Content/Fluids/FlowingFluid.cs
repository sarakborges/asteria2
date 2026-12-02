using Asteria.Content.Blocks;
using Asteria.Content.Blocks.StateProperties;
using Asteria.Core;
using Asteria.Core.Shapes;
using Asteria.World;

namespace Asteria.Content.Fluids;

/// <summary>
/// Shared fluid-state model and legacy liquid-block conversion for source and flowing fluids.
/// </summary>
public abstract class FlowingFluid : Fluid
{
    public static readonly BooleanProperty FALLING = BlockStateProperties.FALLING;
    public static readonly IntegerProperty LEVEL = BlockStateProperties.LEVEL_FLOWING;

    protected FlowingFluid()
    {
    }

    protected override void CreateFluidStateDefinition(StateDefinitionBuilder<Fluid, FluidState> builder) =>
        builder.Add(FALLING);

    public abstract Fluid GetFlowing();

    public abstract Fluid GetSource();

    public abstract int GetDropOff(BlockGetter level);

    public abstract int GetSlopeFindDistance(BlockGetter level);

    public abstract BlockState CreateLegacyBlock(FluidState state);

    public FluidState GetFlowing(int amount, bool falling)
    {
        if (amount is < 1 or > FluidState.AmountFull)
            throw new ArgumentOutOfRangeException(nameof(amount), amount, "Flowing fluid amount must be between one and eight.");

        return GetFlowing().DefaultFluidState
            .SetValue(LEVEL, amount)
            .SetValue(FALLING, falling);
    }

    public FluidState GetSource(bool falling = false) =>
        GetSource().DefaultFluidState.SetValue(FALLING, falling);

    public override bool IsSame(Fluid other)
    {
        ArgumentNullException.ThrowIfNull(other);
        return ReferenceEquals(other, GetFlowing()) || ReferenceEquals(other, GetSource());
    }

    public override float GetHeight(FluidState state, BlockGetter level, BlockPos position)
    {
        FluidState above = level.GetFluidState(position.Above());
        return above.Fluid.IsSame(this) ? 1.0f : GetOwnHeight(state);
    }

    public override float GetOwnHeight(FluidState state) =>
        GetAmount(state) / 9.0f;

    public override VoxelShape GetShape(FluidState state, BlockGetter level, BlockPos position)
    {
        float height = GetHeight(state, level, position);
        return height >= 1.0f
            ? Shapes.Block()
            : Shapes.Box(0.0, 0.0, 0.0, 1.0, height, 1.0);
    }

    public static int GetLegacyLevel(FluidState state) =>
        state.IsSource()
            ? 0
            : 8 - Math.Min(state.GetAmount(), 8) + (state.GetValue(FALLING) ? 8 : 0);
}
