using Asteria.Content.Blocks;
using Asteria.Core;

internal static class FenceGateBlockChecks
{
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

        BlockState placed = gate.CreatePlacementState(Direction.EAST, inWall: true);
        Require(
            placed.GetValue(FenceGateBlock.FACING) == Direction.EAST &&
            placed.GetValue(FenceGateBlock.IN_WALL),
            "Fence-gate placement must preserve horizontal facing and in-wall state.");

        RequireThrows<ArgumentException>(
            () => gate.CreatePlacementState(Direction.UP, inWall: false),
            "Fence gates must reject vertical placement facings.");

        BlockState rotated = state.Rotate(Rotation.CLOCKWISE_90);
        Require(
            rotated.GetValue(FenceGateBlock.FACING) == Direction.EAST,
            "Fence-gate facing must rotate with the block.");
    }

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
