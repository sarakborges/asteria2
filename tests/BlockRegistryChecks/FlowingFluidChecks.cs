using Asteria.Content.Blocks;
using Asteria.Content.Fluids;
using Asteria.Content.Registries;
using Asteria.Core;
using Asteria.World;
using Asteria.World.Level;
using Asteria.World.Ticks;

internal static class FlowingFluidChecks
{
    public static void Run()
    {
        CheckWaterFallsVertically();
        CheckFluidTickWaitsForDelay();
        CheckChangedFlowingStateReschedulesItself();
        CheckSameFluidBelowSuppressesLateralSpread();
        CheckWaterSpreadsHorizontally();
        CheckWaterFlowsIntoWaterloggableBlocks();
        CheckLavaCannotReplaceWaterloggedBlocks();
        CheckSlopeSearchPrefersTheNearestHole();
        CheckFluidFlowDirectionVectors();
        CheckBlocksFluidFlowTagSuppressesLowerNeighbourGradient();
        CheckFullBlocksStopFluidSpread();
        CheckLavaUsesItsOwnDropOff();
        CheckWaterSourceRegeneration();
        CheckSourceRegenerationDuringHorizontalSpread();
        CheckLavaDoesNotRegenerateSourcesByDefault();
        CheckLavaReactsWithWaterBelow();
        CheckFluidSpecificReplacementRules();
        CheckStaleFluidTicksAreIgnored();
    }

    private static int ProcessFluidTicks(OverworldWorld world)
    {
        world.SetGameTime(world.GetGameTime() + 1);
        return world.ProcessScheduledFluidTicks();
    }

    private static OverworldWorld CreateWorld(long seed) =>
        new(seed, LevelHeightAccessor.Create(-16, 48));

    private static void CheckWaterFallsVertically()
    {
        var world = CreateWorld(0x574154455246414CL);
        BlockPos sourcePosition = new(4, 20, 4);

        Require(
            world.SetBlock(sourcePosition.Below(), Blocks.AIR.DefaultState, updateFlags: 2) &&
            world.SetBlock(sourcePosition, Blocks.WATER.DefaultState, updateFlags: 2),
            "The source water block and the empty cell below it must be placed before its fluid tick.");

        world.ScheduleFluidTick(sourcePosition, Fluids.WATER, delay: 1);
        Require(
            ProcessFluidTicks(world) == 1,
            "A scheduled source-water tick must execute.");

        FluidState below = world.GetFluidState(sourcePosition.Below());
        Require(
            ReferenceEquals(below.Fluid, Fluids.FLOWING_WATER) &&
            below.GetAmount() == FluidState.AmountFull &&
            below.GetValue(FlowingFluid.FALLING),
            "Water must flow downward as a falling level-eight fluid.");
        Require(
            ReferenceEquals(world.GetFluidState(sourcePosition).Fluid, Fluids.WATER),
            "The source water block must remain a source after flowing downward.");
    }

    private static void CheckFluidTickWaitsForDelay()
    {
        var world = CreateWorld(0x5449434B44454C41L);
        BlockPos sourcePosition = new(4, 20, 4);
        Require(
            world.SetBlock(sourcePosition.Below(), Blocks.STONE.DefaultState, updateFlags: 2) &&
            world.SetBlock(sourcePosition.East().Below(), Blocks.STONE.DefaultState, updateFlags: 2) &&
            world.SetBlock(sourcePosition.East(), Blocks.AIR.DefaultState, updateFlags: 2) &&
            world.SetBlock(sourcePosition, Blocks.WATER.DefaultState, updateFlags: 2),
            "The supported source-water fixture and its empty, supported east target must exist before scheduling its delayed tick.");

        world.ScheduleFluidTick(sourcePosition, Fluids.WATER, delay: 5);
        var fluidTicks = (ProtoChunkTicks<Fluid>)world.GetChunk(ChunkPos.Zero).GetFluidTicks();

        world.SetGameTime(4L);
        Require(
            world.ProcessScheduledFluidTicks() == 0 &&
            fluidTicks.HasScheduledTick(sourcePosition, Fluids.WATER) &&
            world.GetFluidState(sourcePosition.East()).IsEmpty(),
            "Water must not spread before its five-tick delay expires.");

        world.SetGameTime(5L);
        Require(
            world.ProcessScheduledFluidTicks() == 1 &&
            !fluidTicks.HasScheduledTick(sourcePosition, Fluids.WATER) &&
            ReferenceEquals(world.GetFluidState(sourcePosition.East()).Fluid, Fluids.FLOWING_WATER),
            "Water must spread when its five-tick scheduled delay becomes due.");
    }

    private static void CheckChangedFlowingStateReschedulesItself()
    {
        var world = CreateWorld(0x464C4F5752455449L);
        BlockPos position = new(4, 20, 4);
        Require(
            world.SetBlock(position.Below(), Blocks.STONE.DefaultState, updateFlags: 2) &&
            world.SetBlock(position.North(), Blocks.STONE.DefaultState, updateFlags: 2) &&
            world.SetBlock(position.East(), Blocks.STONE.DefaultState, updateFlags: 2) &&
            world.SetBlock(position.South(), Blocks.STONE.DefaultState, updateFlags: 2) &&
            world.SetBlock(
                position.West(),
                Blocks.WATER.DefaultState.SetValue(LiquidBlock.LEVEL, 3),
                updateFlags: 2) &&
            world.SetBlock(
                position,
                Blocks.WATER.DefaultState.SetValue(LiquidBlock.LEVEL, 1),
                updateFlags: 2),
            "The flowing-state fixture must have a lower west-side neighbour and solid support around its current position.");

        world.ScheduleFluidTick(position, Fluids.FLOWING_WATER, delay: 1);
        Require(
            ProcessFluidTicks(world) == 1 &&
            ReferenceEquals(world.GetFluidState(position).Fluid, Fluids.FLOWING_WATER) &&
            world.GetFluidState(position).GetAmount() == 4,
            "A flowing water tick must recalculate its own level from neighbouring fluid.");

        var ticks = (ProtoChunkTicks<Fluid>)world.GetChunk(ChunkPos.Zero).GetFluidTicks();
        Require(
            ticks.HasScheduledTick(position, Fluids.FLOWING_WATER),
            "A flowing fluid whose own state changes must schedule another tick at the same position.");
    }

    private static void CheckSameFluidBelowSuppressesLateralSpread()
    {
        var world = CreateWorld(0x53414D45464C5549L);
        BlockPos position = new(4, 20, 4);
        Require(
            world.SetBlock(position.Below(), Blocks.WATER.DefaultState, updateFlags: 2) &&
            world.SetBlock(position.West(), Blocks.WATER.DefaultState, updateFlags: 2) &&
            world.SetBlock(
                position,
                Blocks.WATER.DefaultState.SetValue(LiquidBlock.LEVEL, 1),
                updateFlags: 2),
            "The same-fluid column fixture must have source water below and beside a flowing water state.");

        Require(
            world.GetFluidState(position).CanBeReplacedWith(
                world,
                position,
                Fluids.LAVA,
                Direction.EAST) == false,
            "Water fluid states must reject replacement from lava through horizontal flow.");

        world.ScheduleFluidTick(position, Fluids.FLOWING_WATER, delay: 1);
        Require(
            ProcessFluidTicks(world) == 0 &&
            world.GetFluidState(position.East()).IsEmpty() &&
            world.GetFluidState(position.North()).IsEmpty() &&
            world.GetFluidState(position.South()).IsEmpty(),
            "Flowing water above an existing source-water column must not spread sideways into empty neighbours.");
    }

    private static void CheckWaterSpreadsHorizontally()
    {
        var world = CreateWorld(0x5741544552534944L);
        BlockPos sourcePosition = new(4, 20, 4);
        foreach (Direction direction in Direction.Plane.HORIZONTAL.GetDirections())
        {
            BlockPos neighbourPosition = sourcePosition.Relative(direction);
            Require(
                world.SetBlock(neighbourPosition.Below(), Blocks.STONE.DefaultState, updateFlags: 2) &&
                world.SetBlock(neighbourPosition, Blocks.AIR.DefaultState, updateFlags: 2),
                $"The horizontal flow target toward {direction} must be empty and supported.");
        }

        Require(
            world.SetBlock(sourcePosition.Below(), Blocks.STONE.DefaultState, updateFlags: 2) &&
            world.SetBlock(sourcePosition, Blocks.WATER.DefaultState, updateFlags: 2),
            "The supported source water fixture must be placed before its fluid tick.");

        world.ScheduleFluidTick(sourcePosition, Fluids.WATER, delay: 1);
        Require(
            ProcessFluidTicks(world) == 1,
            "A supported source-water tick must execute.");

        foreach (Direction direction in Direction.Plane.HORIZONTAL.GetDirections())
        {
            FluidState neighbour = world.GetFluidState(sourcePosition.Relative(direction));
            Require(
                ReferenceEquals(neighbour.Fluid, Fluids.FLOWING_WATER) &&
                neighbour.GetAmount() == 7 &&
                !neighbour.GetValue(FlowingFluid.FALLING),
                $"Water must spread horizontally as level seven toward {direction}.");
        }
    }

    private static void CheckWaterFlowsIntoWaterloggableBlocks()
    {
        var world = CreateWorld(0x57415445524C4F47L);
        BlockPos sourcePosition = new(4, 20, 4);
        BlockPos barsPosition = sourcePosition.East();
        Require(
            world.SetBlock(sourcePosition.Below(), Blocks.STONE.DefaultState, updateFlags: 2) &&
            world.SetBlock(barsPosition, Blocks.IRON_BARS.DefaultState, updateFlags: 2) &&
            world.SetBlock(sourcePosition, Blocks.WATER.DefaultState, updateFlags: 2),
            "The waterloggable block fixture must contain a source and unwaterlogged iron bars.");

        world.ScheduleFluidTick(sourcePosition, Fluids.WATER, delay: 1);
        Require(
            ProcessFluidTicks(world) == 1 &&
            ReferenceEquals(world.GetBlockState(barsPosition).Block, Blocks.IRON_BARS) &&
            world.GetBlockState(barsPosition).GetValue(CrossCollisionBlock.WATERLOGGED) &&
            world.GetFluidState(barsPosition).IsSourceOfType(Fluids.WATER),
            "Flowing water must waterlog a compatible block instead of replacing its block state.");

        var fluidTicks = (ProtoChunkTicks<Fluid>)world.GetChunk(ChunkPos.Zero).GetFluidTicks();
        Require(
            fluidTicks.HasScheduledTick(barsPosition, Fluids.WATER),
            "A newly waterlogged block must schedule the contained source-water fluid tick.");
    }

    private static void CheckLavaCannotReplaceWaterloggedBlocks()
    {
        var world = CreateWorld(0x4C415641574C4F47L);
        BlockPos lavaPosition = new(4, 20, 4);
        BlockPos barsPosition = lavaPosition.East();
        BlockState waterloggedBars = Blocks.IRON_BARS.DefaultState
            .SetValue(CrossCollisionBlock.WATERLOGGED, true);

        Require(
            world.SetBlock(lavaPosition.Below(), Blocks.STONE.DefaultState, updateFlags: 2) &&
            world.SetBlock(lavaPosition.West().Below(), Blocks.STONE.DefaultState, updateFlags: 2) &&
            world.SetBlock(lavaPosition.West(), Blocks.AIR.DefaultState, updateFlags: 2) &&
            world.SetBlock(barsPosition, waterloggedBars, updateFlags: 2) &&
            world.SetBlock(lavaPosition, Blocks.LAVA.DefaultState, updateFlags: 2),
            "The lava fixture must have a supported open outlet beside the waterlogged container.");

        world.ScheduleFluidTick(lavaPosition, Fluids.LAVA, delay: 1);
        Require(
            ProcessFluidTicks(world) == 1 &&
            ReferenceEquals(world.GetBlockState(barsPosition).Block, Blocks.IRON_BARS) &&
            world.GetBlockState(barsPosition).GetValue(CrossCollisionBlock.WATERLOGGED) &&
            world.GetFluidState(barsPosition).IsSourceOfType(Fluids.WATER),
            "Lava must not replace a block that already contains water.");
    }

    private static void CheckSlopeSearchPrefersTheNearestHole()
    {
        var world = CreateWorld(0x534C4F5045534541L);
        BlockPos source = new(4, 20, 4);
        BlockPos eastTarget = source.East();
        BlockPos southTarget = source.South();

        Require(
            world.SetBlock(source.Below(), Blocks.STONE.DefaultState, updateFlags: 2) &&
            world.SetBlock(eastTarget.Below(), Blocks.STONE.DefaultState, updateFlags: 2) &&
            world.SetBlock(southTarget.Below(), Blocks.STONE.DefaultState, updateFlags: 2) &&
            world.SetBlock(eastTarget, Blocks.AIR.DefaultState, updateFlags: 2) &&
            world.SetBlock(southTarget, Blocks.AIR.DefaultState, updateFlags: 2) &&
            world.SetBlock(source.North(), Blocks.STONE.DefaultState, updateFlags: 2) &&
            world.SetBlock(source.West(), Blocks.STONE.DefaultState, updateFlags: 2) &&
            world.SetBlock(eastTarget.North(), Blocks.STONE.DefaultState, updateFlags: 2) &&
            world.SetBlock(eastTarget.South(), Blocks.STONE.DefaultState, updateFlags: 2) &&
            world.SetBlock(southTarget.West(), Blocks.STONE.DefaultState, updateFlags: 2) &&
            world.SetBlock(southTarget.East(), Blocks.STONE.DefaultState, updateFlags: 2) &&
            world.SetBlock(eastTarget.Relative(Direction.EAST).Below(), Blocks.STONE.DefaultState, updateFlags: 2) &&
            world.SetBlock(eastTarget.Relative(Direction.EAST, 2).Below(), Blocks.STONE.DefaultState, updateFlags: 2) &&
            world.SetBlock(eastTarget.Relative(Direction.EAST, 3).Below(), Blocks.STONE.DefaultState, updateFlags: 2) &&
            world.SetBlock(eastTarget.Relative(Direction.EAST, 4).Below(), Blocks.AIR.DefaultState, updateFlags: 2),
            "The slope-search fixture must have an empty east route ending in a hole at the fourth step.");

        for (int offset = 1; offset <= 4; offset++)
        {
            BlockPos eastPath = eastTarget.Offset(offset, 0, 0);
            BlockPos southPath = southTarget.Offset(0, 0, offset);
            Require(
                world.SetBlock(eastPath, Blocks.AIR.DefaultState, updateFlags: 2) &&
                world.SetBlock(southPath, Blocks.AIR.DefaultState, updateFlags: 2) &&
                world.SetBlock(southPath.Below(), Blocks.STONE.DefaultState, updateFlags: 2),
                "Both slope routes must be open; only the east route may reach a hole within the search distance.");
        }

        BlockPos southBeyondSearch = southTarget.Offset(0, 0, 5);
        BlockPos southHole = southTarget.Offset(0, 0, 6);
        Require(
            world.SetBlock(southBeyondSearch, Blocks.AIR.DefaultState, updateFlags: 2) &&
            world.SetBlock(southBeyondSearch.Below(), Blocks.STONE.DefaultState, updateFlags: 2) &&
            world.SetBlock(southHole, Blocks.AIR.DefaultState, updateFlags: 2) &&
            world.SetBlock(southHole.Below(), Blocks.AIR.DefaultState, updateFlags: 2),
            "The south route must remain supported at the search boundary and only open beyond it.");

        for (int offset = 1; offset <= 4; offset++)
        {
            BlockPos eastSideNorth = eastTarget.Offset(offset, 0, -1);
            BlockPos eastSideSouth = eastTarget.Offset(offset, 0, 1);
            Require(
                world.SetBlock(eastSideNorth, Blocks.STONE.DefaultState, updateFlags: 2) &&
                world.SetBlock(eastSideSouth, Blocks.STONE.DefaultState, updateFlags: 2),
                "Side walls must keep the east slope path isolated.");
        }

        for (int offset = 1; offset <= 5; offset++)
        {
            BlockPos southSideWest = southTarget.Offset(-1, 0, offset);
            BlockPos southSideEast = southTarget.Offset(1, 0, offset);
            Require(
                world.SetBlock(southSideWest, Blocks.STONE.DefaultState, updateFlags: 2) &&
                world.SetBlock(southSideEast, Blocks.STONE.DefaultState, updateFlags: 2),
                "Side walls must keep the longer south slope path isolated.");
        }

        Require(
            world.SetBlock(source, Blocks.WATER.DefaultState, updateFlags: 2),
            "The water source must be placed before slope search.");
        world.ScheduleFluidTick(source, Fluids.WATER, delay: 1);

        Require(
            ProcessFluidTicks(world) == 1 &&
            ReferenceEquals(world.GetFluidState(eastTarget).Fluid, Fluids.FLOWING_WATER) &&
            world.GetFluidState(southTarget).IsEmpty(),
            "Water must prefer the east path whose hole is four steps away over the south path whose hole lies beyond the search distance.");
    }

    private static void CheckFluidFlowDirectionVectors()
    {
        var world = CreateWorld(0x464C4F5744495245L);
        BlockPos sourcePosition = new(4, 20, 4);
        Require(
            world.SetBlock(sourcePosition, Blocks.WATER.DefaultState, updateFlags: 2) &&
            world.SetBlock(
                sourcePosition.East(),
                Blocks.WATER.DefaultState.SetValue(LiquidBlock.LEVEL, 4),
                updateFlags: 2),
            "The fluid flow-vector fixture must contain a source and a lower east-side fluid level.");

        Vec3 horizontalFlow = world.GetFluidState(sourcePosition).GetFlow(world, sourcePosition);
        Require(
            horizontalFlow.X > 0.99 &&
            Math.Abs(horizontalFlow.Y) < 1.0E-6 &&
            Math.Abs(horizontalFlow.Z) < 1.0E-6,
            "Fluid flow vectors must point toward neighbouring fluid with a lower surface.");

        BlockPos fallingPosition = new(8, 20, 4);
        Require(
            world.SetBlock(
                fallingPosition,
                Blocks.WATER.DefaultState.SetValue(LiquidBlock.LEVEL, 8),
                updateFlags: 2) &&
            world.SetBlock(fallingPosition.East(), Blocks.STONE.DefaultState, updateFlags: 2),
            "The falling fluid fixture must have a horizontal solid face.");

        Vec3 fallingFlow = world.GetFluidState(fallingPosition).GetFlow(world, fallingPosition);
        Require(
            fallingFlow.Y < -0.99 &&
            Math.Abs(fallingFlow.X) < 1.0E-6 &&
            Math.Abs(fallingFlow.Z) < 1.0E-6,
            "Falling fluid adjacent to a solid horizontal face must receive a downward flow component.");

        Vec3 emptyFlow = Fluids.EMPTY.DefaultFluidState.GetFlow(world, sourcePosition);
        Require(
            emptyFlow.X == 0.0 && emptyFlow.Y == 0.0 && emptyFlow.Z == 0.0,
            "Empty fluid states must expose a zero flow vector.");

        BlockPos icePosition = new(12, 20, 4);
        Require(
            world.SetBlock(
                icePosition,
                Blocks.WATER.DefaultState.SetValue(LiquidBlock.LEVEL, 8),
                updateFlags: 2),
            "The falling fluid ice fixture must be placed before checking solid-face exceptions.");
        foreach (Direction direction in Direction.Plane.HORIZONTAL.GetDirections())
        {
            BlockPos neighbourPosition = icePosition.Relative(direction);
            BlockState neighbourState = ReferenceEquals(direction, Direction.EAST)
                ? Blocks.ICE.DefaultState
                : Blocks.AIR.DefaultState;
            Require(
                world.SetBlock(neighbourPosition, neighbourState, updateFlags: 2) &&
                world.SetBlock(neighbourPosition.Above(), Blocks.AIR.DefaultState, updateFlags: 2) &&
                world.SetBlock(neighbourPosition.Below(), Blocks.AIR.DefaultState, updateFlags: 2),
                $"The ice flow-vector fixture must isolate its {direction} face from generated terrain.");
        }

        Vec3 iceFlow = world.GetFluidState(icePosition).GetFlow(world, icePosition);
        Require(
            iceFlow.X == 0.0 && iceFlow.Y == 0.0 && iceFlow.Z == 0.0,
            "Ice must not be treated as a solid face that redirects falling fluid flow.");
    }

    private static void CheckBlocksFluidFlowTagSuppressesLowerNeighbourGradient()
    {
        var world = CreateWorld(0x464C4F5754414753L);
        BlockPos position = new(4, 20, 4);
        BlockPos lowerNeighbour = position.East().Below();
        Require(
            world.SetBlock(position, Blocks.WATER.DefaultState, updateFlags: 2) &&
            world.SetBlock(position.East(), Blocks.AIR.DefaultState, updateFlags: 2) &&
            world.SetBlock(
                lowerNeighbour,
                Blocks.WATER.DefaultState.SetValue(LiquidBlock.LEVEL, 4),
                updateFlags: 2),
            "The flow-tag fixture must contain lower water beneath an explicitly empty east neighbour.");

        Vec3 untaggedFlow = world.GetFluidState(position).GetFlow(world, position);
        Require(
            untaggedFlow.X > 0.99,
            "Water flow must account for lower neighbouring fluid beneath an empty horizontal cell.");

        Holder<Block>.Reference airHolder = Blocks.AIR.BuiltInRegistryHolder ??
            throw new InvalidOperationException("Air must have a registry holder for fluid-flow tag tests.");
        var fluidFlowTag = new[]
        {
            new KeyValuePair<TagKey<Block>, IEnumerable<Holder<Block>>>(
                BlockTags.BlocksFluidFlow,
                new Holder<Block>[] { airHolder })
        };
        BuiltInRegistries.Block.PrepareTagReload(fluidFlowTag).Apply();
        try
        {
            Vec3 taggedFlow = world.GetFluidState(position).GetFlow(world, position);
            Require(
                taggedFlow.X == 0.0 && taggedFlow.Y == 0.0 && taggedFlow.Z == 0.0,
                "Blocks in the blocks_fluid_flow tag must prevent flow vectors from sampling lower neighbouring fluid.");
        }
        finally
        {
            BuiltInBlockTags.BindSupportedValues();
        }
    }

    private static void CheckFullBlocksStopFluidSpread()
    {
        var world = CreateWorld(0x424C4F434B464C55L);
        BlockPos position = new(4, 20, 4);
        Require(
            world.SetBlock(position.Below(), Blocks.STONE.DefaultState, updateFlags: 2) &&
            world.SetBlock(position.North(), Blocks.STONE.DefaultState, updateFlags: 2) &&
            world.SetBlock(position.South(), Blocks.STONE.DefaultState, updateFlags: 2) &&
            world.SetBlock(position.East(), Blocks.STONE.DefaultState, updateFlags: 2) &&
            world.SetBlock(position.West(), Blocks.STONE.DefaultState, updateFlags: 2) &&
            world.SetBlock(position, Blocks.WATER.DefaultState, updateFlags: 2),
            "The blocked fluid fixture must be surrounded by full stone blocks.");

        world.ScheduleFluidTick(position, Fluids.WATER, delay: 1);
        Require(
            ProcessFluidTicks(world) == 0 &&
            world.GetFluidState(position).IsSourceOfType(Fluids.WATER),
            "Fluid must not cross full collision faces and must remain at its source.");
        foreach (Direction direction in Direction.Plane.HORIZONTAL.GetDirections())
        {
            Require(
                world.GetFluidState(position.Relative(direction)).IsEmpty(),
                $"Fluid must not spread through the full block toward {direction}.");
        }
    }

    private static void CheckLavaUsesItsOwnDropOff()
    {
        var world = CreateWorld(0x4C41564153494445L);
        BlockPos sourcePosition = new(4, 20, 4);
        foreach (Direction direction in Direction.Plane.HORIZONTAL.GetDirections())
        {
            BlockPos neighbourPosition = sourcePosition.Relative(direction);
            Require(
                world.SetBlock(neighbourPosition.Below(), Blocks.STONE.DefaultState, updateFlags: 2) &&
                world.SetBlock(neighbourPosition, Blocks.AIR.DefaultState, updateFlags: 2),
                $"The horizontal lava target toward {direction} must be empty and supported.");
        }

        Require(
            world.SetBlock(sourcePosition.Below(), Blocks.STONE.DefaultState, updateFlags: 2) &&
            world.SetBlock(sourcePosition, Blocks.LAVA.DefaultState, updateFlags: 2),
            "The supported source lava fixture must be placed before its fluid tick.");

        world.ScheduleFluidTick(sourcePosition, Fluids.LAVA, delay: 1);
        Require(
            ProcessFluidTicks(world) == 1,
            "A supported source-lava tick must execute.");

        foreach (Direction direction in Direction.Plane.HORIZONTAL.GetDirections())
        {
            FluidState neighbour = world.GetFluidState(sourcePosition.Relative(direction));
            Require(
                ReferenceEquals(neighbour.Fluid, Fluids.FLOWING_LAVA) &&
                neighbour.GetAmount() == 6 &&
                !neighbour.GetValue(FlowingFluid.FALLING),
                $"Lava must spread horizontally as level six toward {direction}.");
        }
    }

    private static void CheckWaterSourceRegeneration()
    {
        var world = CreateWorld(0x5741544552535247L);
        BlockPos position = new(4, 20, 4);
        BlockPos west = position.West();
        BlockPos east = position.East();

        Require(
            world.SetBlock(position.Below(), Blocks.STONE.DefaultState, updateFlags: 2) &&
            world.SetBlock(west, Blocks.WATER.DefaultState, updateFlags: 2) &&
            world.SetBlock(east, Blocks.WATER.DefaultState, updateFlags: 2) &&
            world.SetBlock(position, Blocks.WATER.DefaultState.SetValue(LiquidBlock.LEVEL, 1), updateFlags: 2),
            "Two water sources and a supported flowing state must be placed before source regeneration.");

        world.ScheduleFluidTick(position, Fluids.FLOWING_WATER, delay: 1);
        Require(
            ProcessFluidTicks(world) == 1 &&
            world.GetFluidState(position).IsSourceOfType(Fluids.WATER),
            "Supported flowing water adjacent to two source blocks must regenerate into a source.");
    }

    private static void CheckSourceRegenerationDuringHorizontalSpread()
    {
        var world = CreateWorld(0x5741544552535052L);
        BlockPos sourcePosition = new(4, 20, 4);
        BlockPos targetPosition = sourcePosition.East();

        Require(
            world.SetBlock(sourcePosition.Below(), Blocks.STONE.DefaultState, updateFlags: 2) &&
            world.SetBlock(targetPosition.Below(), Blocks.STONE.DefaultState, updateFlags: 2) &&
            world.SetBlock(targetPosition, Blocks.AIR.DefaultState, updateFlags: 2) &&
            world.SetBlock(sourcePosition.North(), Blocks.STONE.DefaultState, updateFlags: 2) &&
            world.SetBlock(sourcePosition.South(), Blocks.STONE.DefaultState, updateFlags: 2) &&
            world.SetBlock(sourcePosition.West(), Blocks.STONE.DefaultState, updateFlags: 2) &&
            world.SetBlock(targetPosition.North(), Blocks.WATER.DefaultState, updateFlags: 2) &&
            world.SetBlock(sourcePosition, Blocks.WATER.DefaultState, updateFlags: 2),
            "The horizontal regeneration fixture must have two neighbouring sources and solid support below the target.");

        world.ScheduleFluidTick(sourcePosition, Fluids.WATER, delay: 1);
        Require(
            ProcessFluidTicks(world) == 1 &&
            world.GetFluidState(targetPosition).IsSourceOfType(Fluids.WATER),
            "Horizontal spreading must preserve a regenerated source even though its amount exceeds the normal falling-off level.");
    }

    private static void CheckLavaDoesNotRegenerateSourcesByDefault()
    {
        var world = CreateWorld(0x4C4156414E4F5247L);
        BlockPos position = new(4, 20, 4);
        Require(
            world.SetBlock(position.Below(), Blocks.STONE.DefaultState, updateFlags: 2) &&
            world.SetBlock(position.West(), Blocks.LAVA.DefaultState, updateFlags: 2) &&
            world.SetBlock(position.East(), Blocks.LAVA.DefaultState, updateFlags: 2) &&
            world.SetBlock(position, Blocks.LAVA.DefaultState.SetValue(LiquidBlock.LEVEL, 1), updateFlags: 2),
            "Two lava sources and a supported flowing state must be placed before default source-conversion checks.");

        world.ScheduleFluidTick(position, Fluids.FLOWING_LAVA, delay: 1);
        Require(
            ProcessFluidTicks(world) == 1 &&
            ReferenceEquals(world.GetFluidState(position).Fluid, Fluids.FLOWING_LAVA) &&
            world.GetFluidState(position).GetAmount() == 6 &&
            !world.GetFluidState(position).IsSource(),
            "Lava must retain its flowing state and drop two levels when source conversion is disabled.");
    }

    private static void CheckLavaReactsWithWaterBelow()
    {
        var world = CreateWorld(0x4C41564157415452L);
        BlockPos lavaPosition = new(4, 20, 4);
        BlockPos waterPosition = lavaPosition.Below();
        Require(
            world.SetBlock(waterPosition, Blocks.WATER.DefaultState, updateFlags: 2) &&
            world.SetBlock(lavaPosition, Blocks.LAVA.DefaultState, updateFlags: 2),
            "The lava and water contact fixture must be placed before executing the lava tick.");

        world.ScheduleFluidTick(lavaPosition, Fluids.LAVA, delay: 1);
        Require(
            ProcessFluidTicks(world) == 1 &&
            ReferenceEquals(world.GetBlockState(waterPosition).Block, Blocks.STONE) &&
            world.GetFluidState(lavaPosition).IsSourceOfType(Fluids.LAVA),
            "Downward lava flow into a liquid water block must convert the water position to stone.");
    }

    private static void CheckFluidSpecificReplacementRules()
    {
        var waterWorld = CreateWorld(0x5741544552524550L);
        BlockPos waterPosition = new(4, 21, 4);
        BlockPos tallLavaPosition = waterPosition.Below();
        Require(
            waterWorld.SetBlock(tallLavaPosition.Below(), Blocks.STONE.DefaultState, updateFlags: 2) &&
            waterWorld.SetBlock(tallLavaPosition, Blocks.LAVA.DefaultState.SetValue(LiquidBlock.LEVEL, 3), updateFlags: 2) &&
            waterWorld.SetBlock(waterPosition, Blocks.WATER.DefaultState, updateFlags: 2),
            "The tall-lava replacement fixture must have support and a source of water above it.");

        waterWorld.ScheduleFluidTick(waterPosition, Fluids.WATER, delay: 1);
        Require(
            ProcessFluidTicks(waterWorld) == 1 &&
            ReferenceEquals(waterWorld.GetFluidState(tallLavaPosition).Fluid, Fluids.FLOWING_WATER) &&
            waterWorld.GetFluidState(tallLavaPosition).GetValue(FlowingFluid.FALLING),
            "Water must replace sufficiently tall lava when flowing downward.");

        var shallowLavaWorld = CreateWorld(0x5348414C4C4F574CL);
        BlockPos shallowWaterPosition = new(4, 21, 4);
        BlockPos shallowLavaPosition = shallowWaterPosition.Below();
        Require(
            shallowLavaWorld.SetBlock(shallowLavaPosition.Below(), Blocks.STONE.DefaultState, updateFlags: 2) &&
            shallowLavaWorld.SetBlock(shallowLavaPosition, Blocks.LAVA.DefaultState.SetValue(LiquidBlock.LEVEL, 5), updateFlags: 2) &&
            shallowLavaWorld.SetBlock(shallowWaterPosition.North(), Blocks.STONE.DefaultState, updateFlags: 2) &&
            shallowLavaWorld.SetBlock(shallowWaterPosition.South(), Blocks.STONE.DefaultState, updateFlags: 2) &&
            shallowLavaWorld.SetBlock(shallowWaterPosition.East(), Blocks.STONE.DefaultState, updateFlags: 2) &&
            shallowLavaWorld.SetBlock(shallowWaterPosition.West(), Blocks.STONE.DefaultState, updateFlags: 2) &&
            shallowLavaWorld.SetBlock(shallowWaterPosition, Blocks.WATER.DefaultState, updateFlags: 2),
            "The shallow-lava replacement fixture must isolate the water source above a below-threshold lava state.");

        shallowLavaWorld.ScheduleFluidTick(shallowWaterPosition, Fluids.WATER, delay: 1);
        Require(
            ProcessFluidTicks(shallowLavaWorld) == 0 &&
            ReferenceEquals(shallowLavaWorld.GetFluidState(shallowLavaPosition).Fluid, Fluids.FLOWING_LAVA) &&
            shallowLavaWorld.GetFluidState(shallowWaterPosition).IsSourceOfType(Fluids.WATER),
            "Water must not replace shallow lava or report a change when every alternate flow path is blocked.");

        var lateralWorld = CreateWorld(0x4C4156414C415445L);
        BlockPos lavaPosition = new(4, 20, 4);
        BlockPos waterNeighbour = lavaPosition.East();
        Require(
            lateralWorld.SetBlock(lavaPosition.Below(), Blocks.STONE.DefaultState, updateFlags: 2) &&
            lateralWorld.SetBlock(lavaPosition.North(), Blocks.STONE.DefaultState, updateFlags: 2) &&
            lateralWorld.SetBlock(lavaPosition.South(), Blocks.STONE.DefaultState, updateFlags: 2) &&
            lateralWorld.SetBlock(lavaPosition.West(), Blocks.STONE.DefaultState, updateFlags: 2) &&
            lateralWorld.SetBlock(lavaPosition, Blocks.LAVA.DefaultState, updateFlags: 2) &&
            lateralWorld.SetBlock(waterNeighbour, Blocks.WATER.DefaultState, updateFlags: 2),
            "The lateral lava-water fixture must isolate water as the only horizontal outlet.");

        lateralWorld.ScheduleFluidTick(lavaPosition, Fluids.LAVA, delay: 1);
        Require(
            ProcessFluidTicks(lateralWorld) == 0 &&
            lateralWorld.GetFluidState(waterNeighbour).IsSourceOfType(Fluids.WATER) &&
            lateralWorld.GetFluidState(lavaPosition).IsSourceOfType(Fluids.LAVA),
            "Lava must not replace water through a horizontal connection or report a change when all other outlets are blocked.");
    }

    private static void CheckStaleFluidTicksAreIgnored()
    {
        var world = CreateWorld(0x5354414C45464C55L);
        BlockPos position = new(4, 20, 4);
        Require(
            world.SetBlock(position, Blocks.WATER.DefaultState, updateFlags: 2),
            "The stale fluid-tick fixture must be placed before scheduling.");

        world.ScheduleFluidTick(position, Fluids.WATER, delay: 1);
        Require(
            world.SetBlock(position, Blocks.STONE.DefaultState, updateFlags: 2),
            "The fluid source must be replaced before its scheduled tick executes.");

        Require(
            ProcessFluidTicks(world) == 0 &&
            ReferenceEquals(world.GetBlockState(position).Block, Blocks.STONE),
            "A stale fluid tick must not replace a block after its fluid state has changed.");
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
