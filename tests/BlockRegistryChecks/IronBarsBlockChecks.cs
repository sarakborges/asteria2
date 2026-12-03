using Asteria.Content.Blocks;
using Asteria.Content.Materials;
using Asteria.Content.Fluids;
using Asteria.Content.Registries;
using Asteria.Core;
using Asteria.Core.Shapes;
using Asteria.World;

internal static class IronBarsBlockChecks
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
        IronBarsBlock glassPane = Blocks.GLASS_PANE as IronBarsBlock ??
            throw new InvalidOperationException("Glass pane must reuse IronBarsBlock.");
        BlockState glassPaneState = glassPane.DefaultState;
        BlockState waterloggedGlassPane = glassPaneState.SetValue(CrossCollisionBlock.WATERLOGGED, true);
        Require(
            glassPane.StateDefinition.PossibleStates.Count == 32 &&
            !glassPaneState.GetValue(CrossCollisionBlock.NORTH) &&
            !glassPaneState.GetValue(CrossCollisionBlock.EAST) &&
            !glassPaneState.GetValue(CrossCollisionBlock.SOUTH) &&
            !glassPaneState.GetValue(CrossCollisionBlock.WEST) &&
            !glassPaneState.GetValue(CrossCollisionBlock.WATERLOGGED) &&
            ReferenceEquals(glassPane.GetDefaultMapColor(), MapColor.NONE) &&
            glassPaneState.DestroySpeed == 0.3f &&
            glassPane.ExplosionResistance == 0.3f &&
            !glassPaneState.RequiresCorrectToolForDrops &&
            !glassPane.Properties.IgnitedByLavaValue &&
            glassPane.Properties.HasCollisionValue &&
            !glassPane.Properties.CanOccludeValue &&
            ReferenceEquals(waterloggedGlassPane.GetFluidState(), Fluids.WATER.DefaultFluidState) &&
            glassPane.AttachesTo(Blocks.IRON_BARS.DefaultState, faceSolid: false) &&
            ((IronBarsBlock)Blocks.IRON_BARS).AttachesTo(glassPaneState, faceSolid: false),
            "Glass pane must retain its 32 directional/waterlogged states, NONE map color, 0.3 material strength, partial collision, and iron-bar connections.");

        var bars = new IronBarsBlock(
            BlockProperties.Of().NoOcclusion(),
            createIntrusiveRegistryHolder: false);
        bars.InitializeStateCaches();

        Require(
            bars.StateDefinition.PossibleStates.Count == 32,
            "Iron bars must expose four directional booleans and waterlogging.");

        IronBarsBlock copperBars = Blocks.COPPER_BARS as IronBarsBlock ??
            throw new InvalidOperationException("Copper bars must reuse the vanilla iron-bars connection block.");
        IronBarsBlock exposedCopperBars = Blocks.EXPOSED_COPPER_BARS as IronBarsBlock ??
            throw new InvalidOperationException("Exposed copper bars must reuse the vanilla iron-bars connection block.");
        IronBarsBlock weatheredCopperBars = Blocks.WEATHERED_COPPER_BARS as IronBarsBlock ??
            throw new InvalidOperationException("Weathered copper bars must reuse the vanilla iron-bars connection block.");
        IronBarsBlock oxidizedCopperBars = Blocks.OXIDIZED_COPPER_BARS as IronBarsBlock ??
            throw new InvalidOperationException("Oxidized copper bars must reuse the vanilla iron-bars connection block.");
        IronBarsBlock waxedCopperBars = Blocks.WAXED_COPPER_BARS as IronBarsBlock ??
            throw new InvalidOperationException("Waxed copper bars must reuse the vanilla iron-bars connection block.");
        IronBarsBlock waxedExposedCopperBars = Blocks.WAXED_EXPOSED_COPPER_BARS as IronBarsBlock ??
            throw new InvalidOperationException("Waxed exposed copper bars must reuse the vanilla iron-bars connection block.");
        IronBarsBlock waxedWeatheredCopperBars = Blocks.WAXED_WEATHERED_COPPER_BARS as IronBarsBlock ??
            throw new InvalidOperationException("Waxed weathered copper bars must reuse the vanilla iron-bars connection block.");
        IronBarsBlock waxedOxidizedCopperBars = Blocks.WAXED_OXIDIZED_COPPER_BARS as IronBarsBlock ??
            throw new InvalidOperationException("Waxed oxidized copper bars must reuse the vanilla iron-bars connection block.");
        Require(
            copperBars.StateDefinition.PossibleStates.Count == 32 &&
            exposedCopperBars.StateDefinition.PossibleStates.Count == 32 &&
            weatheredCopperBars.StateDefinition.PossibleStates.Count == 32 &&
            oxidizedCopperBars.StateDefinition.PossibleStates.Count == 32 &&
            waxedCopperBars.StateDefinition.PossibleStates.Count == 32 &&
            waxedExposedCopperBars.StateDefinition.PossibleStates.Count == 32 &&
            waxedWeatheredCopperBars.StateDefinition.PossibleStates.Count == 32 &&
            waxedOxidizedCopperBars.StateDefinition.PossibleStates.Count == 32 &&
            ReferenceEquals(
                exposedCopperBars.DefaultState.SetValue(CrossCollisionBlock.WATERLOGGED, true).GetFluidState(),
                Fluids.WATER.DefaultFluidState),
            "Copper bars must preserve the directional and waterlogged state contract.");
        Require(
            !bars.DefaultState.GetValue(CrossCollisionBlock.NORTH) &&
            !bars.DefaultState.GetValue(CrossCollisionBlock.EAST) &&
            !bars.DefaultState.GetValue(CrossCollisionBlock.SOUTH) &&
            !bars.DefaultState.GetValue(CrossCollisionBlock.WEST),
            "Iron bars must default to four disconnected arms.");

        var expectedBounds = new Dictionary<Direction, (double MinX, double MaxX, double MinZ, double MaxZ)>
        {
            [Direction.NORTH] = (0.4375, 0.5625, 0.0, 0.5625),
            [Direction.EAST] = (0.4375, 1.0, 0.4375, 0.5625),
            [Direction.SOUTH] = (0.4375, 0.5625, 0.4375, 1.0),
            [Direction.WEST] = (0.0, 0.5625, 0.4375, 0.5625)
        };
        foreach (var (direction, bounds) in expectedBounds)
        {
            BlockState connected = bars.DefaultState.SetValue(
                CrossCollisionBlock.PROPERTY_BY_DIRECTION[direction],
                true);
            var actual = bars.GetShape(connected, EmptyBlockGetter.Instance, BlockPos.Zero).Bounds();
            Require(
                NearlyEqual(actual.MinX, bounds.MinX) &&
                NearlyEqual(actual.MaxX, bounds.MaxX) &&
                NearlyEqual(actual.MinZ, bounds.MinZ) &&
                NearlyEqual(actual.MaxZ, bounds.MaxZ) &&
                NearlyEqual(actual.MaxY, 1.0),
                $"The {direction} iron-bar arm must preserve the 2/16 width and 8/16 reach.");
        }

        BlockState directional = bars.DefaultState
            .SetValue(CrossCollisionBlock.NORTH, true)
            .SetValue(CrossCollisionBlock.EAST, true);
        BlockState mirrored = directional.Mirror(Mirror.LEFT_RIGHT);
        Require(
            mirrored.GetValue(CrossCollisionBlock.SOUTH) &&
            mirrored.GetValue(CrossCollisionBlock.EAST) &&
            !mirrored.GetValue(CrossCollisionBlock.NORTH),
            "Left-right mirroring must exchange north/south iron-bar arms.");

        BlockState waterlogged = bars.DefaultState.SetValue(CrossCollisionBlock.WATERLOGGED, true);
        Require(
            ReferenceEquals(waterlogged.GetFluidState(), Fluids.WATER.DefaultFluidState) &&
            bars.GetVisualShape(bars.DefaultState, EmptyBlockGetter.Instance, BlockPos.Zero).IsEmpty(),
            "Iron bars must expose water when waterlogged and an empty visual shape.");

        BlockPos position = BlockPos.Zero;
        var level = new TestBlockGetter();
        level.SetBlockState(position.North(), Blocks.STONE.DefaultState);
        BlockState placed = bars.CreatePlacementState(level, position, waterlogged: true);
        Require(
            placed.GetValue(CrossCollisionBlock.NORTH) &&
            placed.GetValue(CrossCollisionBlock.WATERLOGGED),
            "Placement must connect to a sturdy north face and preserve waterlogging.");

        BlockState updated = bars.UpdateConnection(
            bars.DefaultState,
            level,
            position,
            Direction.NORTH);
        Require(
            updated.GetValue(CrossCollisionBlock.NORTH),
            "Horizontal neighbour updates must recalculate the matching iron-bar arm.");

        BlockState unchangedVertical = bars.UpdateShape(
            bars.DefaultState,
            level,
            position,
            Direction.UP);
        Require(
            ReferenceEquals(unchangedVertical, bars.DefaultState),
            "Vertical neighbour updates must leave directional iron-bar connections unchanged.");

        Require(
            bars.AttachesTo(Blocks.STONE.DefaultState, faceSolid: true) &&
            !bars.AttachesTo(Blocks.STONE.DefaultState, faceSolid: false) &&
            bars.AttachesTo(Blocks.IRON_BARS.DefaultState, faceSolid: false) &&
            bars.AttachesTo(Blocks.COPPER_BARS.DefaultState, faceSolid: false) &&
            bars.AttachesTo(Blocks.EXPOSED_COPPER_BARS.DefaultState, faceSolid: false) &&
            bars.AttachesTo(Blocks.WEATHERED_COPPER_BARS.DefaultState, faceSolid: false) &&
            bars.AttachesTo(Blocks.OXIDIZED_COPPER_BARS.DefaultState, faceSolid: false) &&
            bars.AttachesTo(Blocks.WAXED_COPPER_BARS.DefaultState, faceSolid: false) &&
            bars.AttachesTo(Blocks.WAXED_EXPOSED_COPPER_BARS.DefaultState, faceSolid: false) &&
            bars.AttachesTo(Blocks.WAXED_WEATHERED_COPPER_BARS.DefaultState, faceSolid: false) &&
            bars.AttachesTo(Blocks.WAXED_OXIDIZED_COPPER_BARS.DefaultState, faceSolid: false) &&
            copperBars.AttachesTo(Blocks.IRON_BARS.DefaultState, faceSolid: false) &&
            exposedCopperBars.AttachesTo(Blocks.COPPER_BARS.DefaultState, faceSolid: false) &&
            weatheredCopperBars.AttachesTo(Blocks.EXPOSED_COPPER_BARS.DefaultState, faceSolid: false) &&
            oxidizedCopperBars.AttachesTo(Blocks.WEATHERED_COPPER_BARS.DefaultState, faceSolid: false) &&
            waxedCopperBars.AttachesTo(Blocks.COPPER_BARS.DefaultState, faceSolid: false) &&
            waxedExposedCopperBars.AttachesTo(Blocks.EXPOSED_COPPER_BARS.DefaultState, faceSolid: false) &&
            waxedWeatheredCopperBars.AttachesTo(Blocks.WEATHERED_COPPER_BARS.DefaultState, faceSolid: false) &&
            waxedOxidizedCopperBars.AttachesTo(Blocks.OXIDIZED_COPPER_BARS.DefaultState, faceSolid: false) &&
            bars.AttachesTo(Blocks.COBBLESTONE_WALL.DefaultState, faceSolid: false),
            "Iron bars must attach to sturdy faces, other bars and wall-tagged blocks.");

        Holder<Block>.Reference stoneHolder = Blocks.STONE.BuiltInRegistryHolder ??
            throw new InvalidOperationException("Stone must have a built-in holder for iron-bar connection tests.");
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
                !bars.AttachesTo(Blocks.STONE.DefaultState, faceSolid: true),
                "Iron bars must not attach to blocks in the leaves tag.");
        }
        finally
        {
            BuiltInBlockTags.BindSupportedValues();
        }

        Require(
            bars.AttachesTo(Blocks.STONE.DefaultState, faceSolid: true),
            "Iron bars must attach to sturdy blocks outside the leaves tag.");

        Require(
            !bars.AttachesTo(Blocks.AIR.DefaultState, faceSolid: false),
            "The bars tag alone must not create a connection without an iron-bars or wall block.");

        BlockState sameBlockNeighbour = bars.DefaultState.SetValue(CrossCollisionBlock.SOUTH, true);
        BlockState connectedState = bars.DefaultState.SetValue(CrossCollisionBlock.NORTH, true);
        Require(
            bars.SkipRendering(connectedState, sameBlockNeighbour, Direction.NORTH),
            "Matching connected iron-bar arms must skip their shared face.");
        Require(
            bars.SkipRendering(connectedState, sameBlockNeighbour, Direction.UP),
            "Iron bars of the same block type must skip vertical internal faces.");

        Require(
            !bars.SkipRendering(connectedState, bars.DefaultState, Direction.NORTH),
            "Iron bars must retain a shared face when the matching arms are not connected.");
    }

    private static bool NearlyEqual(double actual, double expected) =>
        Math.Abs(actual - expected) < 1.0E-6;

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
