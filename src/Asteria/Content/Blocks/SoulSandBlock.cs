using Asteria.Core;
using Asteria.Core.Shapes;
using Asteria.World;

namespace Asteria.Content.Blocks;

/// <summary>
/// Soul sand keeps a full visual and support shape while its collision shape is seven eighths
/// of a block high, matching Minecraft Java 26.3.
/// </summary>
public sealed class SoulSandBlock : Block
{
    private static readonly VoxelShape COLLISION_SHAPE =
        Shapes.Box(0.0, 0.0, 0.0, 1.0, 0.875, 1.0);

    public SoulSandBlock(BlockProperties properties)
        : base(properties)
    {
    }

    public override VoxelShape GetCollisionShape(
        BlockState state,
        BlockGetter level,
        BlockPos position) =>
        COLLISION_SHAPE;

    public override VoxelShape GetBlockSupportShape(
        BlockState state,
        BlockGetter level,
        BlockPos position) =>
        Shapes.Block();
}
