using Asteria.Content.Blocks;
using Asteria.Content.Fluids;
using Asteria.Content.Registries;
using Asteria.Core;
using Asteria.World;
using Asteria.World.Pathfinding;

internal static class VegetationBlockChecks
{
    private sealed class TestVegetationBlock : VegetationBlock
    {
        public TestVegetationBlock()
            : base(BlockProperties.Of().NoCollision(), createIntrusiveRegistryHolder: false)
        {
        }
    }

    private sealed class CollisionVegetationBlock : VegetationBlock
    {
        public CollisionVegetationBlock()
            : base(BlockProperties.Of(), createIntrusiveRegistryHolder: false)
        {
        }
    }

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
        var vegetation = new TestVegetationBlock();
        vegetation.InitializeStateCaches();
        var level = new TestBlockGetter();
        BlockPos position = BlockPos.Zero;

        Block[] supportedGround =
        [
            Blocks.DIRT,
            Blocks.COARSE_DIRT,
            Blocks.ROOTED_DIRT,
            Blocks.GRASS_BLOCK,
            Blocks.MYCELIUM,
            Blocks.PODZOL,
            Blocks.MOSS_BLOCK,
            Blocks.MUD
        ];
        Require(
            supportedGround.All(block => block.DefaultState.Is(BlockTags.SupportsVegetation)),
            "The built-in supports_vegetation tag must include all registered overworld substrate blocks.");

        Require(
            vegetation.StateDefinition.PossibleStates.Count == 1 &&
            vegetation.PropagatesSkylightDown(vegetation.DefaultState) &&
            vegetation.DefaultState.IsPathfindable(PathComputationType.AIR) &&
            vegetation.DefaultState.IsPathfindable(PathComputationType.LAND),
            "Collisionless vegetation must propagate empty-fluid skylight and use the base non-full-shape LAND pathfinding rule while permitting AIR pathfinding.");
        Require(
            !vegetation.IsPathfindable(vegetation.DefaultState, PathComputationType.WATER),
            "Dry vegetation must not become water-pathfindable through the AIR-specific override.");

        var collisionVegetation = new CollisionVegetationBlock();
        collisionVegetation.InitializeStateCaches();
        Require(
            !collisionVegetation.DefaultState.IsPathfindable(PathComputationType.AIR),
            "Vegetation with collision must not become air-pathfindable.");

        level.SetBlockState(position.Below(), Blocks.STONE.DefaultState);
        Require(
            !vegetation.CanSurvive(vegetation.DefaultState, level, position) &&
            vegetation.UpdateShape(vegetation.DefaultState, level, position).IsAir,
            "Vegetation must require a support block in the supports_vegetation tag.");

        Holder<Block>.Reference stoneHolder = Blocks.STONE.BuiltInRegistryHolder ??
            throw new InvalidOperationException("Stone must have a built-in holder for vegetation support tests.");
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
                vegetation.CanSurvive(vegetation.DefaultState, level, position) &&
                ReferenceEquals(
                    vegetation.UpdateShape(vegetation.DefaultState, level, position),
                    vegetation.DefaultState),
                "Vegetation must survive and remain placed on blocks in supports_vegetation.");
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
