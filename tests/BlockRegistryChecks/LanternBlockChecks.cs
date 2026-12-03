using Asteria.Content.Blocks;
using Asteria.Content.Fluids;
using Asteria.Content.Materials;
using Asteria.Core;
using Asteria.Core.Shapes;
using Asteria.World;
using Asteria.World.Level;
using Asteria.World.Pathfinding;
using Asteria.World.Ticks;

internal static class LanternBlockChecks
{
    private sealed class TestBlockGetter : BlockGetter
    {
        private readonly Dictionary<long, BlockState> _blocks = new();
        private readonly Dictionary<long, FluidState> _fluids = new();

        public int GetHeight() => 384;
        public int GetMinY() => -64;

        public BlockState GetBlockState(BlockPos position) =>
            _blocks.TryGetValue(position.AsLong(), out BlockState? state)
                ? state
                : Blocks.AIR.DefaultState;

        public FluidState GetFluidState(BlockPos position) =>
            _fluids.TryGetValue(position.AsLong(), out FluidState? state)
                ? state
                : Fluids.EMPTY.DefaultFluidState;

        public void SetBlockState(BlockPos position, BlockState state) =>
            _blocks[position.AsLong()] = state;

        public void SetFluidState(BlockPos position, FluidState state) =>
            _fluids[position.AsLong()] = state;
    }

    public static void Run()
    {
        LanternBlock soulLantern = Blocks.SOUL_LANTERN as LanternBlock ??
            throw new InvalidOperationException("Soul lantern must use the shared LanternBlock implementation.");
        Require(
            soulLantern.StateDefinition.PossibleStates.Count == 4 &&
            ReferenceEquals(soulLantern.GetDefaultMapColor(), MapColor.METAL) &&
            soulLantern.Properties.ForceSolidOnValue &&
            soulLantern.Properties.DestroyTimeValue == 3.5f &&
            soulLantern.Properties.ExplosionResistanceValue == 3.5f &&
            soulLantern.Properties.LightEmissionValue(soulLantern.DefaultState) == 10 &&
            soulLantern.Properties.PushReactionValue == PushReaction.DESTROY &&
            !soulLantern.DefaultState.CanOcclude,
            "Soul lantern must preserve four hanging/waterlogged states, metal map color, 3.5 strength, level-10 light and destroy push reaction.");

        LanternBlock vanillaLantern = Blocks.LANTERN as LanternBlock ??
            throw new InvalidOperationException("Lantern must use the shared LanternBlock implementation.");
        Require(
            vanillaLantern.StateDefinition.PossibleStates.Count == 4 &&
            ReferenceEquals(vanillaLantern.GetDefaultMapColor(), MapColor.METAL) &&
            vanillaLantern.Properties.ForceSolidOnValue &&
            vanillaLantern.Properties.DestroyTimeValue == 3.5f &&
            vanillaLantern.Properties.ExplosionResistanceValue == 3.5f &&
            vanillaLantern.Properties.LightEmissionValue(vanillaLantern.DefaultState) == 15 &&
            vanillaLantern.Properties.PushReactionValue == PushReaction.DESTROY &&
            !vanillaLantern.DefaultState.CanOcclude,
            "Vanilla lantern must preserve four hanging/waterlogged states, metal map color, 3.5 strength, level-15 light and destroy push reaction.");

        LanternBlock lantern = Blocks.COPPER_LANTERN as LanternBlock ??
            throw new InvalidOperationException("Copper lantern must use the shared LanternBlock implementation.");
        BlockState defaultState = lantern.DefaultState;
        BlockState hanging = defaultState.SetValue(LanternBlock.HANGING, true);
        BlockState waterlogged = defaultState.SetValue(LanternBlock.WATERLOGGED, true);

        Require(
            lantern.StateDefinition.PossibleStates.Count == 4 &&
            !defaultState.GetValue(LanternBlock.HANGING) &&
            !defaultState.GetValue(LanternBlock.WATERLOGGED),
            "Lanterns must expose four hanging/waterlogged states and default to standing and dry.");

        Require(
            lantern.Properties.ForceSolidOnValue &&
            lantern.Properties.DestroyTimeValue == 3.5f &&
            lantern.Properties.ExplosionResistanceValue == 3.5f &&
            lantern.Properties.LightEmissionValue(defaultState) == 15 &&
            lantern.Properties.PushReactionValue == PushReaction.DESTROY &&
            !defaultState.CanOcclude,
            "Lantern properties must preserve force-solid, 3.5 strength, full light, no occlusion and destroy push reaction.");

        var level = new TestBlockGetter();
        BlockPos position = new(3, 24, 5);
        level.SetBlockState(position.Above(), Blocks.STONE.DefaultState);
        level.SetBlockState(position.Below(), Blocks.STONE.DefaultState);

        Require(
            lantern.CanSurvive(hanging, level, position) &&
            lantern.CanSurvive(defaultState, level, position),
            "Hanging lanterns must use center support above; standing lanterns must use center support below.");

        level.SetBlockState(position.Above(), Blocks.AIR.DefaultState);
        Require(
            !lantern.CanSurvive(hanging, level, position) &&
            lantern.CanSurvive(defaultState, level, position),
            "Removing the ceiling support must invalidate only the hanging orientation.");

        level.SetBlockState(position.Above(), Blocks.STONE.DefaultState);
        level.SetFluidState(position, Fluids.WATER.DefaultFluidState);
        BlockState? placedHanging = lantern.CreatePlacementState(level, position, [Direction.UP, Direction.NORTH]);
        BlockState? placedStanding = lantern.CreatePlacementState(level, position, [Direction.DOWN, Direction.NORTH]);

        Require(
            placedHanging is not null &&
            placedHanging.GetValue(LanternBlock.HANGING) &&
            placedHanging.GetValue(LanternBlock.WATERLOGGED) &&
            placedStanding is not null &&
            !placedStanding.GetValue(LanternBlock.HANGING) &&
            placedStanding.GetValue(LanternBlock.WATERLOGGED),
            "Placement must select hanging/standing from the nearest vertical direction and preserve source water.");

        BlockPos fallbackPosition = new(9, 24, 8);
        level.SetBlockState(fallbackPosition.Below(), Blocks.STONE.DefaultState);
        BlockState? fallbackPlacement = lantern.CreatePlacementState(
            level,
            fallbackPosition,
            [Direction.NORTH, Direction.UP, Direction.DOWN]);
        BlockState? unsupportedPlacement = lantern.CreatePlacementState(
            level,
            new BlockPos(17, 24, 8),
            [Direction.NORTH, Direction.UP]);

        Require(
            fallbackPlacement is not null &&
            !fallbackPlacement.GetValue(LanternBlock.HANGING) &&
            unsupportedPlacement is null,
            "Placement must skip horizontal directions, fall back from unsupported hanging to standing and reject positions without support.");

        Require(
            ReferenceEquals(waterlogged.GetFluidState().Fluid, Fluids.WATER) &&
            waterlogged.GetFluidState().IsSource() &&
            !waterlogged.GetFluidState().GetValue(FlowingFluid.FALLING) &&
            !lantern.IsPathfindable(defaultState, PathComputationType.LAND) &&
            !lantern.IsPathfindable(defaultState, PathComputationType.WATER) &&
            !lantern.IsPathfindable(defaultState, PathComputationType.AIR),
            "Waterlogged lanterns must contain a non-falling water source and reject all pathfinding modes.");

        AABB standingBounds = lantern.GetShape(defaultState, level, position).Bounds();
        AABB hangingBounds = lantern.GetShape(hanging, level, position).Bounds();
        Require(
            NearlyEqual(standingBounds.MinX, 2.0 / 16.0) &&
            NearlyEqual(standingBounds.MaxX, 14.0 / 16.0) &&
            NearlyEqual(standingBounds.MinY, 0.0) &&
            NearlyEqual(standingBounds.MaxY, 9.0 / 16.0) &&
            NearlyEqual(hangingBounds.MinY, 1.0 / 16.0) &&
            NearlyEqual(hangingBounds.MaxY, 10.0 / 16.0),
            "Standing and hanging lanterns must use the vanilla center column and hanging offset shapes.");

        level.SetBlockState(position.Above(), Blocks.AIR.DefaultState);
        Require(
            ReferenceEquals(lantern.UpdateShape(hanging, level, position, Direction.UP).Block, Blocks.AIR),
            "Hanging lanterns must break when the ceiling support is removed.");

        level.SetBlockState(position.Below(), Blocks.AIR.DefaultState);
        Require(
            ReferenceEquals(lantern.UpdateShape(defaultState, level, position, Direction.DOWN).Block, Blocks.AIR),
            "Standing lanterns must break when the floor support is removed.");

        var world = new OverworldWorld(
            0x4C414E5445524EL,
            LevelHeightAccessor.Create(-16, 48));
        BlockPos tickPosition = new(5, 24, 6);
        Require(
            world.SetBlock(tickPosition, waterlogged, 2),
            "The waterlogged lantern fixture must be placed before testing fluid tick scheduling.");
        _ = lantern.UpdateShape(waterlogged, world, tickPosition, Direction.NORTH);
        var fluidTicks = (ProtoChunkTicks<Fluid>)world.GetChunk(ChunkPos.Zero).GetFluidTicks();
        Require(
            fluidTicks.HasScheduledTick(tickPosition, Fluids.WATER),
            "Waterlogged lantern shape updates must schedule a source-water fluid tick.");
    }

    private static bool NearlyEqual(double actual, double expected) =>
        Math.Abs(actual - expected) < 1.0E-6;

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
