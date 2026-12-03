using Asteria.Content.Blocks.StateProperties;
using Asteria.Core;

namespace Asteria.Content.Blocks;

/// <summary>
/// Axis-oriented block behavior matching Minecraft Java 26.3 RotatedPillarBlock.
/// </summary>
public class RotatedPillarBlock : Block
{
    public static readonly EnumProperty<Direction.Axis> AXIS = BlockStateProperties.AXIS;

    public RotatedPillarBlock(BlockProperties properties)
        : base(properties)
    {
        RegisterDefaultState(DefaultState.SetValue(AXIS, Direction.Axis.Y));
    }

    protected override void CreateBlockStateDefinition(StateDefinitionBuilder builder) =>
        builder.Add(AXIS);

    protected override BlockState Rotate(BlockState state, Rotation rotation)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(rotation);
        return RotatePillar(state, rotation);
    }

    public static BlockState RotatePillar(BlockState state, Rotation rotation)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(rotation);

        if (!ReferenceEquals(rotation, Rotation.CLOCKWISE_90) &&
            !ReferenceEquals(rotation, Rotation.COUNTERCLOCKWISE_90))
        {
            return state;
        }

        Direction.Axis axis = state.GetValue(AXIS);
        if (ReferenceEquals(axis, Direction.Axis.X))
            return state.SetValue(AXIS, Direction.Axis.Z);
        if (ReferenceEquals(axis, Direction.Axis.Z))
            return state.SetValue(AXIS, Direction.Axis.X);

        return state;
    }

    /// <summary>
    /// Placement adapter for the current world/block API, which does not expose player placement contexts.
    /// </summary>
    public BlockState CreatePlacementState(Direction clickedFace)
    {
        ArgumentNullException.ThrowIfNull(clickedFace);
        return DefaultState.SetValue(AXIS, clickedFace.GetAxis());
    }
}
