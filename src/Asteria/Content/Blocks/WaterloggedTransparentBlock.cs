using Asteria.Content.Blocks.StateProperties;
using Asteria.Content.Fluids;
using Asteria.Core;
using Asteria.World;

namespace Asteria.Content.Blocks;

/// <summary>
/// Transparent block behavior with Minecraft's waterlogged falling-source fluid state.
/// </summary>
public class WaterloggedTransparentBlock : TransparentBlock
{
    public static readonly BooleanProperty WATERLOGGED = BlockStateProperties.WATERLOGGED;

    public WaterloggedTransparentBlock(
        BlockProperties properties,
        bool createIntrusiveRegistryHolder = true)
        : base(properties, createIntrusiveRegistryHolder)
    {
        RegisterDefaultState(DefaultState.SetValue(WATERLOGGED, false));
    }

    protected override void CreateBlockStateDefinition(StateDefinitionBuilder builder)
    {
        builder.Add(WATERLOGGED);
    }

    public override FluidState GetFluidState(BlockState state)
    {
        ArgumentNullException.ThrowIfNull(state);

        return state.GetValue(WATERLOGGED)
            ? global::Asteria.Content.Fluids.Fluids.WATER.GetSource(falling: true)
            : base.GetFluidState(state);
    }

    /// <summary>
    /// Placement adapter for the current runtime, which does not expose BlockPlaceContext.
    /// </summary>
    public BlockState CreatePlacementState(BlockGetter level, BlockPos position)
    {
        ArgumentNullException.ThrowIfNull(level);
        ArgumentNullException.ThrowIfNull(position);

        bool waterlogged = level.GetFluidState(position).Fluid.Is(FluidTags.Water);
        return DefaultState.SetValue(WATERLOGGED, waterlogged);
    }
}
