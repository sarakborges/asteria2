using Asteria.Content.Blocks;
using Asteria.Content.Fluids;
using Asteria.Core;
using Asteria.World;
using Asteria.World.Level;
using Asteria.World.Ticks;

internal static class RandomBlockTickChecks
{
    public static void Run()
    {
        _ = Blocks.AIR;
        var world = new OverworldWorld(
            0x52414E444F4D544BL,
            LevelHeightAccessor.Create(-16, 48));
        var leaves = new LeavesBlock(
            BlockProperties.Of().NoOcclusion().RandomTicks().Strength(0.2f),
            createIntrusiveRegistryHolder: false);
        leaves.InitializeStateCaches();
        var nonTickingLeavesBlock = new LeavesBlock(
            BlockProperties.Of().NoOcclusion().Strength(0.2f),
            createIntrusiveRegistryHolder: false);
        nonTickingLeavesBlock.InitializeStateCaches();

        BlockPos nonTickingLeaves = new(6, 20, 0);
        BlockPos decayingLeaves = new(0, 20, 0);
        BlockPos persistentLeaves = new(1, 20, 0);
        BlockPos supportedLeaves = new(2, 20, 0);
        BlockPos meltingSnow = new(3, 20, 0);
        BlockPos meltingIce = new(4, 20, 0);
        BlockPos evaporatingIce = new(5, 20, 0);

        Require(
            world.SetBlock(nonTickingLeaves, nonTickingLeavesBlock.DefaultState, updateFlags: 2) &&
            world.SetBlock(decayingLeaves, leaves.DefaultState, updateFlags: 2) &&
            world.SetBlock(
                persistentLeaves,
                leaves.CreatePlacementState(persistent: true, waterlogged: false),
                updateFlags: 2) &&
            world.SetBlock(
                supportedLeaves,
                leaves.DefaultState.SetValue(LeavesBlock.DISTANCE, 6),
                updateFlags: 2) &&
            world.SetBlock(meltingSnow, Blocks.SNOW.DefaultState, updateFlags: 2) &&
            world.SetBlock(meltingIce, Blocks.ICE.DefaultState, updateFlags: 2) &&
            world.SetBlock(evaporatingIce, Blocks.ICE.DefaultState, updateFlags: 2),
            "Random-ticking blocks must be placed before executing their handlers.");

        int processed = world.ProcessRandomBlockTicks(
        [
            new RandomBlockTick(nonTickingLeaves, BlockLight: 0, WaterEvaporates: false),
            new RandomBlockTick(decayingLeaves, BlockLight: 0, WaterEvaporates: false),
            new RandomBlockTick(persistentLeaves, BlockLight: 0, WaterEvaporates: false),
            new RandomBlockTick(supportedLeaves, BlockLight: 0, WaterEvaporates: false),
            new RandomBlockTick(meltingSnow, BlockLight: 12, WaterEvaporates: false),
            new RandomBlockTick(meltingIce, BlockLight: 12, WaterEvaporates: false),
            new RandomBlockTick(evaporatingIce, BlockLight: 12, WaterEvaporates: true)
        ]);

        Require(
            processed == 4 &&
            world.GetBlockState(decayingLeaves).IsAir &&
            world.GetBlockState(meltingSnow).IsAir &&
            world.GetBlockState(meltingIce).Block == Blocks.WATER &&
            world.GetBlockState(evaporatingIce).IsAir,
            "Random ticks must decay unsupported leaves, melt snow, and melt ice to water or air by dimension.");

        Require(
            ReferenceEquals(world.GetBlockState(nonTickingLeaves).Block, nonTickingLeavesBlock) &&
            ReferenceEquals(world.GetBlockState(persistentLeaves).Block, leaves) &&
            ReferenceEquals(world.GetBlockState(supportedLeaves).Block, leaves),
            "Persistent leaves and leaves within distance six must survive random ticks.");
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
