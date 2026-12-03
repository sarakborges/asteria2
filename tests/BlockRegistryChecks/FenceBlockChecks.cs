using Asteria.Content.Blocks;
using Asteria.Content.Materials;
using Asteria.Content.Fluids;
using Asteria.Content.Registries;
using Asteria.Core;
using Asteria.Core.Shapes;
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

    public static void Run()
    {
        _ = Blocks.AIR;

        FenceBlock registeredFence = Blocks.NETHER_BRICK_FENCE as FenceBlock ??
            throw new InvalidOperationException("Nether brick fence must use FenceBlock.");
        Require(
            registeredFence.StateDefinition.PossibleStates.Count == 32 &&
            ReferenceEquals(registeredFence.GetDefaultMapColor(), MapColor.NETHER) &&
            registeredFence.DefaultState.DestroySpeed == 2.0f &&
            registeredFence.DefaultState.RequiresCorrectToolForDrops &&
            registeredFence.ExplosionResistance == 6.0f &&
            !registeredFence.Properties.IgnitedByLavaValue &&
            registeredFence.Properties.HasCollisionValue &&
            !registeredFence.Properties.CanOccludeValue,
            "Nether brick fence must preserve its 32 connection/waterlogging states, Nether map color, pickaxe drops, 2.0/6.0 strength, fire resistance and non-occluding collision.");

        var fence = new FenceBlock(BlockProperties.Of().NoOcclusion(), createIntrusiveRegistryHolder: false);
        fence.InitializeStateCaches();
        var gate = new FenceGateBlock(BlockProperties.Of().NoOcclusion(), createIntrusiveRegistryHolder: false);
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
            NearlyEqual(post.Bounds().MaxY, 1.0) &&
            NearlyEqual(fence.GetCollisionShape(fence.DefaultState, EmptyBlockGetter.Instance, BlockPos.Zero).Bounds().MaxY, 1.5),
            "A fence must use a 4/16-wide, 16/16-high outline post and a 24/16-high collision post.");

        Require(
            NearlyEqual(
                fence.GetVisualShape(fence.DefaultState, EmptyBlockGetter.Instance, BlockPos.Zero).Bounds().MaxY,
                1.0) &&
            NearlyEqual(fence.GetOcclusionShape(fence.DefaultState).Bounds().MaxY, 1.0),
            "Fence visual and occlusion shapes must use the one-block outline post.");

        var level = new TestBlockGetter();
        BlockPos position = BlockPos.Zero;
        level.SetBlockState(position.North(), Blocks.STONE.DefaultState);
        level.SetBlockState(position.East(), gate.DefaultState.SetValue(FenceGateBlock.FACING, Direction.NORTH));
        level.SetBlockState(position.South(), Blocks.STONE.DefaultState);
        BlockState placed = fence.CreatePlacementState(level, position, waterlogged: true);
        Require(
            placed.GetValue(CrossCollisionBlock.NORTH) &&
            placed.GetValue(CrossCollisionBlock.EAST) &&
            placed.GetValue(CrossCollisionBlock.SOUTH) &&
            !placed.GetValue(CrossCollisionBlock.WEST) &&
            placed.GetValue(CrossCollisionBlock.WATERLOGGED),
            "Fence placement must connect to sturdy faces and aligned gates while preserving waterlogging.");

        VoxelShape connectedOutline = fence.GetShape(placed, level, position);
        VoxelShape connectedOcclusion = fence.GetOcclusionShape(placed);
        Require(
            NearlyEqual(connectedOutline.Bounds().MinX, 0.375) &&
            NearlyEqual(connectedOutline.Bounds().MaxX, 1.0) &&
            NearlyEqual(connectedOutline.Bounds().MinZ, 0.0) &&
            NearlyEqual(connectedOutline.Bounds().MaxZ, 1.0) &&
            NearlyEqual(connectedOcclusion.Bounds().MaxY, 1.0),
            "North, east and south fence arms must reach their connected edges while the disconnected west side retains the post boundary.");

        Require(
            fence.UpdateConnection(fence.DefaultState, level, position, Direction.NORTH)
                .GetValue(CrossCollisionBlock.NORTH),
            "Fence neighbour updates must recalculate the affected connection arm.");

        Require(
            !fence.AttachesTo(
                gate.DefaultState.SetValue(FenceGateBlock.FACING, Direction.EAST),
                faceSolid: false,
                faceTowardFence: Direction.WEST),
            "Fences must not connect to gates whose facing axis is not aligned.");

        Require(
            ReferenceEquals(
                fence.GetFluidState(placed),
                Fluids.WATER.DefaultFluidState),
            "Waterlogged fences must expose source water.");

        Holder<Block>.Reference stoneHolder = Blocks.STONE.BuiltInRegistryHolder ??
            throw new InvalidOperationException("Stone must have a built-in holder for fence connection tests.");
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
                "Fences must not connect to blocks in the leaves tag.");
        }
        finally
        {
            BuiltInBlockTags.BindSupportedValues();
        }

        Require(
            fence.AttachesTo(Blocks.STONE.DefaultState, faceSolid: true, Direction.NORTH),
            "Fences must connect to sturdy blocks outside the leaves tag.");

        Holder<Block>.Reference stoneFenceHolder = Blocks.STONE.BuiltInRegistryHolder ??
            throw new InvalidOperationException("Stone must have a built-in holder for fence-tag tests.");
        var fenceTags = new[]
        {
            new KeyValuePair<TagKey<Block>, IEnumerable<Holder<Block>>>(
                BlockTags.Fences,
                new Holder<Block>[] { stoneFenceHolder }),
            new KeyValuePair<TagKey<Block>, IEnumerable<Holder<Block>>>(
                BlockTags.WoodenFences,
                Array.Empty<Holder<Block>>())
        };
        BuiltInRegistries.Block.PrepareTagReload(fenceTags).Apply();
        try
        {
            Require(
                fence.AttachesTo(Blocks.STONE.DefaultState, faceSolid: false, Direction.NORTH),
                "Fences must connect to another fence in the same non-wooden fence category.");

            var mismatchedFenceTags = new[]
            {
                new KeyValuePair<TagKey<Block>, IEnumerable<Holder<Block>>>(
                    BlockTags.Fences,
                    new Holder<Block>[] { stoneFenceHolder }),
                new KeyValuePair<TagKey<Block>, IEnumerable<Holder<Block>>>(
                    BlockTags.WoodenFences,
                    new Holder<Block>[] { stoneFenceHolder })
            };
            BuiltInRegistries.Block.PrepareTagReload(mismatchedFenceTags).Apply();
            Require(
                !fence.AttachesTo(Blocks.STONE.DefaultState, faceSolid: false, Direction.NORTH),
                "Fences must not connect across wooden and non-wooden fence categories.");
        }
        finally
        {
            BuiltInBlockTags.BindSupportedValues();
        }
    }

    private static bool NearlyEqual(double actual, double expected) =>
        Math.Abs(actual - expected) < 1.0E-6;

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
