using Asteria.Content.Blocks.StateProperties;
using Asteria.Content.Fluids;
using BuiltInFluids = Asteria.Content.Fluids.Fluids;
using Asteria.Content.Materials;
using Asteria.Content.Registries;
using Asteria.Core;
using Asteria.Core.Shapes;
using Asteria.World;
using Asteria.World.LevelGen;
using Asteria.World.Pathfinding;

namespace Asteria.Content.Blocks;

/// <summary>
/// A block type definition. Its state definition precomputes every valid immutable block state.
/// </summary>
public class Block
{
    /// <summary>Global block-state ID map, populated as each state is constructed.</summary>
    public static BlockStateIdMap BlockStateRegistry { get; } = new();

    /// <summary>Returns the runtime ID of a state, using air's ID for null or unregistered states.</summary>
    public static int GetId(BlockState? blockState)
    {
        if (blockState is null)
            return 0;

        int id = BlockStateRegistry.GetId(blockState);
        return id == -1 ? 0 : id;
    }

    /// <summary>Resolves a runtime state ID, falling back to the default air state when absent.</summary>
    public static BlockState StateById(int idWithData) =>
        BlockStateRegistry.ById(idWithData) ?? Blocks.AIR.DefaultState;

    public BlockProperties Properties { get; }
    public StateDefinition StateDefinition { get; }
    public float ExplosionResistance { get; }
    public float Friction { get; }
    public float SpeedFactor { get; }
    public float JumpFactor { get; }
    public float BounceRestitution { get; }
    public float FallDistanceReduction { get; }
    public bool HasCollision { get; }
    public bool IsRandomlyTicking { get; }
    public bool DynamicShape { get; }
    public BlockState DefaultState { get; private set; } = null!;
    public Holder<Block>.Reference? BuiltInRegistryHolder { get; }
    internal Holder<Block> SolidDebugHolder { get; }

    public Block(BlockProperties properties)
        : this(properties, createIntrusiveRegistryHolder: true, configureState: null)
    {
    }

    protected Block(
        BlockProperties properties,
        bool createIntrusiveRegistryHolder,
        Action<StateDefinitionBuilder>? configureState = null)
    {
        Properties = properties ?? throw new ArgumentNullException(nameof(properties));
        ExplosionResistance = Properties.ExplosionResistanceValue;
        Friction = Properties.FrictionValue;
        SpeedFactor = Properties.SpeedFactorValue;
        JumpFactor = Properties.JumpFactorValue;
        BounceRestitution = Properties.BounceRestitutionValue;
        FallDistanceReduction = Properties.FallDistanceReductionValue;
        HasCollision = Properties.HasCollisionValue;
        IsRandomlyTicking = Properties.IsRandomlyTickingValue;
        DynamicShape = Properties.DynamicShapeValue;

        // The reference implementation creates the intrusive holder during Block initialization,
        // before the constructor materializes the state definition.
        if (createIntrusiveRegistryHolder)
        {
            BuiltInRegistryHolder = BuiltInRegistries.Block.CreateIntrusiveHolder(this);
        }

        SolidDebugHolder = BuiltInRegistryHolder ?? Holder<Block>.Direct(this);

        var builder = new StateDefinitionBuilder(this);
        CreateBlockStateDefinition(builder);
        configureState?.Invoke(builder);
        StateDefinition = builder.Build(this);
        DefaultState = StateDefinition.Any();
    }

    /// <summary>
    /// Equivalent to Block.createBlockStateDefinition: subclasses declare their state properties here.
    /// </summary>
    protected virtual void CreateBlockStateDefinition(StateDefinitionBuilder builder)
    {
    }

    protected void RegisterDefaultState(BlockState state)
    {
        DefaultState = state;
    }

    /// <summary>Default BlockBehaviour.canSurvive implementation from Minecraft Java 26.3.</summary>
    public virtual bool CanSurvive(
        BlockState state,
        BlockGetter level,
        BlockPos position)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(level);
        ArgumentNullException.ThrowIfNull(position);
        return true;
    }

    public virtual BlockState UpdateShape(
        BlockState state,
        BlockGetter level,
        BlockPos position,
        Direction direction)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(level);
        ArgumentNullException.ThrowIfNull(position);
        ArgumentNullException.ThrowIfNull(direction);
        return state;
    }

    public virtual BlockState UpdateShape(
        BlockState state,
        BlockGetter level,
        BlockPos position,
        Direction direction,
        BlockState neighbourState)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(level);
        ArgumentNullException.ThrowIfNull(position);
        ArgumentNullException.ThrowIfNull(direction);
        ArgumentNullException.ThrowIfNull(neighbourState);
        return UpdateShape(state, level, position, direction);
    }

    public virtual BlockState UpdateShape(
        BlockState state,
        WorldGenLevel level,
        BlockPos position,
        Direction direction)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(level);
        ArgumentNullException.ThrowIfNull(position);
        ArgumentNullException.ThrowIfNull(direction);
        BlockFluidTicks.ScheduleWaterTickIfNeeded(state, level, position);
        return UpdateShape(state, (BlockGetter)level, position, direction);
    }

    public virtual BlockState UpdateShape(
        BlockState state,
        WorldGenLevel level,
        BlockPos position,
        Direction direction,
        BlockState neighbourState)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(level);
        ArgumentNullException.ThrowIfNull(position);
        ArgumentNullException.ThrowIfNull(direction);
        ArgumentNullException.ThrowIfNull(neighbourState);
        BlockFluidTicks.ScheduleWaterTickIfNeeded(state, level, position);
        return UpdateShape(state, (BlockGetter)level, position, direction, neighbourState);
    }

    public virtual FluidState GetFluidState(BlockState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        return HasFluidContainer(state) && state.GetValue(BlockStateProperties.WATERLOGGED)
            ? BuiltInFluids.WATER.DefaultFluidState
            : BuiltInFluids.EMPTY.DefaultFluidState;
    }

    public virtual bool HasFluidContainer(BlockState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        return state.Definition.Properties.Contains(BlockStateProperties.WATERLOGGED);
    }

    public virtual bool CanPlaceLiquid(
        BlockGetter level,
        BlockPos position,
        BlockState state,
        Fluid fluid)
    {
        ArgumentNullException.ThrowIfNull(level);
        ArgumentNullException.ThrowIfNull(position);
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(fluid);

        return HasFluidContainer(state) &&
               !state.GetValue(BlockStateProperties.WATERLOGGED) &&
               fluid.Is(FluidTags.Water);
    }

    public virtual BlockState PlaceLiquid(
        BlockGetter level,
        BlockPos position,
        BlockState state,
        FluidState fluidState)
    {
        ArgumentNullException.ThrowIfNull(level);
        ArgumentNullException.ThrowIfNull(position);
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(fluidState);

        return CanPlaceLiquid(level, position, state, fluidState.Fluid)
            ? state.SetValue(BlockStateProperties.WATERLOGGED, true)
            : state;
    }

    public virtual bool IsPathfindable(BlockState state, PathComputationType type) =>
        type switch
        {
            PathComputationType.LAND =>
                !state.IsCollisionShapeFullBlock(EmptyBlockGetter.Instance, BlockPos.Zero),
            PathComputationType.WATER =>
                state.GetFluidState().Fluid.Is(FluidTags.Water),
            PathComputationType.AIR =>
                !state.IsCollisionShapeFullBlock(EmptyBlockGetter.Instance, BlockPos.Zero),
            _ => false
        };

    public virtual bool CanBeReplaced(BlockState state, Fluid fluid) =>
        state.CanBeReplaced() || !state.IsSolid;

    public virtual long GetSeed(BlockState state, BlockPos position) =>
        Mth.GetSeed(position.GetX(), position.GetY(), position.GetZ());

    public virtual bool SkipRendering(
        BlockState state,
        BlockState neighborState,
        Direction direction) => false;

    public MapColor GetDefaultMapColor() =>
        Properties.MapColorValue(DefaultState) ??
        throw new InvalidOperationException("A block's default map color cannot be null.");

    public float GetDefaultDestroyTime() =>
        Properties.DestroyTimeValue;

    public virtual bool IsRandomlyTickingState(BlockState state) => IsRandomlyTicking;

    protected virtual float GetMaxHorizontalOffset() => 0.25f;

    protected virtual float GetMaxVerticalOffset() => 0.2f;

    internal float GetMaxHorizontalOffsetForState() => GetMaxHorizontalOffset();

    internal float GetMaxVerticalOffsetForState() => GetMaxVerticalOffset();

    public virtual RenderShape GetRenderShape(BlockState state) => RenderShape.MODEL;

    public virtual float GetShadeBrightness(
        BlockState state,
        BlockGetter level,
        BlockPos position) =>
        state.IsCollisionShapeFullBlock(level, position) ? 0.2f : 1.0f;

    public virtual VoxelShape GetShape(BlockState state, BlockGetter level, BlockPos position) =>
        Shapes.Block();

    public virtual VoxelShape GetCollisionShape(BlockState state, BlockGetter level, BlockPos position) =>
        HasCollision ? state.GetShape(level, position) : Shapes.Empty();

    public virtual bool IsCollisionShapeFullBlock(BlockState state, BlockGetter level, BlockPos position) =>
        IsShapeFullBlock(state.GetCollisionShape(level, position));

    public virtual VoxelShape GetVisualShape(BlockState state, BlockGetter level, BlockPos position) =>
        GetCollisionShape(state, level, position);

    public virtual VoxelShape GetBlockSupportShape(BlockState state, BlockGetter level, BlockPos position) =>
        GetCollisionShape(state, level, position);

    public virtual VoxelShape GetInteractionShape(BlockState state, BlockGetter level, BlockPos position) =>
        Shapes.Empty();

    protected virtual BlockState Rotate(BlockState state, Rotation rotation) => state;

    protected virtual BlockState Mirror(BlockState state, Mirror mirror) => state;

    internal BlockState RotateState(BlockState state, Rotation rotation) =>
        Rotate(state, rotation);

    internal BlockState MirrorState(BlockState state, Mirror mirror) =>
        Mirror(state, mirror);

    public virtual VoxelShape GetOcclusionShape(BlockState state) =>
        state.GetShape(EmptyBlockGetter.Instance, BlockPos.Zero);

    public virtual bool UseShapeForLightOcclusion(BlockState state) => false;

    public virtual bool PropagatesSkylightDown(BlockState state) =>
        !IsShapeFullBlock(state.GetShape(EmptyBlockGetter.Instance, BlockPos.Zero)) &&
        state.GetFluidState().IsEmpty();

    public virtual int GetLightDampening(BlockState state) =>
        state.IsSolidRender ? 15 : state.PropagatesSkylightDown ? 0 : 1;

    public static bool IsExceptionForConnection(BlockState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        return state.Is(BlockTags.Leaves);
    }

    public static bool IsFaceFull(VoxelShape shape, Direction direction)
    {
        ArgumentNullException.ThrowIfNull(shape);
        ArgumentNullException.ThrowIfNull(direction);
        return IsShapeFullBlock(shape.GetFaceShape(direction));
    }

    public static bool IsShapeFullBlock(VoxelShape shape)
    {
        ArgumentNullException.ThrowIfNull(shape);
        return Shapes.Equal(Shapes.Block(), shape);
    }

    internal void InitializeStateCaches()
    {
        foreach (BlockState state in StateDefinition.PossibleStates)
            state.InitCache();
    }

    /// <summary>Copies shared properties from a source state into this block's default state.</summary>
    public BlockState WithPropertiesOf(BlockState source) =>
        DefaultState.WithPropertiesOf(source);

    public override string ToString() =>
        $"Block{{{BuiltInRegistryHolder?.KeyOrNull?.Location.ToString() ?? "[unregistered]"}}}";
}
