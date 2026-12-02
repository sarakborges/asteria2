using Asteria.Content.Blocks;
using Asteria.Content.Fluids;
using Asteria.Core;
using Asteria.Core.Shapes;
using Asteria.World;
using Asteria.World.Pathfinding;

internal static class FenceGateBlockChecks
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
        var gate = new FenceGateBlock(BlockProperties.Of(), createIntrusiveRegistryHolder: false);
        gate.InitializeStateCaches();

        Require(
            gate.StateDefinition.PossibleStates.Count == 16,
            "The non-redstone fence-gate model must expose four facings, open and in-wall booleans.");

        BlockState state = gate.DefaultState;
        Require(
            state.GetValue(FenceGateBlock.FACING) == Direction.NORTH &&
            !state.GetValue(FenceGateBlock.OPEN) &&
            !state.GetValue(FenceGateBlock.IN_WALL),
            "Fence gates must default to north-facing, closed and outside walls.");

        Require(
            FenceGateBlock.ConnectsToDirection(state, Direction.WEST) &&
            !FenceGateBlock.ConnectsToDirection(state, Direction.SOUTH),
            "Fence-gate connection must depend on whether its facing axis is perpendicular to the wall face.");

        foreach (Direction facing in new[] { Direction.NORTH, Direction.EAST, Direction.SOUTH, Direction.WEST })
        {
            foreach (Direction wallFace in new[] { Direction.NORTH, Direction.EAST, Direction.SOUTH, Direction.WEST })
            {
                BlockState facingState = state.SetValue(FenceGateBlock.FACING, facing);
                bool expected = facing.GetAxis() == wallFace.GetClockWise().GetAxis();
                Require(
                    FenceGateBlock.ConnectsToDirection(facingState, wallFace) == expected,
                    "Fence-gate connection orientation must match the vanilla axis rule for all horizontal pairs.");
            }
        }

        Require(
            NearlyEqual(gate.GetShape(state, EmptyBlockGetter.Instance, BlockPos.Zero).Bounds().MaxY, 1.0) &&
            NearlyEqual(gate.GetCollisionShape(state, EmptyBlockGetter.Instance, BlockPos.Zero).Bounds().MaxY, 1.5),
            "Closed fence gates must have a one-block outline and 1.5-block collision height.");

        BlockState inWallState = state.SetValue(FenceGateBlock.IN_WALL, true);
        Require(
            NearlyEqual(gate.GetShape(inWallState, EmptyBlockGetter.Instance, BlockPos.Zero).Bounds().MaxY, 0.8125),
            "Fence gates embedded in walls must have their upper outline trimmed by 3/16.");

        var occlusion = gate.GetOcclusionShape(state).Bounds();
        var wallOcclusion = gate.GetOcclusionShape(inWallState).Bounds();
        Require(
            NearlyEqual(occlusion.MinY, 0.3125) &&
            NearlyEqual(occlusion.MaxY, 1.0) &&
            NearlyEqual(wallOcclusion.MinY, 0.125) &&
            NearlyEqual(wallOcclusion.MaxY, 0.8125),
            "Fence-gate occlusion shapes must match normal and in-wall offsets.");

        BlockState openState = state.SetValue(FenceGateBlock.OPEN, true);
        Require(
            gate.GetCollisionShape(openState, EmptyBlockGetter.Instance, BlockPos.Zero).IsEmpty() &&
            gate.GetBlockSupportShape(openState, EmptyBlockGetter.Instance, BlockPos.Zero).IsEmpty() &&
            openState.IsPathfindable(PathComputationType.LAND) &&
            !openState.IsPathfindable(PathComputationType.WATER) &&
            openState.IsPathfindable(PathComputationType.AIR),
            "Open fence gates must remove collision and support while allowing land and air pathfinding.");

        BlockState placed = gate.CreatePlacementState(Direction.EAST, inWall: true);
        Require(
            placed.GetValue(FenceGateBlock.FACING) == Direction.EAST &&
            placed.GetValue(FenceGateBlock.IN_WALL),
            "Fence-gate placement must preserve horizontal facing and in-wall state.");

        var level = new TestBlockGetter();
        BlockPos position = BlockPos.Zero;
        level.SetBlockState(position.East(), Blocks.COBBLESTONE_WALL.DefaultState);
        BlockState contextPlacement = gate.CreatePlacementState(level, position, Direction.NORTH);
        Require(
            contextPlacement.GetValue(FenceGateBlock.IN_WALL),
            "A north/south gate must detect walls on its east/west sides during placement.");

        Block gateBlock = gate;
        BlockState wallUpdated = gateBlock.UpdateShape(
            state,
            level,
            position,
            Direction.EAST,
            Blocks.COBBLESTONE_WALL.DefaultState);
        Require(
            wallUpdated.GetValue(FenceGateBlock.IN_WALL),
            "Neighbour updates across the gate's width must recalculate its in-wall state.");

        level.SetBlockState(position.East(), Blocks.AIR.DefaultState);
        BlockState wallRemoved = gateBlock.UpdateShape(
            contextPlacement,
            level,
            position,
            Direction.EAST,
            Blocks.AIR.DefaultState);
        Require(
            !wallRemoved.GetValue(FenceGateBlock.IN_WALL),
            "A gate must leave its in-wall state when both side neighbours stop being walls.");

        BlockState unchangedAlongGate = gateBlock.UpdateShape(
            state,
            level,
            position,
            Direction.NORTH,
            Blocks.COBBLESTONE_WALL.DefaultState);
        Require(
            ReferenceEquals(unchangedAlongGate, state),
            "Neighbour updates along the gate plane must not change its in-wall state.");

        RequireThrows<ArgumentException>(
            () => gate.CreatePlacementState(Direction.UP, inWall: false),
            "Fence gates must reject vertical placement facings.");

        BlockState leftRightMirror = state.Mirror(Mirror.LEFT_RIGHT);
        Require(
            leftRightMirror.GetValue(FenceGateBlock.FACING) == Direction.SOUTH,
            "Left-right mirroring must reverse north/south fence-gate facing.");

        BlockState frontBackMirror = state.Mirror(Mirror.FRONT_BACK);
        Require(
            frontBackMirror.GetValue(FenceGateBlock.FACING) == Direction.NORTH,
            "Front-back mirroring must preserve a north-facing fence gate.");

        BlockState rotated = state.Rotate(Rotation.CLOCKWISE_90);
        Require(
            rotated.GetValue(FenceGateBlock.FACING) == Direction.EAST,
            "Fence-gate facing must rotate with the block.");

        var rotatedBounds = gate.GetShape(rotated, EmptyBlockGetter.Instance, BlockPos.Zero).Bounds();
        Require(
            NearlyEqual(rotatedBounds.MinX, 0.375) &&
            NearlyEqual(rotatedBounds.MaxX, 0.625) &&
            NearlyEqual(rotatedBounds.MinZ, 0.0) &&
            NearlyEqual(rotatedBounds.MaxZ, 1.0),
            "Fence-gate geometry must rotate its thin plane with the facing axis.");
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
