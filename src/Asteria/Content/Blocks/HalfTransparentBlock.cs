namespace Asteria.Content.Blocks;

/// <summary>
/// Base behavior for blocks whose light occlusion follows their actual shape.
/// </summary>
public abstract class HalfTransparentBlock : Block
{
    protected HalfTransparentBlock(BlockProperties properties)
        : base(properties)
    {
    }

    public override bool UseShapeForLightOcclusion(BlockState state) => true;
}
