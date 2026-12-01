using Asteria.Content.Blocks.StateProperties;
using Asteria.Core;

namespace Asteria.Content.Blocks;

/// <summary>
/// Fence-gate state and orientation contract. Redstone and player interaction behavior
/// are intentionally outside this block-system scope.
/// </summary>
public sealed class FenceGateBlock : Block
{
    public static readonly EnumProperty<Direction> FACING = BlockStateProperties.HORIZONTAL_FACING;
    public static readonly BooleanProperty OPEN = BlockStateProperties.OPEN;
    public static readonly BooleanProperty IN_WALL = BlockStateProperties.IN_WALL;

    public FenceGateBlock(BlockProperties properties)
        : this(properties, createIntrusiveRegistryHolder: true)
    {
    }

    internal FenceGateBlock(BlockProperties properties, bool createIntrusiveRegistryHolder)
        : base(properties, createIntrusiveRegistryHolder)
    {
        RegisterDefaultState(
            DefaultState
                .SetValue(FACING, Direction.NORTH)
                .SetValue(OPEN, false)
                .SetValue(IN_WALL, false));
    }

    protected override void CreateBlockStateDefinition(StateDefinitionBuilder builder)
    {
        builder.Add(FACING);
        builder.Add(OPEN);
        builder.Add(IN_WALL);
    }

    public BlockState CreatePlacementState(Direction facing, bool inWall)
    {
        ArgumentNullException.ThrowIfNull(facing);
        if (!facing.GetAxis().IsHorizontal())
            throw new ArgumentException("Fence gates require horizontal facing.", nameof(facing));

        return DefaultState
            .SetValue(FACING, facing)
            .SetValue(IN_WALL, inWall);
    }

    public static bool ConnectsToDirection(BlockState state, Direction direction)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(direction);
        return state.GetValue(FACING).GetAxis() == direction.GetClockWise().GetAxis();
    }

    protected override BlockState Rotate(BlockState state, Rotation rotation) =>
        state.SetValue(FACING, rotation.Rotate(state.GetValue(FACING)));

    protected override BlockState Mirror(BlockState state, Mirror mirror) =>
        state.SetValue(FACING, mirror.MirrorDirection(state.GetValue(FACING)));
}
