using Asteria.Content.Blocks.StateProperties;
using Asteria.Content.Fluids;
using BuiltInFluids = Asteria.Content.Fluids.Fluids;
using Asteria.Core;
using Asteria.Core.Mathematics;
using Asteria.Core.Shapes;
using Asteria.World;
using Asteria.World.Pathfinding;

namespace Asteria.Content.Blocks;

/// <summary>
/// Minecraft Java 26.3 stair state, shape, rotation and neighbour-corner behavior.
/// Placement input is exposed as a data-level method because Asteria's item placement
/// context is not part of the current block-content scope.
/// </summary>
public class StairBlock : Block
{
    public static readonly EnumProperty<Direction> FACING = BlockStateProperties.HORIZONTAL_FACING;
    public static readonly EnumProperty<StairHalf> HALF = BlockStateProperties.HALF;
    public static readonly EnumProperty<StairsShape> SHAPE = BlockStateProperties.STAIR_SHAPE;
    public static readonly BooleanProperty WATERLOGGED = BlockStateProperties.WATERLOGGED;

    private static readonly VoxelShape SHAPE_OUTER = Shapes.Or(
        Shapes.Box(0.0, 0.0, 0.0, 1.0, 0.5, 1.0),
        Shapes.Box(0.0, 0.5, 0.0, 0.5, 1.0, 0.5));

    private static readonly VoxelShape SHAPE_STRAIGHT =
        Shapes.Or(SHAPE_OUTER, Shapes.Rotate(SHAPE_OUTER, OctahedralGroup.BLOCK_ROT_Y_90));

    private static readonly VoxelShape SHAPE_INNER =
        Shapes.Or(SHAPE_STRAIGHT, Shapes.Rotate(SHAPE_STRAIGHT, OctahedralGroup.BLOCK_ROT_Y_90));

    private static readonly IReadOnlyDictionary<Direction, VoxelShape> SHAPE_BOTTOM_OUTER =
        Shapes.RotateHorizontal(SHAPE_OUTER);
    private static readonly IReadOnlyDictionary<Direction, VoxelShape> SHAPE_BOTTOM_STRAIGHT =
        Shapes.RotateHorizontal(SHAPE_STRAIGHT);
    private static readonly IReadOnlyDictionary<Direction, VoxelShape> SHAPE_BOTTOM_INNER =
        Shapes.RotateHorizontal(SHAPE_INNER);
    private static readonly IReadOnlyDictionary<Direction, VoxelShape> SHAPE_TOP_OUTER =
        Shapes.RotateHorizontal(SHAPE_OUTER, OctahedralGroup.INVERT_Y);
    private static readonly IReadOnlyDictionary<Direction, VoxelShape> SHAPE_TOP_STRAIGHT =
        Shapes.RotateHorizontal(SHAPE_STRAIGHT, OctahedralGroup.INVERT_Y);
    private static readonly IReadOnlyDictionary<Direction, VoxelShape> SHAPE_TOP_INNER =
        Shapes.RotateHorizontal(SHAPE_INNER, OctahedralGroup.INVERT_Y);

    public BlockState BaseState { get; }
    public Block BaseBlock => BaseState.Block;

    public StairBlock(BlockState baseState, BlockProperties properties)
        : this(baseState, properties, createIntrusiveRegistryHolder: true)
    {
    }

    internal StairBlock(
        BlockState baseState,
        BlockProperties properties,
        bool createIntrusiveRegistryHolder)
        : base(properties, createIntrusiveRegistryHolder)
    {
        BaseState = baseState ?? throw new ArgumentNullException(nameof(baseState));

        RegisterDefaultState(
            DefaultState
                .SetValue(FACING, Direction.NORTH)
                .SetValue(HALF, StairHalf.BOTTOM)
                .SetValue(SHAPE, StairsShape.STRAIGHT)
                .SetValue(WATERLOGGED, false));
    }

    protected override void CreateBlockStateDefinition(StateDefinitionBuilder builder)
    {
        builder.Add(FACING);
        builder.Add(HALF);
        builder.Add(SHAPE);
        builder.Add(WATERLOGGED);
    }

    public override VoxelShape GetShape(BlockState state, BlockGetter level, BlockPos position)
    {
        bool isBottom = state.GetValue(HALF) == StairHalf.BOTTOM;
        Direction facing = state.GetValue(FACING);
        StairsShape shape = state.GetValue(SHAPE);

        IReadOnlyDictionary<Direction, VoxelShape> shapeByDirection = shape switch
        {
            StairsShape.STRAIGHT => isBottom ? SHAPE_BOTTOM_STRAIGHT : SHAPE_TOP_STRAIGHT,
            StairsShape.OUTER_LEFT or StairsShape.OUTER_RIGHT =>
                isBottom ? SHAPE_BOTTOM_OUTER : SHAPE_TOP_OUTER,
            StairsShape.INNER_LEFT or StairsShape.INNER_RIGHT =>
                isBottom ? SHAPE_BOTTOM_INNER : SHAPE_TOP_INNER,
            _ => throw new ArgumentOutOfRangeException(nameof(state))
        };

        Direction shapeDirection = shape switch
        {
            StairsShape.STRAIGHT or StairsShape.OUTER_LEFT or StairsShape.INNER_RIGHT => facing,
            StairsShape.INNER_LEFT => facing.GetCounterClockWise(),
            StairsShape.OUTER_RIGHT => facing.GetClockWise(),
            _ => throw new ArgumentOutOfRangeException(nameof(state))
        };

        return shapeByDirection[shapeDirection];
    }

    public override bool UseShapeForLightOcclusion(BlockState state) => true;

    public override FluidState GetFluidState(BlockState state) =>
        state.GetValue(WATERLOGGED)
            ? BuiltInFluids.WATER.DefaultFluidState
            : base.GetFluidState(state);

    public override bool IsPathfindable(BlockState state, PathComputationType type) => false;

    public float GetExplosionResistance() => BaseBlock.ExplosionResistance;

    /// <summary>
    /// Builds the state produced by stair placement and derives its corner shape from neighbours.
    /// </summary>
    public BlockState CreatePlacementState(
        Direction facing,
        StairHalf half,
        bool waterlogged,
        BlockGetter level,
        BlockPos position)
    {
        ArgumentNullException.ThrowIfNull(facing);
        ArgumentNullException.ThrowIfNull(level);
        ArgumentNullException.ThrowIfNull(position);

        if (!facing.IsHorizontal())
            throw new ArgumentException("Stairs must face horizontally.", nameof(facing));

        BlockState state = DefaultState
            .SetValue(FACING, facing)
            .SetValue(HALF, half)
            .SetValue(WATERLOGGED, waterlogged);

        return state.SetValue(SHAPE, GetStairsShape(state, level, position));
    }

    /// <summary>
    /// Recomputes the corner state after a horizontal neighbour changes.
    /// Water tick scheduling belongs to the level tick system, not this block-state calculation.
    /// </summary>
    public override BlockState UpdateShape(
        BlockState state,
        BlockGetter level,
        BlockPos position,
        Direction directionToNeighbour)
    {
        ArgumentNullException.ThrowIfNull(directionToNeighbour);
        return directionToNeighbour.IsHorizontal()
            ? state.SetValue(SHAPE, GetStairsShape(state, level, position))
            : state;
    }

    public static bool IsStairs(BlockState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        return state.Block is StairBlock;
    }

    /// <summary>
    /// Applies the 26.3 outer-first neighbour rule; stairs on opposite halves do not connect.
    /// </summary>
    public static StairsShape GetStairsShape(
        BlockState state,
        BlockGetter level,
        BlockPos position)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(level);
        ArgumentNullException.ThrowIfNull(position);

        Direction facing = state.GetValue(FACING);
        StairHalf half = state.GetValue(HALF);
        BlockState behindState = level.GetBlockState(position.Relative(facing));

        if (IsStairs(behindState) && half == behindState.GetValue(HALF))
        {
            Direction behindFacing = behindState.GetValue(FACING);
            if (!ReferenceEquals(behindFacing.GetAxis(), facing.GetAxis()) &&
                CanTakeShape(state, level, position, behindFacing.GetOpposite()))
            {
                return ReferenceEquals(behindFacing, facing.GetCounterClockWise())
                    ? StairsShape.OUTER_LEFT
                    : StairsShape.OUTER_RIGHT;
            }
        }

        BlockState frontState = level.GetBlockState(position.Relative(facing.GetOpposite()));
        if (IsStairs(frontState) && half == frontState.GetValue(HALF))
        {
            Direction frontFacing = frontState.GetValue(FACING);
            if (!ReferenceEquals(frontFacing.GetAxis(), facing.GetAxis()) &&
                CanTakeShape(state, level, position, frontFacing))
            {
                return ReferenceEquals(frontFacing, facing.GetCounterClockWise())
                    ? StairsShape.INNER_LEFT
                    : StairsShape.INNER_RIGHT;
            }
        }

        return StairsShape.STRAIGHT;
    }

    private static bool CanTakeShape(
        BlockState state,
        BlockGetter level,
        BlockPos position,
        Direction neighbour)
    {
        BlockState neighbourState = level.GetBlockState(position.Relative(neighbour));
        return !IsStairs(neighbourState) ||
               !ReferenceEquals(neighbourState.GetValue(FACING), state.GetValue(FACING)) ||
               neighbourState.GetValue(HALF) != state.GetValue(HALF);
    }

    protected override BlockState Rotate(BlockState state, Rotation rotation) =>
        state.SetValue(FACING, rotation.Rotate(state.GetValue(FACING)));

    protected override BlockState Mirror(BlockState state, Mirror mirror)
    {
        Direction facing = state.GetValue(FACING);
        StairsShape shape = state.GetValue(SHAPE);

        if (ReferenceEquals(mirror, global::Asteria.Content.Blocks.Mirror.LEFT_RIGHT) &&
            ReferenceEquals(facing.GetAxis(), Direction.Axis.Z))
        {
            return state.Rotate(Rotation.CLOCKWISE_180).SetValue(SHAPE, shape switch
            {
                StairsShape.OUTER_LEFT => StairsShape.OUTER_RIGHT,
                StairsShape.INNER_RIGHT => StairsShape.INNER_LEFT,
                StairsShape.INNER_LEFT => StairsShape.INNER_RIGHT,
                StairsShape.OUTER_RIGHT => StairsShape.OUTER_LEFT,
                _ => shape
            });
        }

        if (ReferenceEquals(mirror, global::Asteria.Content.Blocks.Mirror.FRONT_BACK) &&
            ReferenceEquals(facing.GetAxis(), Direction.Axis.X))
        {
            return state.Rotate(Rotation.CLOCKWISE_180).SetValue(SHAPE, shape switch
            {
                StairsShape.OUTER_LEFT => StairsShape.OUTER_RIGHT,
                StairsShape.OUTER_RIGHT => StairsShape.OUTER_LEFT,
                _ => shape
            });
        }

        return base.Mirror(state, mirror);
    }
}
