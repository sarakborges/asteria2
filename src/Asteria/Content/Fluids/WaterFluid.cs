using Asteria.Content.Blocks;
using BuiltInBlocks = Asteria.Content.Blocks.Blocks;
using Asteria.Core;
using Asteria.World;

namespace Asteria.Content.Fluids;

/// <summary>The source water fluid and shared behavior for flowing water.</summary>
public class WaterFluid : SourceFluid
{
    public override Fluid GetFlowing() => Fluids.FLOWING_WATER;

    public override Fluid GetSource() => Fluids.WATER;

    public override int GetTickDelay(BlockGetter level) => 5;

    public override bool CanBeReplacedWith(
        FluidState state,
        BlockGetter level,
        BlockPos position,
        Fluid other,
        Direction direction) =>
        ReferenceEquals(direction, Direction.DOWN) &&
        other is not WaterFluid;

    protected override bool CanConvertToSource(BlockGetter level) => true;

    public override int GetDropOff(BlockGetter level) => 1;

    public override int GetSlopeFindDistance(BlockGetter level) => 4;

    public override BlockState CreateLegacyBlock(FluidState state) =>
        BuiltInBlocks.WATER.DefaultState.SetValue(
            LiquidBlock.LEVEL,
            FlowingFluid.GetLegacyLevel(state));

    public override bool IsSame(Fluid other) =>
        other is WaterFluid;
}
