using Asteria.Content.Blocks;
using Asteria.Content.Fluids;
using Asteria.Content.Registries;
using Asteria.Core;
using Asteria.World;

internal static class FenceBlockChecks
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

    private sealed class TestFenceBlock : FenceBlock
    {
        public TestFenceBlock()
            : base(BlockProperties.Of().NoOcclusion(), createIntrusiveRegistryHolder: false)
        {
        }
    }

    private sealed class TestFenceGateBlock : FenceGateBlock
    {
        public TestFenceGateBlock()
            : base(BlockProperties.Of().NoOcclusion(), createIntrusiveRegistryHolder: false)
        {
        }
    }

    public static void Run()
    {
        _ = Blocks.AIR;
        var fence = new TestFenceBlock();
        fence.InitializeStateCaches();
        var gate = new TestFenceGateBlock();
        gate.InitializeStateCaches();

        Require(
            fence.StateDefinition.PossibleStates.Count == 32 &&
            !fence.DefaultState.GetValue(CrossCollisionBlock.NORTH) &&
            !fence.DefaultState.GetValue(CrossCollisionBlock.EAST) &&
            !fence.DefaultState.GetValue(CrossCollisionBlock.SOUTH) &&
            !fence.DefaultState.GetValue(CrossCollisionBlock.WEST) &&
            !fence.DefaultState.GetValue(CrossCollisionBlock.WATERLOGGED),
            "Fences must expose four connection arms and waterlogging with disconnected defaults.");

        VoxelShape post = fence.GetShape(fence.DefaultState, EmptyBlockGetter.Instance, BlockPos.Zero);
        Require(
            NearlyEqual(post.Bounds().MinX, 0.375) &&
            NearlyEqual(post.Bounds().MaxX, 0.625) &&
            NearlyEqual(post.Bounds().MinY, 0.0) &&
            NearlyEqual(post.Bounds().MaxY, 1.5),
            "A disconnected fence must use the 4/16-wide, 24/16-high post.");

        Require(
            fence.GetVisualShape(fence.DefaultState, EmptyBlockGetter.Instance, BlockPos.Zero).IsEmpty,
            "Fence visual shape must remain empty.");

        var level = new TestBlockGetter();
        BlockPos position = BlockPos.Zero;
        level.SetBlockState(position.North(), fence.DefaultState);
        level.SetBlockState(position.East(), gate.DefaultState.SetValue(FenceGateBlock.FACING, Direction.EAST));
        level.SetBlockState(position.South(), Blocks.STONE.DefaultState);
        BlockState placed = fence.CreatePlacementState(level, position, waterlogged: true);
        Require(
            placed.GetValue(CrossCollisionBlock.NORTH) &&
            placed.GetValue(CrossCollisionBlock.EAST) &&
            placed.GetValue(CrossCollisionBlock.SOUTH) &&
            !placed.GetValue(CrossCollisionBlock.WEST) &&
            placed.GetValue(CrossCollisionBlock.WATERLOGGED),
            "Fence placement must connect to fences, aligned gates and sturdy faces.");

        Require(
            fence.UpdateConnection(fence.DefaultState, level, position, Direction.NORTH)
                .GetValue(CrossCollisionBlock.NORTH),
            "Fence neighbour updates must recalculate the affected connection arm.");

        Require(
            ReferenceEquals(
                fence.GetFluidState(placed),
                Fluids.WATER.DefaultFluidState),
            "Waterlogged fences must expose source water.");

        Holder<Block>.Reference stoneHolder = Blocks.STONE.BuiltInRegistryHolder ??
            throw new InvalidOperationException("Stone must have a built-in holder for fence leaf-exception tests.");
        var leavesTag = new[]
        {
            new KeyValuePair<TagKey<Block>, IEnumerable<Holder<Block>>>(
                BlockTags.Leaves,
                new Holder<Block>[] { stoneHolder })
        };
        BuiltInRegistries.Block.PrepareTagReload(leavesTag).Apply();
        try
        {
            Require(
                !fence.AttachesTo(Blocks.STONE.DefaultState, faceSolid: true, Direction.NORTH),
                "Fences must not connect to blocks in the leaves tag solely because their face is sturdy.");
        }
        finally
        {
            BuiltInBlockTags.BindSupportedValues();
        }

        Require(
            fence.AttachesTo(Blocks.STONE.DefaultState, faceSolid: true, Direction.NORTH),
            "Fences must connect to sturdy non-leaf faces.");
    }

    private static bool NearlyEqual(double actual, double expected) =>
        Math.Abs(actual - expected) < 1.0E-6;

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
