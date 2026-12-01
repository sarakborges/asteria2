using Asteria.World;
using Asteria.World.LevelGen;
using Asteria.World.Ticks;

namespace Asteria.Content.Blocks;

/// <summary>
/// Ice light-melting threshold and water/air melt result. Environment attributes and
/// random-tick dispatch are supplied by the local-server simulation layer.
/// </summary>
public sealed class IceBlock : HalfTransparentBlock, IRandomBlockTickHandler
{
    public IceBlock(BlockProperties properties)
        : base(properties)
    {
    }

    public bool ShouldMelt(int blockLight, int lightDampening) =>
        blockLight > 11 - lightDampening;

    public bool ExecuteRandomTick(WorldGenLevel level, RandomBlockTick tick)
    {
        BlockState state = level.GetBlockState(tick.Position);
        if (!ReferenceEquals(state.Block, this) ||
            !ShouldMelt(tick.BlockLight, state.GetLightDampening()))
        {
            return false;
        }

        return level.SetBlock(
            tick.Position,
            GetMeltResult(tick.WaterEvaporates),
            updateFlags: 3);
    }

    public BlockState GetMeltResult(bool waterEvaporates) =>
        waterEvaporates
            ? Blocks.AIR.DefaultState
            : Blocks.WATER.DefaultState;
}
