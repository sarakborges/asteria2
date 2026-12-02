using Asteria.Content.Blocks;
using Asteria.Content.Blocks.StateProperties;
using Asteria.Content.Fluids;
using Asteria.Core;
using Asteria.World;
using Asteria.World.Level;
using Asteria.World.Ticks;

internal static class WaterloggedBlockTickChecks
{
    private sealed class GenericWaterloggedBlock : Block
    {
        public GenericWaterloggedBlock()
            : base(BlockProperties.Of().NoOcclusion(), createIntrusiveRegistryHolder: false)
        {
            InitializeStateCaches();
        }

        protected override void CreateBlockStateDefinition(StateDefinitionBuilder builder) =>
            builder.Add(BlockStateProperties.WATERLOGGED);
    }

    private sealed class WaterloggedDoublePlantBlock : DoublePlantBlock
    {
        public WaterloggedDoublePlantBlock()
            : base(BlockProperties.Of().NoCollision(), createIntrusiveRegistryHolder: false)
        {
        }

        protected override void CreateBlockStateDefinition(StateDefinitionBuilder builder)
        {
            base.CreateBlockStateDefinition(builder);
            builder.Add(BlockStateProperties.WATERLOGGED);
        }
    }

    public static void Run()
    {
        _ = Blocks.AIR;
        var world = new OverworldWorld(
            0x5741544552544943L,
            LevelHeightAccessor.Create(-16, 48));

        var fence = new FenceBlock(BlockProperties.Of().NoOcclusion(), createIntrusiveRegistryHolder: false);
        var bars = new IronBarsBlock(BlockProperties.Of().NoOcclusion(), createIntrusiveRegistryHolder: false);
        var wall = new WallBlock(BlockProperties.Of().NoOcclusion(), createIntrusiveRegistryHolder: false);
        var plant = new WaterloggedDoublePlantBlock();
        fence.InitializeStateCaches();
        bars.InitializeStateCaches();
        wall.InitializeStateCaches();
        plant.InitializeStateCaches();

        BlockPos fencePosition = new(0, 20, 0);
        BlockPos barsPosition = new(1, 20, 0);
        BlockPos wallPosition = new(2, 20, 0);
        BlockPos plantPosition = new(3, 20, 0);

        Require(
            world.SetBlock(fencePosition, fence.DefaultState.SetValue(CrossCollisionBlock.WATERLOGGED, true), 2) &&
            world.SetBlock(barsPosition, bars.DefaultState.SetValue(CrossCollisionBlock.WATERLOGGED, true), 2) &&
            world.SetBlock(wallPosition, wall.DefaultState.SetValue(WallBlock.WATERLOGGED, true), 2) &&
            world.SetBlock(plantPosition.Below(), Blocks.DIRT.DefaultState, 2) &&
            world.SetBlock(plantPosition, plant.DefaultState.SetValue(BlockStateProperties.WATERLOGGED, true), 2),
            "Waterlogged block fixtures must be placed before testing neighbour updates.");

        Require(
            world.SetBlock(fencePosition.North(), Blocks.STONE.DefaultState, 2) &&
            world.SetBlock(barsPosition.North(), Blocks.STONE.DefaultState, 2) &&
            world.SetBlock(wallPosition.North(), Blocks.STONE.DefaultState, 2),
            "Neighbour blocks must be present before testing virtual shape dispatch.");

        Block fenceBlock = fence;
        Block barsBlock = bars;
        Block wallBlock = wall;
        Block plantBlock = plant;

        BlockState updatedFence = fenceBlock.UpdateShape(
            world.GetBlockState(fencePosition),
            world,
            fencePosition,
            Direction.NORTH);
        BlockState updatedBars = barsBlock.UpdateShape(
            world.GetBlockState(barsPosition),
            world,
            barsPosition,
            Direction.NORTH);
        BlockState updatedWall = wallBlock.UpdateShape(
            world.GetBlockState(wallPosition),
            world,
            wallPosition,
            Direction.NORTH);
        BlockState updatedPlant = plantBlock.UpdateShape(
            world.GetBlockState(plantPosition),
            world,
            plantPosition,
            Direction.UP,
            Blocks.AIR.DefaultState);

        Require(
            updatedFence.GetValue(CrossCollisionBlock.NORTH) &&
            updatedBars.GetValue(CrossCollisionBlock.NORTH) &&
            updatedWall.GetValue(WallBlock.NORTH_WALL) != WallSide.NONE,
            "Base-typed neighbour updates must dispatch to fence, iron-bar and wall connection logic.");
        Require(
            ReferenceEquals(updatedPlant, Blocks.AIR.DefaultState),
            "Base-typed double-plant updates must remove a lower half without its upper partner.");

        var gate = new FenceGateBlock(
            BlockProperties.Of(),
            createIntrusiveRegistryHolder: false);
        gate.InitializeStateCaches();
        BlockPos gatePosition = new(4, 20, 0);
        Require(
            world.SetBlock(gatePosition, gate.DefaultState, 2) &&
            world.SetBlock(gatePosition.East(), Blocks.COBBLESTONE_WALL.DefaultState, 2),
            "The fence-gate worldgen fixture must be placed before shape dispatch.");
        Block gateBlock = gate;
        Asteria.World.LevelGen.WorldGenLevel worldGenLevel = world;
        BlockState updatedGate = gateBlock.UpdateShape(
            gate.DefaultState,
            worldGenLevel,
            gatePosition,
            Direction.EAST,
            Blocks.COBBLESTONE_WALL.DefaultState);
        Require(
            updatedGate.GetValue(FenceGateBlock.IN_WALL),
            "The base WorldGenLevel overload must forward neighbour state to a BlockGetter override.");

        var stairs = new StairBlock(
            Blocks.STONE.DefaultState,
            BlockProperties.Of().NoOcclusion(),
            createIntrusiveRegistryHolder: false);
        stairs.InitializeStateCaches();
        BlockPos stairPosition = new(6, 20, 0);
        BlockState stairState = stairs.DefaultState
            .SetValue(StairBlock.FACING, Direction.NORTH)
            .SetValue(StairBlock.HALF, StairHalf.BOTTOM);
        BlockState northStair = stairs.DefaultState
            .SetValue(StairBlock.FACING, Direction.WEST)
            .SetValue(StairBlock.HALF, StairHalf.BOTTOM);
        Require(
            world.SetBlock(stairPosition, stairState, 2) &&
            world.SetBlock(stairPosition.North(), northStair, 2),
            "The stair worldgen fixture must be placed before shape dispatch.");
        Block stairBlock = stairs;
        BlockState updatedStair = stairBlock.UpdateShape(
            stairState,
            worldGenLevel,
            stairPosition,
            Direction.NORTH);
        Require(
            updatedStair.GetValue(StairBlock.SHAPE) == StairsShape.OUTER_LEFT,
            "The base WorldGenLevel overload must forward to a BlockGetter stair override.");

        var genericWaterlogged = new GenericWaterloggedBlock();
        Block genericBlock = genericWaterlogged;
        BlockPos genericPosition = new(8, 20, 0);
        BlockPos genericNeighbourPosition = new(9, 20, 0);
        BlockState genericState = genericBlock.DefaultState.SetValue(BlockStateProperties.WATERLOGGED, true);
        Require(
            world.SetBlock(genericPosition, genericState, 2) &&
            world.SetBlock(genericNeighbourPosition, genericState, 2),
            "Generic waterlogged block fixtures must be placed before base shape updates.");
        RequireArgumentNull(
            () => genericBlock.UpdateShape(
                null!,
                EmptyBlockGetter.Instance,
                genericPosition,
                Direction.NORTH,
                null!),
            "state",
            "The base BlockGetter overload must validate arguments in signature order.");

        BlockState genericUpdate = genericBlock.UpdateShape(
            genericState,
            worldGenLevel,
            genericPosition,
            Direction.NORTH);
        BlockState genericNeighbourUpdate = genericBlock.UpdateShape(
            genericState,
            worldGenLevel,
            genericNeighbourPosition,
            Direction.NORTH,
            Blocks.AIR.DefaultState);
        Require(
            ReferenceEquals(genericUpdate, genericState) &&
            ReferenceEquals(genericNeighbourUpdate, genericState),
            "The base WorldGenLevel shape-update overloads must preserve an unchanged generic block state.");

        Require(
            world.GetFluidState(plantPosition).IsSourceOfType(Fluids.WATER),
            "Blocks that expose the generic waterlogged property must receive the default source-water fluid state.");

        var fluidTicks = (ProtoChunkTicks<Fluid>)world.GetChunk(ChunkPos.Zero).GetFluidTicks();
        Require(
            fluidTicks.HasScheduledTick(fencePosition, Fluids.WATER) &&
            fluidTicks.HasScheduledTick(barsPosition, Fluids.WATER) &&
            fluidTicks.HasScheduledTick(wallPosition, Fluids.WATER) &&
            fluidTicks.HasScheduledTick(plantPosition, Fluids.WATER) &&
            fluidTicks.HasScheduledTick(genericPosition, Fluids.WATER) &&
            fluidTicks.HasScheduledTick(genericNeighbourPosition, Fluids.WATER),
            "Waterlogged base and specialized block shape updates must schedule water ticks.");
    }

    private static void RequireArgumentNull(
        Action action,
        string expectedParameterName,
        string message)
    {
        try
        {
            action();
        }
        catch (ArgumentNullException exception)
        {
            Require(exception.ParamName == expectedParameterName, message);
            return;
        }

        throw new InvalidOperationException(message);
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
