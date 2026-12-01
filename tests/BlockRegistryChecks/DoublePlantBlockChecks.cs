using Asteria.Content.Blocks;
using Asteria.Content.Blocks.StateProperties;
using Asteria.Content.Fluids;
using Asteria.Content.Registries;
using Asteria.Core;
using Asteria.World;
using Asteria.World.LevelGen;
using Asteria.World.LevelGen.Noise;
using Asteria.World.LevelGen.Features;
using Asteria.World.Terrain;
using Asteria.World.Chunks;

internal static class DoublePlantBlockChecks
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
        _ = Blocks.AIR;
        var plant = new DoublePlantBlock(
            BlockProperties.Of().NoCollision(),
            createIntrusiveRegistryHolder: false);
        plant.InitializeStateCaches();

        Require(
            plant.StateDefinition.PossibleStates.Count == 2 &&
            plant.DefaultState.GetValue(DoublePlantBlock.HALF) == DoubleBlockHalf.LOWER,
            "Double plants must expose lower and upper states and default to the lower half.");

        var level = new TestBlockGetter();
        BlockPos position = BlockPos.Zero;
        level.SetBlockState(position.Below(), Blocks.STONE.DefaultState);
        Require(
            !plant.CanSurvive(plant.DefaultState, level, position),
            "The lower half must require a supports_vegetation block.");

        Holder<Block>.Reference stoneHolder = Blocks.STONE.BuiltInRegistryHolder ??
            throw new InvalidOperationException("Stone must have a built-in holder for double-plant tests.");
        var supportsVegetation = new[]
        {
            new KeyValuePair<TagKey<Block>, IEnumerable<Holder<Block>>>(
                BlockTags.SupportsVegetation,
                new Holder<Block>[] { stoneHolder })
        };
        BuiltInRegistries.Block.PrepareTagReload(supportsVegetation).Apply();
        try
        {
            Require(
                plant.CanPlaceAt(level, position),
                "A double plant must place when its lower support is valid and the upper position is replaceable.");

            BlockState upper = plant.DefaultState.SetValue(DoublePlantBlock.HALF, DoubleBlockHalf.UPPER);
            Require(
                !plant.CanSurvive(upper, level, position.Above()),
                "The upper half must require a matching lower half directly beneath it.");

            level.SetBlockState(position, plant.DefaultState);
            Require(
                plant.CanSurvive(upper, level, position.Above()),
                "The upper half must survive above the matching lower half.");

            Require(
                plant.UpdateShape(plant.DefaultState, level, position, Direction.UP, upper) == plant.DefaultState &&
                plant.UpdateShape(upper, level, position.Above(), Direction.DOWN, plant.DefaultState) == upper,
                "Matching upper/lower halves must remain connected during vertical neighbour updates.");

            Require(
                plant.UpdateShape(plant.DefaultState, level, position, Direction.UP, Blocks.AIR.DefaultState).IsAir &&
                plant.UpdateShape(upper, level, position.Above(), Direction.DOWN, Blocks.AIR.DefaultState).IsAir,
                "Removing either half must remove the counterpart on its matching vertical face.");
        }
        finally
        {
            BuiltInBlockTags.BindSupportedValues();
        }
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
