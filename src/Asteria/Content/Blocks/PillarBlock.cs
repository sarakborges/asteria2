using Asteria.Content.Blocks.StateProperties;
using Asteria.Core;

namespace Asteria.Content.Blocks;

/// <summary>
/// Axis-oriented full-cube block behavior shared by quartz pillars and other column blocks.
/// </summary>
public sealed class PillarBlock : Block
{
    public static readonly EnumProperty<Direction.Axis> AXIS = BlockStateProperties.AXIS;

    public PillarBlock(BlockProperties properties)
        : base(properties)
    {
        RegisterDefaultState(DefaultState.SetValue(AXIS, Direction.Axis.Y));
    }

    protected override void CreateBlockStateDefinition(StateDefinitionBuilder builder)
    {
        builder.Add(AXIS);
    }

    protected override BlockState Rotate(BlockState state, Rotation rotation)
    {
        Direction.Axis currentAxis = state.GetValue(AXIS);
        Direction rotatedDirection = rotation.Rotate(currentAxis.GetPositive());
        return state.SetValue(AXIS, rotatedDirection.GetAxis());
    }
}
