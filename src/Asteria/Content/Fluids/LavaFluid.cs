using Asteria.Core;
using Asteria.Content.Blocks;
using BuiltInBlocks = Asteria.Content.Blocks.Blocks;
using Asteria.World;

namespace Asteria.Content.Fluids;

/// <summary>The source lava fluid and shared behavior for flowing lava.</summary>
public class LavaFluid : SourceFluid
{
    public const int LIGHT_EMISSION = 15;

    public override Fluid GetFlowing() => Fluids.FLOWING_LAVA;

    public override Fluid GetSource() => Fluids.LAVA;

    public override int GetTickDelay(BlockGetter level) => 30;

    public override bool CanBeReplacedWith(
        FluidState state,
        BlockGetter level,
        BlockPos position,
        Fluid other,
        Direction direction) =>
        state.GetHeight(level, position) >= 0.44444445f &&
        other is WaterFluid;

    protected override BlockState? GetReactionState(
        BlockGetter level,
        BlockPos targetPosition,
        BlockState targetBlock,
        FluidState targetFluid,
        Direction direction) =>
        ReferenceEquals(direction, Direction.DOWN) &&
        targetBlock.Block is LiquidBlock &&
        !targetFluid.IsEmpty() &&
        targetFluid.Fluid.IsSame(Fluids.WATER)
            ? BuiltInBlocks.STONE.DefaultState
            : null;

    public override int GetDropOff(BlockGetter level) => 2;

    public override int GetSlopeFindDistance(BlockGetter level) => 2;

    public override BlockState CreateLegacyBlock(FluidState state) =>
        BuiltInBlocks.LAVA.DefaultState.SetValue(
            LiquidBlock.LEVEL,
            FlowingFluid.GetLegacyLevel(state));

    public override bool IsSame(Fluid other) =>
        other is LavaFluid;
}
