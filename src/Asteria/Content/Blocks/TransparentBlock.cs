using Asteria.Core;
using Asteria.Core.Shapes;
using Asteria.World;

namespace Asteria.Content.Blocks;

/// <summary>
/// Transparent block rendering behavior matching Minecraft Java 26.3.
/// </summary>
public class TransparentBlock : HalfTransparentBlock
{
    protected TransparentBlock(
        BlockProperties properties,
        bool createIntrusiveRegistryHolder = true)
        : base(properties, createIntrusiveRegistryHolder)
    {
    }

    public override VoxelShape GetVisualShape(
        BlockState state,
        BlockGetter level,
        BlockPos position) =>
        Shapes.Empty();

    public override float GetShadeBrightness(
        BlockState state,
        BlockGetter level,
        BlockPos position) =>
        1.0f;

    public override bool PropagatesSkylightDown(BlockState state) => true;
}
