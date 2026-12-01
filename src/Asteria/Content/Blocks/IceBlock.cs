using Asteria.World;

namespace Asteria.Content.Blocks;

/// <summary>
/// Ice light-melting threshold and water/air melt result. Environment attributes and
/// random-tick dispatch are supplied by the local-server simulation layer.
/// </summary>
public sealed class IceBlock : HalfTransparentBlock
{
    public IceBlock(BlockProperties properties)
        : base(properties)
    {
    }

    public bool ShouldMelt(int blockLight, int lightDampening) =>
        blockLight > 11 - lightDampening;

    public BlockState GetMeltResult(bool waterEvaporates) =>
        waterEvaporates
            ? Blocks.AIR.DefaultState
            : Blocks.WATER.DefaultState;
}
