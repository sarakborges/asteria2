using Asteria.Content.Blocks;
using Asteria.Content.Fluids;
using Asteria.Content.Materials;
using Asteria.Content.Registries;
using Asteria.Core;
using Asteria.Core.Shapes;
using Asteria.World;
using Asteria.World.Pathfinding;

internal static class SnowLayerBlockChecks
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
        var snow = new SnowLayerBlock(
            BlockProperties.Of().MapColor(MapColor.SNOW).Strength(0.1f).NoOcclusion(),
            createIntrusiveRegistryHolder: false);
        snow.InitializeStateCaches();

        Require(
            snow.StateDefinition.PossibleStates.Count == 8 &&
            snow.DefaultState.GetValue(SnowLayerBlock.LAYERS) == 1,
            "Snow layers must expose eight states and default to one layer.");

        Require(
            Blocks.SNOW is SnowLayerBlock && Blocks.SNOW.IsRandomlyTicking,
            "The registered snow layer block must enable random ticks for light-driven melting.");

        Require(
            Blocks.SNOW.DefaultState.CanBeReplaced(),
            "Snow layers must be replaceable by subsequent world-generation placements.");

        Require(
            Blocks.SNOW.DefaultState.Is(BlockTags.BlocksMotionInHeightmap) &&
            Blocks.SNOW.DefaultState.Is(BlockTags.BlocksMotionInHeightmapNoLeaves),
            "Snow layers must participate in both motion-blocking heightmap tags.");

        for (int layers = 1; layers <= SnowLayerBlock.MAX_HEIGHT; layers++)
        {
            BlockState state = snow.CreatePlacementState(layers);
            double expectedOutline = layers * 2.0 / 16.0;
            double expectedCollision = (layers - 1) * 2.0 / 16.0;
            VoxelShape collision = snow.GetCollisionShape(state, EmptyBlockGetter.Instance, BlockPos.Zero);
            bool collisionMatches = layers == 1
                ? collision.IsEmpty()
                : NearlyEqual(collision.Bounds().MaxY, expectedCollision);
            Require(
                NearlyEqual(snow.GetShape(state, EmptyBlockGetter.Instance, BlockPos.Zero).Bounds().MaxY, expectedOutline) &&
                collisionMatches &&
                NearlyEqual(snow.GetBlockSupportShape(state, EmptyBlockGetter.Instance, BlockPos.Zero).Bounds().MaxY, expectedOutline) &&
                NearlyEqual(snow.GetVisualShape(state, EmptyBlockGetter.Instance, BlockPos.Zero).Bounds().MaxY, expectedOutline),
                $"Snow layer {layers} must use the correct outline, collision and support heights.");
        }

        for (int layers = 1; layers <= 8; layers++)
        {
            BlockState state = snow.CreatePlacementState(layers);
            Require(
                state.IsPathfindable(PathComputationType.LAND) == (layers < SnowLayerBlock.HEIGHT_IMPASSABLE) &&
                !state.IsPathfindable(PathComputationType.WATER) &&
                !state.IsPathfindable(PathComputationType.AIR),
                $"Snow layer {layers} must follow the vanilla land-pathfinding threshold.");
        }

        Require(
            snow.PropagatesSkylightDown(snow.CreatePlacementState(1)) &&
            !snow.PropagatesSkylightDown(snow.CreatePlacementState(8)),
            "Only a full eight-layer snow block may stop downward skylight propagation.");

        Require(
            !snow.ShouldMelt(11) && snow.ShouldMelt(12),
            "Snow layers must melt only when block-light exceeds eleven.");

        Require(
            snow.UseShapeForLightOcclusion(snow.DefaultState) &&
            NearlyEqual(snow.GetShadeBrightness(snow.DefaultState, EmptyBlockGetter.Instance, BlockPos.Zero), 1.0) &&
            NearlyEqual(snow.GetShadeBrightness(snow.CreatePlacementState(8), EmptyBlockGetter.Instance, BlockPos.Zero), 0.2),
            "Snow layers must use shape-based occlusion and full-layer shade brightness.");

        var level = new TestBlockGetter();
        BlockPos position = BlockPos.Zero;
        level.SetBlockState(position.Below(), Blocks.STONE.DefaultState);
        Require(
            snow.CanSurvive(snow.DefaultState, level, position),
            "Snow layers must survive on a sturdy full top face.");

        Require(
            Blocks.MUD.DefaultState.Is(BlockTags.SupportOverrideSnowLayer) &&
            Blocks.SOUL_SAND.DefaultState.Is(BlockTags.SupportOverrideSnowLayer),
            "Mud and soul sand must support snow layers through the override tag.");

        level.SetBlockState(position.Below(), Blocks.MUD.DefaultState);
        Require(
            snow.CanSurvive(snow.DefaultState, level, position),
            "Snow layers must survive on mud even when its collision face is not full.");

        level.SetBlockState(position.Below(), Blocks.COBBLESTONE_WALL.DefaultState);
        Require(
            !snow.CanSurvive(snow.DefaultState, level, position),
            "Snow layers must not survive on a partial wall top face.");

        Require(
            Blocks.ICE.DefaultState.Is(BlockTags.CannotSupportSnowLayer) &&
            Blocks.PACKED_ICE.DefaultState.Is(BlockTags.CannotSupportSnowLayer),
            "Ice and packed ice must belong to cannot_support_snow_layer.");

        level.SetBlockState(position.Below(), Blocks.ICE.DefaultState);
        Require(
            !snow.CanSurvive(snow.DefaultState, level, position),
            "The cannot_support_snow_layer tag must override an otherwise full collision face.");

        level.SetBlockState(position.Below(), snow.CreatePlacementState(8));
        Require(
            snow.CanSurvive(snow.DefaultState, level, position),
            "A full eight-layer snow block must support another snow layer.");

        Holder<Block>.Reference stoneHolder = Blocks.STONE.BuiltInRegistryHolder ??
            throw new InvalidOperationException("Stone must have a built-in holder for snow support tag tests.");
        var cannotSupport = new[]
        {
            new KeyValuePair<TagKey<Block>, IEnumerable<Holder<Block>>>(
                BlockTags.CannotSupportSnowLayer,
                new Holder<Block>[] { stoneHolder })
        };
        BuiltInRegistries.Block.PrepareTagReload(cannotSupport).Apply();
        try
        {
            level.SetBlockState(position.Below(), Blocks.STONE.DefaultState);
            Require(
                !snow.CanSurvive(snow.DefaultState, level, position),
                "The cannot_support_snow_layer tag must override a sturdy top face.");
        }
        finally
        {
            BuiltInBlockTags.BindSupportedValues();
        }

        var supportOverride = new[]
        {
            new KeyValuePair<TagKey<Block>, IEnumerable<Holder<Block>>>(
                BlockTags.SupportOverrideSnowLayer,
                new Holder<Block>[] { Blocks.AIR.BuiltInRegistryHolder! })
        };
        BuiltInRegistries.Block.PrepareTagReload(supportOverride).Apply();
        try
        {
            level.SetBlockState(position.Below(), Blocks.AIR.DefaultState);
            Require(
                snow.CanSurvive(snow.DefaultState, level, position),
                "The support_override_snow_layer tag must allow placement over otherwise unsupported blocks.");
        }
        finally
        {
            BuiltInBlockTags.BindSupportedValues();
        }

        level.SetBlockState(position.Below(), Blocks.AIR.DefaultState);
        Require(
            snow.UpdateShape(snow.DefaultState, level, position).IsAir,
            "Snow layers must be removed by neighbour updates when their support disappears.");

        RequireThrows<ArgumentOutOfRangeException>(
            () => snow.CreatePlacementState(0),
            "Snow layer placement must reject a layer count below one.");
        RequireThrows<ArgumentOutOfRangeException>(
            () => snow.CreatePlacementState(9),
            "Snow layer placement must reject a layer count above eight.");
    }

    private static bool NearlyEqual(double actual, double expected) =>
        Math.Abs(actual - expected) < 1.0E-6;

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }

    private static void RequireThrows<TException>(Action action, string message)
        where TException : Exception
    {
        try
        {
            action();
        }
        catch (TException)
        {
            return;
        }

        throw new InvalidOperationException(message);
    }
}
