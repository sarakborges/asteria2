using Asteria.Content.Blocks;
using Asteria.Content.Materials;
using Asteria.Content.Blocks.StateProperties;
using Asteria.Content.Fluids;
using Asteria.Core;
using Asteria.Core.Shapes;
using Asteria.World;
using Asteria.World.Level;
using Asteria.World.Ticks;

internal static class MultifaceBlockChecks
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

    private sealed class VerticalMultifaceBlock : MultifaceBlock
    {
        public VerticalMultifaceBlock()
            : base(BlockProperties.Of().NoOcclusion(), createIntrusiveRegistryHolder: false)
        {
        }

        protected override bool IsFaceSupported(Direction faceDirection) =>
            ReferenceEquals(faceDirection, Direction.UP) ||
            ReferenceEquals(faceDirection, Direction.DOWN);
    }

    public static void Run()
    {
        _ = Blocks.AIR;
        var multiface = new MultifaceBlock(
            BlockProperties.Of().NoOcclusion(),
            createIntrusiveRegistryHolder: false);
        multiface.InitializeStateCaches();

        GlowLichenBlock glowLichen = Blocks.GLOW_LICHEN as GlowLichenBlock ??
            throw new InvalidOperationException("Glow lichen must reuse the generic multiface block behavior.");
        BlockState glowLichenState = glowLichen.DefaultState;
        Require(
            glowLichen.StateDefinition.PossibleStates.Count == 128 &&
            MultifaceBlock.AvailableFaces(glowLichenState).Count == 0 &&
            !glowLichenState.GetValue(MultifaceBlock.WATERLOGGED) &&
            ReferenceEquals(glowLichen.GetDefaultMapColor(), MapColor.GLOW_LICHEN) &&
            glowLichenState.DestroySpeed == 0.2f &&
            glowLichen.ExplosionResistance == 0.2f &&
            glowLichenState.GetLightEmission() == 7 &&
            !glowLichenState.RequiresCorrectToolForDrops &&
            !glowLichen.Properties.HasCollisionValue &&
            !glowLichen.Properties.CanOccludeValue &&
            glowLichen.Properties.IgnitedByLavaValue,
            "Glow lichen must preserve six-face and waterlogging states, map color, 0.2 material strength, level-7 light, no collision and lava ignition.");

        Require(
            multiface.StateDefinition.PossibleStates.Count == 128 &&
            MultifaceBlock.AvailableFaces(multiface.DefaultState).Count == 0 &&
            multiface.HasAnyVacantFace(multiface.DefaultState) &&
            !multiface.DefaultState.GetValue(MultifaceBlock.WATERLOGGED),
            "A generic multiface block must expose six face flags and waterlogging with empty defaults.");

        var expectedBounds = new Dictionary<Direction, (double MinX, double MaxX, double MinY, double MaxY, double MinZ, double MaxZ)>
        {
            [Direction.DOWN] = (0.0, 1.0, 0.0, 0.0625, 0.0, 1.0),
            [Direction.UP] = (0.0, 1.0, 0.9375, 1.0, 0.0, 1.0),
            [Direction.NORTH] = (0.0, 1.0, 0.0, 1.0, 0.0, 0.0625),
            [Direction.SOUTH] = (0.0, 1.0, 0.0, 1.0, 0.9375, 1.0),
            [Direction.WEST] = (0.0, 0.0625, 0.0, 1.0, 0.0, 1.0),
            [Direction.EAST] = (0.9375, 1.0, 0.0, 1.0, 0.0, 1.0)
        };

        foreach (var (direction, expected) in expectedBounds)
        {
            BlockState state = multiface.DefaultState.SetValue(
                MultifaceBlock.GetFaceProperty(direction),
                true);
            var bounds = multiface.GetShape(state, EmptyBlockGetter.Instance, BlockPos.Zero).Bounds();
            Require(
                NearlyEqual(bounds.MinX, expected.MinX) &&
                NearlyEqual(bounds.MaxX, expected.MaxX) &&
                NearlyEqual(bounds.MinY, expected.MinY) &&
                NearlyEqual(bounds.MaxY, expected.MaxY) &&
                NearlyEqual(bounds.MinZ, expected.MinZ) &&
                NearlyEqual(bounds.MaxZ, expected.MaxZ),
                $"The {direction} multiface must use a 1/16-thick attachment shape.");
        }

        Require(
            multiface.GetShape(multiface.DefaultState, EmptyBlockGetter.Instance, BlockPos.Zero)
                .Bounds().MaxY == 1.0,
            "A face-less state must use the full-block fallback shape.");

        var level = new TestBlockGetter();
        BlockPos position = BlockPos.Zero;
        level.SetBlockState(position.North(), Blocks.STONE.DefaultState);
        BlockState placed = multiface.GetStateForPlacement(
            Blocks.AIR.DefaultState,
            level,
            position,
            Direction.NORTH) ??
            throw new InvalidOperationException("A supported north face must accept multiface placement.");

        Require(
            placed.GetValue(BlockStateProperties.NORTH) &&
            !placed.GetValue(BlockStateProperties.WATERLOGGED) &&
            multiface.CanSurvive(placed, level, position),
            "Multiface placement must attach to a sturdy neighbour face and survive.");

        BlockState unsupportedAdditionalFace = placed.SetValue(BlockStateProperties.EAST, true);
        Require(
            !multiface.CanSurvive(unsupportedAdditionalFace, level, position),
            "Every attached multiface must retain support; one unsupported face invalidates the state.");
        level.SetBlockState(position.East(), Blocks.STONE.DefaultState);
        Require(
            multiface.CanSurvive(unsupportedAdditionalFace, level, position),
            "A multiface with all attached faces supported must survive.");

        BlockState waterlogged = multiface.GetStateForPlacement(
            Blocks.WATER.DefaultState,
            level,
            position,
            Direction.NORTH) ??
            throw new InvalidOperationException("A source-water position must accept waterlogged multiface placement.");
        Require(
            waterlogged.GetValue(BlockStateProperties.WATERLOGGED) &&
            ReferenceEquals(waterlogged.GetFluidState(), Fluids.WATER.DefaultFluidState),
            "Multiface placement into source water must preserve waterlogging.");

        Require(
            multiface.GetStateForPlacement(
                Blocks.AIR.DefaultState,
                new TestBlockGetter(),
                position,
                Direction.NORTH) is null &&
            multiface.GetStateForPlacement(placed, level, position, Direction.NORTH) is null,
            "Multiface placement must reject unsupported faces and duplicate face attachments.");

        BlockState rotated = placed.Rotate(Rotation.CLOCKWISE_90);
        BlockState mirrored = placed.Mirror(Mirror.LEFT_RIGHT);
        Require(
            rotated.GetValue(BlockStateProperties.EAST) &&
            mirrored.GetValue(BlockStateProperties.SOUTH),
            "Multiface face flags must rotate and mirror with their block orientation.");

        Require(
            MultifaceBlock.AvailableFaces(Blocks.STONE.DefaultState).Count == 0,
            "AvailableFaces must return an empty set for non-multiface blocks.");

        IReadOnlySet<Direction> faces = MultifaceBlock.AvailableFaces(placed);
        byte packed = MultifaceBlock.Pack(faces);
        Require(
            faces.SetEquals(new[] { Direction.NORTH }) &&
            MultifaceBlock.Unpack(packed).SetEquals(faces),
            "Multiface face sets must round-trip through their packed six-bit representation.");

        CheckNeighbourRemovalAndFluidTick(multiface);

        var vertical = new VerticalMultifaceBlock();
        vertical.InitializeStateCaches();
        var verticalLevel = new TestBlockGetter();
        verticalLevel.SetBlockState(BlockPos.Zero.Above(), Blocks.STONE.DefaultState);
        BlockState verticalPlacement = vertical.GetStateForPlacement(
            Blocks.AIR.DefaultState,
            verticalLevel,
            BlockPos.Zero,
            Direction.UP) ??
            throw new InvalidOperationException("A supported vertical face must accept placement.");

        BlockState verticalFull = verticalPlacement.SetValue(BlockStateProperties.DOWN, true);
        Require(
            !vertical.HasAnyVacantFace(verticalFull),
            "A restricted multiface block has no vacant face once every supported direction is attached.");

        Require(
            vertical.StateDefinition.PossibleStates.Count == 8 &&
            verticalPlacement.GetValue(BlockStateProperties.UP) &&
            !MultifaceBlock.HasFace(verticalPlacement, Direction.NORTH) &&
            verticalPlacement.Rotate(Rotation.CLOCKWISE_90) == verticalPlacement &&
            verticalPlacement.Mirror(Mirror.LEFT_RIGHT) == verticalPlacement &&
            vertical.GetStateForPlacement(
                Blocks.AIR.DefaultState,
                verticalLevel,
                BlockPos.Zero,
                Direction.NORTH) is null,
            "Restricted multiface subclasses must expose only supported directions and avoid invalid transforms.");
    }

    private static void CheckNeighbourRemovalAndFluidTick(MultifaceBlock multiface)
    {
        var world = new OverworldWorld(
            0x4D554C5449464143L,
            LevelHeightAccessor.Create(-16, 48));
        BlockPos position = new(0, 20, 0);
        BlockState state = multiface.DefaultState
            .SetValue(BlockStateProperties.NORTH, true)
            .SetValue(BlockStateProperties.EAST, true)
            .SetValue(BlockStateProperties.WATERLOGGED, true);

        Require(
            world.SetBlock(position, state, updateFlags: 2),
            "The waterlogged multiface must be placed before neighbour updates.");

        Block multifaceBlock = multiface;
        BlockState oneFaceRemaining = multifaceBlock.UpdateShape(
            state,
            world,
            position,
            Direction.NORTH,
            Blocks.AIR.DefaultState);
        BlockState noFacesRemaining = multifaceBlock.UpdateShape(
            oneFaceRemaining,
            world,
            position,
            Direction.EAST,
            Blocks.AIR.DefaultState);

        var fluidTicks = (ProtoChunkTicks<Fluid>)world.GetChunk(ChunkPos.Zero).GetFluidTicks();
        Require(
            !MultifaceBlock.HasFace(oneFaceRemaining, Direction.NORTH) &&
            MultifaceBlock.HasFace(oneFaceRemaining, Direction.EAST) &&
            noFacesRemaining.IsAir &&
            fluidTicks.HasScheduledTick(position, Fluids.WATER),
            "Neighbour updates must remove only the unsupported face, then remove the block when its final face is lost.");
    }

    private static bool NearlyEqual(double actual, double expected) =>
        Math.Abs(actual - expected) < 1.0E-6;

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
