using Asteria.Content.Blocks.StateProperties;
using Asteria.Core;
using Asteria.Core.Shapes;
using Asteria.World;
using Asteria.World.Pathfinding;
using Asteria.World.LevelGen;
using Asteria.World.Ticks;

namespace Asteria.Content.Blocks;

/// <summary>
/// Layered snow geometry, support and pathfinding behavior. Item replacement and
/// light-driven random melting are handled by later interaction/tick systems.
/// </summary>
public sealed class SnowLayerBlock : Block, IRandomBlockTickHandler
{
    public const int MAX_HEIGHT = 8;
    public const int HEIGHT_IMPASSABLE = 5;
    public static readonly IntegerProperty LAYERS = BlockStateProperties.LAYERS;

    private static readonly VoxelShape[] SHAPES = Enumerable.Range(0, MAX_HEIGHT + 1)
        .Select(static layers => Shapes.Box(0.0, 0.0, 0.0, 1.0, layers * 2.0 / 16.0, 1.0))
        .ToArray();

    public SnowLayerBlock(BlockProperties properties)
        : this(properties, createIntrusiveRegistryHolder: true)
    {
    }

    internal SnowLayerBlock(BlockProperties properties, bool createIntrusiveRegistryHolder)
        : base(properties, createIntrusiveRegistryHolder)
    {
        RegisterDefaultState(DefaultState.SetValue(LAYERS, 1));
    }

    protected override void CreateBlockStateDefinition(StateDefinitionBuilder builder) =>
        builder.Add(LAYERS);

    public override VoxelShape GetShape(BlockState state, BlockGetter level, BlockPos position) =>
        SHAPES[state.GetValue(LAYERS)];

    public override VoxelShape GetCollisionShape(BlockState state, BlockGetter level, BlockPos position) =>
        SHAPES[state.GetValue(LAYERS) - 1];

    public override VoxelShape GetBlockSupportShape(BlockState state, BlockGetter level, BlockPos position) =>
        SHAPES[state.GetValue(LAYERS)];

    public override VoxelShape GetVisualShape(BlockState state, BlockGetter level, BlockPos position) =>
        SHAPES[state.GetValue(LAYERS)];

    public override bool UseShapeForLightOcclusion(BlockState state) => true;

    public override float GetShadeBrightness(BlockState state, BlockGetter level, BlockPos position) =>
        state.GetValue(LAYERS) == MAX_HEIGHT ? 0.2f : 1.0f;

    public override bool IsPathfindable(BlockState state, PathComputationType type) =>
        type == PathComputationType.LAND && state.GetValue(LAYERS) < HEIGHT_IMPASSABLE;

    public override bool CanSurvive(BlockState state, BlockGetter level, BlockPos position)
    {
        BlockPos belowPosition = position.Below();
        BlockState belowState = level.GetBlockState(belowPosition);

        if (belowState.Is(BlockTags.CannotSupportSnowLayer))
            return false;

        if (belowState.Is(BlockTags.SupportOverrideSnowLayer))
            return true;

        return Block.IsFaceFull(
                   belowState.GetCollisionShape(level, belowPosition),
                   Direction.UP) ||
               belowState.Block is SnowLayerBlock &&
               belowState.GetValue(LAYERS) == MAX_HEIGHT;
    }

    public bool ShouldMelt(int blockLight, int lightDampening) => blockLight > 11 - lightDampening;

    public bool ExecuteRandomTick(WorldGenLevel level, RandomBlockTick tick)
    {
        BlockState state = level.GetBlockState(tick.Position);
        if (!ReferenceEquals(state.Block, this) ||
            !ShouldMelt(tick.BlockLight, state.GetLightDampening()))
        {
            return false;
        }

        return level.SetBlock(tick.Position, Blocks.AIR.DefaultState, updateFlags: 3);
    }

    public BlockState UpdateShape(BlockState state, BlockGetter level, BlockPos position) =>
        CanSurvive(state, level, position)
            ? state
            : Blocks.AIR.DefaultState;

    public BlockState CreatePlacementState(int layers)
    {
        if (layers is < 1 or > MAX_HEIGHT)
            throw new ArgumentOutOfRangeException(nameof(layers), layers, "Snow layers must be between 1 and 8.");

        return DefaultState.SetValue(LAYERS, layers);
    }
}
