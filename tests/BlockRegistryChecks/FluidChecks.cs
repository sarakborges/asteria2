using Asteria.Content.Blocks;
using Asteria.Content.Blocks.StateProperties;
using Asteria.Content.Chunks;
using Asteria.Content.Fluids;
using Asteria.Content.Identifiers;
using Asteria.Content.Registries;
using Asteria.Content.Storage;
using Asteria.Core;
using Asteria.Core.Shapes;
using Asteria.World;

internal static class FluidChecks
{
    private static readonly IntegerProperty LEVEL = IntegerProperty.Create("level", 1, 8);

    private static TestFluid? _tickFluid;

    public static BlockState WaterloggedBlockState { get; private set; } = null!;

    public static FluidState SourceFluidState { get; private set; } = null!;

    private sealed class FluidBlock : Block
    {
        private readonly FluidState _fluidState;

        public FluidBlock(FluidState fluidState)
            : base(BlockProperties.Of(), createIntrusiveRegistryHolder: false)
        {
            _fluidState = fluidState ?? throw new ArgumentNullException(nameof(fluidState));
            InitializeStateCaches();
        }

        public override FluidState GetFluidState(BlockState state) => _fluidState;
    }

    private sealed class TestFluid : Fluid
    {
        public TestFluid() : base(createIntrusiveRegistryHolder: false)
        {
        }

        protected override void CreateFluidStateDefinition(
            StateDefinitionBuilder<Fluid, FluidState> builder) =>
            builder.Add(LEVEL);

        public override bool IsRandomlyTicking => true;

        public override bool IsSource(FluidState state) =>
            state.GetValue(LEVEL) == FluidState.AmountFull;

        public override int GetAmount(FluidState state) =>
            state.GetValue(LEVEL);

        public override float GetHeight(FluidState state, BlockGetter level, BlockPos position) =>
            state.GetOwnHeight();

        public override float GetOwnHeight(FluidState state) =>
            GetAmount(state) / 9.0f;

        public override VoxelShape GetShape(FluidState state, BlockGetter level, BlockPos position) =>
            Shapes.Box(0.0, 0.0, 0.0, 1.0, state.GetHeight(level, position), 1.0);
    }

    public static void Run()
    {
        Require(BuiltInRegistries.Fluid.Count == 5, "The built-in fluid registry must contain empty, flowing water, water, flowing lava and lava.");
        Require(
            FluidTags.Water.Registry == BuiltInRegistries.Fluid.Key &&
            FluidTags.Water.Location == ResourceLocation.Parse("minecraft:water"),
            "The water tag must target the built-in fluid registry using its canonical namespace and path.");

        Require(
            Fluids.WATER.Is(FluidTags.Water) &&
            Fluids.FLOWING_WATER.Is(FluidTags.Water) &&
            !Fluids.LAVA.Is(FluidTags.Water) &&
            !Fluids.FLOWING_LAVA.Is(FluidTags.Water) &&
            !Fluids.EMPTY.Is(FluidTags.Water),
            "The built-in water tag must contain both water variants and exclude lava and empty fluid.");
        Require(
            ReferenceEquals(BuiltInRegistries.Fluid.GetValue(FluidIds.EMPTY), Fluids.EMPTY),
            "The fluid registry must resolve the empty fluid by its built-in identifier.");
        Require(
            ReferenceEquals(Fluids.EMPTY.BuiltInRegistryHolder?.Value, Fluids.EMPTY),
            "The empty fluid must retain its intrusive registry holder.");
        Require(
            Fluid.FluidStateRegistry.Count == 37,
            "Fluid state registration must include empty, source and flowing water/lava states.");
        Require(
            Fluid.FluidStateRegistry.GetId(Fluids.EMPTY.DefaultFluidState) == 0 &&
            Fluid.FluidStateRegistry.GetId(Fluids.FLOWING_WATER.DefaultFluidState) == 9 &&
            Fluid.FluidStateRegistry.GetId(Fluids.WATER.DefaultFluidState) == 18 &&
            Fluid.FluidStateRegistry.GetId(Fluids.FLOWING_LAVA.DefaultFluidState) == 27 &&
            Fluid.FluidStateRegistry.GetId(Fluids.LAVA.DefaultFluidState) == 36,
            "Fluid default-state IDs must reflect the false-first selection after the registered state combinations are mapped.");

        Require(
            Fluids.WATER.GetTickDelay(EmptyBlockGetter.Instance) == 5 &&
            Fluids.LAVA.GetTickDelay(EmptyBlockGetter.Instance) == 30,
            "Water and lava must expose their Overworld scheduled-tick delays.");

        FluidState empty = Fluids.EMPTY.DefaultFluidState;
        Require(empty.IsEmpty(), "The empty fluid state must report empty.");
        Require(!empty.Fluid.Is(FluidTags.Water), "The empty fluid must not be a member of the water tag by default.");
        Require(!empty.IsSource(), "The empty fluid state must not report a source.");
        Require(!empty.IsSourceOfType(Fluids.EMPTY), "An empty fluid state is not a source of its own type.");
        Require(!empty.IsRandomlyTicking(), "The empty fluid must not randomly tick.");
        Require(empty.GetAmount() == 0, "The empty fluid amount must be zero.");
        Require(empty.GetOwnHeight() == 0.0f, "The empty fluid height must be zero.");
        Require(
            empty.GetHeight(EmptyBlockGetter.Instance, BlockPos.Zero) == 0.0f,
            "The empty fluid contextual height must be zero.");
        Require(
            empty.GetShape(EmptyBlockGetter.Instance, BlockPos.Zero).IsEmpty(),
            "The empty fluid shape must be empty.");
        Require(
            empty.GetAABB(EmptyBlockGetter.Instance, BlockPos.Zero) is null,
            "An empty fluid must not have a bounding box.");
        Require(!empty.IsFull(), "The empty fluid state must not be full.");

        CheckBuiltInSourceFluid(
            Fluids.WATER,
            FluidIds.WATER,
            Blocks.WATER,
            "water");
        CheckBuiltInSourceFluid(
            Fluids.LAVA,
            FluidIds.LAVA,
            Blocks.LAVA,
            "lava");

        Require(
            Blocks.WATER.DefaultState.GetLightEmission() == 0 &&
            Blocks.LAVA.DefaultState.GetLightEmission() == 15,
            "Water must emit no block light and lava must emit the vanilla level of fifteen.");

        CheckFlowingFluid(Fluids.FLOWING_WATER, FluidIds.FLOWING_WATER, Fluids.WATER, "flowing water");
        CheckFlowingFluid(Fluids.FLOWING_LAVA, FluidIds.FLOWING_LAVA, Fluids.LAVA, "flowing lava");

        var fluid = new TestFluid();
        _tickFluid = fluid;
        Require(
            fluid.StateDefinition.PossibleStates.Count == 8,
            "Fluid state definitions must materialize every integer-property combination.");

        FluidState defaultState = fluid.DefaultFluidState;
        Require(defaultState.GetValue(LEVEL) == 1, "Fluid default state must select the first property value.");
        FluidState full = defaultState.SetValue(LEVEL, FluidState.AmountFull);
        SourceFluidState = full;
        Require(full.GetValue(LEVEL) == FluidState.AmountFull, "Fluid state transitions must update the requested property.");
        Require(
            ReferenceEquals(full, defaultState.SetValue(LEVEL, FluidState.AmountFull)),
            "Equivalent fluid transitions must resolve to the same precomputed state instance.");
        Require(full.IsSource() && full.IsSourceOfType(fluid), "FluidState source checks must delegate to the owning fluid.");
        Require(full.IsFull() && full.GetAmount() == 8, "A fluid amount of eight must be full.");
        Require(full.GetOwnHeight() == 8.0f / 9.0f, "Fluid own height must delegate to the owning fluid.");
        Require(
            full.GetHeight(EmptyBlockGetter.Instance, BlockPos.Zero) == 8.0f / 9.0f,
            "Fluid contextual height must delegate to the owning fluid.");
        Require(
            Math.Abs(full.GetShape(EmptyBlockGetter.Instance, BlockPos.Zero).Max(Direction.Axis.Y) - 8.0 / 9.0) < 1.0E-6,
            "Fluid shape must use the contextual fluid height.");
        var fluidPosition = new BlockPos(4, 5, -2);
        AABB? fluidBounds = full.GetAABB(EmptyBlockGetter.Instance, fluidPosition);
        Require(
            fluidBounds is not null &&
            fluidBounds.MinX == 4.0 && fluidBounds.MinY == 5.0 && fluidBounds.MinZ == -2.0 &&
            fluidBounds.MaxX == 5.0 && fluidBounds.MaxZ == -1.0 &&
            Math.Abs(fluidBounds.MaxY - (5.0 + 8.0 / 9.0)) < 1.0E-6,
            "A fluid bounding box must cover the block footprint up to its contextual height.");
        Require(full.IsRandomlyTicking(), "Fluid-state random ticking must delegate to the owning fluid.");
        Require(!full.IsEmpty(), "A non-empty fluid type must not report an empty state.");

        FluidState flowing = full.SetValue(LEVEL, 7);
        Require(!flowing.IsSource(), "Non-source fluid states must not report a source.");
        Require(!flowing.IsFull(), "An amount below eight must not be full.");
        Require(
            !flowing.IsSourceOfType(Fluids.EMPTY),
            "A fluid state must reject source checks against another fluid type.");

        WaterloggedBlockState = new FluidBlock(defaultState).DefaultState;
    }

    private static void CheckFlowingFluid(
        FlowingFluid fluid,
        ResourceLocation fluidId,
        SourceFluid source,
        string name)
    {
        Require(
            ReferenceEquals(BuiltInRegistries.Fluid.GetValue(fluidId), fluid) &&
            ReferenceEquals(fluid.BuiltInRegistryHolder?.Value, fluid),
            $"The built-in {name} fluid must be registered with its intrusive holder.");

        Require(
            fluid.StateDefinition.PossibleStates.Count == 16,
            $"The {name} fluid must materialize eight levels and two falling states; found {fluid.StateDefinition.PossibleStates.Count} states.");
        Require(
            fluid.DefaultFluidState.GetValue(FlowingFluid.LEVEL) == 1,
            $"The {name} fluid default level must be one; found {fluid.DefaultFluidState.GetValue(FlowingFluid.LEVEL)}.");
        Require(
            !fluid.DefaultFluidState.GetValue(FlowingFluid.FALLING),
            $"The {name} fluid default state must not be falling.");
        Require(
            !fluid.DefaultFluidState.IsSource(),
            $"The {name} flowing fluid must not identify its default state as a source.");
        Require(
            fluid.DefaultFluidState.GetAmount() == 1,
            $"The {name} fluid default amount must be one; found {fluid.DefaultFluidState.GetAmount()}.");

        Require(
            ReferenceEquals(fluid.GetSource(), source) &&
            ReferenceEquals(source.GetFlowing(), fluid) &&
            fluid.IsSame(source) &&
            source.IsSame(fluid),
            $"The {name} and source fluid must share a fluid family.");

        for (int amount = 1; amount <= FluidState.AmountFull; amount++)
        {
            foreach (bool fallingState in new[] { false, true })
            {
                if (amount == FluidState.AmountFull && !fallingState)
                    continue;

                FluidState sourceState = fluid.GetFlowing(amount, fallingState);
                BlockState legacyState = fluid.CreateLegacyBlock(sourceState);
                int expectedLegacyLevel = 8 - amount + (fallingState ? 8 : 0);
                Require(
                    legacyState.GetValue(LiquidBlock.LEVEL) == expectedLegacyLevel &&
                    ReferenceEquals(legacyState.GetFluidState(), sourceState),
                    $"The {name} fluid level {amount} (falling={fallingState}) must survive a legacy block-state round trip.");
            }
        }

        FluidState falling = fluid.GetFlowing(FluidState.AmountFull, falling: true);
        Require(
            falling.GetValue(FlowingFluid.FALLING) &&
            falling.GetValue(FlowingFluid.LEVEL) == FluidState.AmountFull &&
            !falling.IsSource(),
            $"The {name} fluid must expose a falling full-level state.");

        Require(
            fluid.GetDropOff(EmptyBlockGetter.Instance) > 0 &&
            fluid.GetSlopeFindDistance(EmptyBlockGetter.Instance) > 0,
            $"The {name} fluid must define horizontal drop-off and slope-search values.");

        BlockState legacy = fluid.CreateLegacyBlock(falling);
        Require(
            legacy.GetValue(LiquidBlock.LEVEL) == 8 + 8 - FluidState.AmountFull,
            $"The {name} fluid must encode falling level amounts into the legacy liquid block state.");

        Require(
            ReferenceEquals(legacy.GetFluidState(), falling),
            $"The {name} legacy block state must decode back to the same flowing fluid state.");
    }

    private static void CheckBuiltInSourceFluid(
        SourceFluid fluid,
        ResourceLocation fluidId,
        Block block,
        string name)
    {
        Require(
            ReferenceEquals(BuiltInRegistries.Fluid.GetValue(fluidId), fluid) &&
            ReferenceEquals(fluid.BuiltInRegistryHolder?.Value, fluid),
            $"The built-in {name} fluid must be registered with its intrusive holder.");

        FluidState state = fluid.DefaultFluidState;
        Require(
            !state.GetValue(FlowingFluid.FALLING) &&
            state.IsSource() &&
            state.IsSourceOfType(fluid) &&
            state.GetAmount() == FluidState.AmountFull &&
            state.IsFull(),
            $"The built-in {name} fluid must expose a non-falling full source state.");

        Require(
            Math.Abs(state.GetOwnHeight() - (8.0f / 9.0f)) < 1.0E-6f &&
            Math.Abs(state.GetHeight(EmptyBlockGetter.Instance, BlockPos.Zero) - (8.0f / 9.0f)) < 1.0E-6f,
            $"The built-in {name} fluid must use the vanilla source-fluid height of amount / 9.");

        Require(
            Math.Abs(state.GetShape(EmptyBlockGetter.Instance, BlockPos.Zero).Max(Direction.Axis.Y) - (8.0 / 9.0)) < 1.0E-6,
            $"The built-in {name} source-fluid shape must use its vanilla height.");

        Require(
            block.StateDefinition.PossibleStates.Count == 16,
            $"The built-in {name} liquid block must expose all sixteen legacy level states.");

        BlockState blockState = block.DefaultState;
        Require(
            blockState.IsLiquid &&
            ReferenceEquals(blockState.GetFluidState().Fluid, fluid),
            $"The built-in {name} liquid block must expose the corresponding source FluidState.");

        Require(
            blockState.GetRenderShape() == RenderShape.INVISIBLE,
            $"The built-in {name} liquid block must use invisible block rendering so its surface is supplied by the fluid renderer.");

        Require(
            blockState.GetShape(EmptyBlockGetter.Instance, BlockPos.Zero).IsEmpty() &&
            blockState.GetCollisionShape(EmptyBlockGetter.Instance, BlockPos.Zero).IsEmpty(),
            $"The built-in {name} liquid block must not have a collision or block shape.");

        Require(
            blockState.IsReplaceable,
            $"The built-in {name} liquid block must be replaceable.");
    }

    public static void CheckChunkSectionIntegration()
    {
        TestFluid fluid = _tickFluid ?? throw new InvalidOperationException("Fluid checks must run first.");
        BlockState blockState = WaterloggedBlockState;
        PalettedContainerFactory factory = PalettedContainerFactory.CreateBuiltIn();
        var section = new ChunkSection(factory.CreateForBlockStates(), factory.CreateForBiomes());

        section.SetBlockState(1, 2, 3, blockState);
        Require(
            section.HasFluid,
            "Adding a non-air fluid block must mark the section as containing fluid.");
        Require(
            section.IsRandomlyTickingFluids && section.IsRandomlyTicking,
            "Randomly ticking fluid states must set the fluid and aggregate ticking flags.");
        Require(
            ReferenceEquals(section.GetFluidState(1, 2, 3), fluid.DefaultFluidState),
            "Section fluid lookup must delegate through the stored block state.");

        ChunkSection copy = section.Copy();
        Require(
            copy.HasFluid && copy.IsRandomlyTickingFluids,
            "Copy must preserve fluid and ticking-fluid state.");
        copy.SetBlockState(1, 2, 3, Blocks.AIR.DefaultState);
        Require(
            !copy.HasFluid && !copy.IsRandomlyTickingFluids && !copy.IsRandomlyTicking,
            "Replacing a fluid block with air must clear fluid and aggregate ticking state independently of the source section.");
        Require(
            section.HasFluid && section.IsRandomlyTickingFluids,
            "Mutating a copied section must not change the original fluid state.");

        section.SetBlockState(1, 2, 3, Blocks.AIR.DefaultState);
        Require(
            !section.HasFluid && !section.IsRandomlyTickingFluids,
            "Removing the last fluid block must clear the section fluid state.");

        PalettedContainer<BlockState> prefilled = factory.CreateForBlockStates();
        prefilled.Set(4, 5, 6, blockState);
        var prefilledSection = new ChunkSection(prefilled, factory.CreateForBiomes());
        Require(
            prefilledSection.HasFluid && prefilledSection.IsRandomlyTickingFluids,
            "The section constructor must rebuild fluid and random-ticking flags from prefilled states.");
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
