using Asteria.Content.Blocks;
using Asteria.Content.Fluids;
using Asteria.Content.Registries;
using Asteria.Core;
using Asteria.World;

internal static class FallingBlockChecks
{
    private sealed class TestBlockGetter : BlockGetter
    {
        private readonly Dictionary<long, BlockState> _states = new();
        public int GetHeight() => 384;
        public int GetMinY() => -64;
        public BlockState GetBlockState(BlockPos position) =>
            _states.TryGetValue(position.AsLong(), out BlockState? state)
                ? state
                : Blocks.AIR.DefaultState;
        public FluidState GetFluidState(BlockPos position) => GetBlockState(position).GetFluidState();
        public void SetBlockState(BlockPos position, BlockState state) => _states[position.AsLong()] = state;
    }

    public static void Run()
    {
        Require(
            Blocks.SAND is SandBlock &&
            Blocks.GRAVEL is ColoredFallingBlock,
            "Sand and gravel must use the FallingBlock hierarchy.");

        Require(
            FallingBlock.IsFree(Blocks.AIR.DefaultState) &&
            FallingBlock.IsFree(Blocks.WATER.DefaultState) &&
            FallingBlock.IsFree(Blocks.LAVA.DefaultState) &&
            Blocks.SAND is FallingBlock sand && !FallingBlock.IsFree(sand.DefaultState) &&
            Blocks.GRAVEL is FallingBlock gravel && !FallingBlock.IsFree(gravel.DefaultState),
            "Air and liquids must be fall-through states while sand and gravel remain solid supports.");

        var level = new TestBlockGetter();
        BlockPos position = new(0, 10, 0);
        var fallingSand = (FallingBlock)Blocks.SAND;
        level.SetBlockState(position, Blocks.SAND.DefaultState);
        Require(
            fallingSand.ShouldFall(level, position),
            "Sand must fall when the block below is free.");

        level.SetBlockState(position.Below(), Blocks.STONE.DefaultState);
        Require(
            !fallingSand.ShouldFall(level, position),
            "Sand must remain supported by a solid block.");

        level.SetBlockState(position.Below(), Blocks.COBBLESTONE_WALL.DefaultState);
        Require(
            !fallingSand.ShouldFall(level, position),
            "Non-replaceable partial collision blocks such as walls must support falling blocks.");

        level.SetBlockState(position.Below(), Blocks.AIR.DefaultState);
        level.SetBlockState(new BlockPos(0, 3, 0), Blocks.STONE.DefaultState);
        BlockPos landingPosition = GravitySupport.FindLandingPosition(level, position);
        Require(
            landingPosition.GetY() == 4,
            "Gravity support must find the first free position above the lowest solid support.");

        level.SetBlockState(position.Below(), Blocks.WATER.DefaultState);
        Require(
            GravitySupport.ShouldFall(level, position),
            "Liquid blocks must not support falling blocks.");

        level.SetBlockState(position.Below(), Blocks.STONE.DefaultState);
        Require(
            GravitySupport.FindLandingPosition(level, position).GetY() == position.GetY(),
            "A solid block directly below must keep a gravity block at its current position.");

        Require(
            fallingSand.GetDelayAfterPlace() == 2 &&
            fallingSand.GetDustColor(Blocks.SAND.DefaultState, level, position) == 14406560 &&
            ((FallingBlock)Blocks.GRAVEL).GetDustColor(Blocks.GRAVEL.DefaultState, level, position) == -8356741,
            "Falling blocks must preserve the vanilla delay and material dust colors.");

        level.SetBlockState(position.Below(), Blocks.STONE.DefaultState);
        Holder<Block>.Reference stoneHolder = Blocks.STONE.BuiltInRegistryHolder ??
            throw new InvalidOperationException("Stone must have a built-in holder for fire-tag tests.");
        var fireTag = new[]
        {
            new KeyValuePair<TagKey<Block>, IEnumerable<Holder<Block>>>(
                BlockTags.Fire,
                new Holder<Block>[] { stoneHolder })
        };
        BuiltInRegistries.Block.PrepareTagReload(fireTag).Apply();
        try
        {
            Require(
                fallingSand.ShouldFall(level, position),
                "Blocks in the fire tag must be considered free for falling-block checks.");
        }
        finally
        {
            BuiltInBlockTags.BindSupportedValues();
        }

        BlockPos minimumPosition = new(0, level.GetMinY() - 1, 0);
        level.SetBlockState(minimumPosition, Blocks.SAND.DefaultState);
        Require(
            !fallingSand.ShouldFall(level, minimumPosition),
            "Falling blocks must not attempt to move below the world's minimum Y.");
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
