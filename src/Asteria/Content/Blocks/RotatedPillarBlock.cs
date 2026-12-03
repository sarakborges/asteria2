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

        return state.GetValue(AXIS) switch
        {
            Direction.Axis.X => state.SetValue(AXIS, Direction.Axis.Z),
            Direction.Axis.Z => state.SetValue(AXIS, Direction.Axis.X),
            _ => state
        };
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
