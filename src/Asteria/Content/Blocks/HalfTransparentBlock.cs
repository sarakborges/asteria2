namespace Asteria.Content.Blocks;

/// <summary>
/// Base behavior for blocks whose light occlusion follows their actual shape.
/// </summary>
public abstract class HalfTransparentBlock : Block
{
    protected HalfTransparentBlock(
        BlockProperties properties,
        bool createIntrusiveRegistryHolder = true)
        : base(properties, createIntrusiveRegistryHolder)
    {
    }

    public override bool UseShapeForLightOcclusion(BlockState state) => true;

    public override bool SkipRendering(
        BlockState state,
        BlockState neighborState,
        Asteria.Core.Direction direction)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(neighborState);
        ArgumentNullException.ThrowIfNull(direction);

        return ReferenceEquals(neighborState.Block, this) ||
               base.SkipRendering(state, neighborState, direction);
    }
}
