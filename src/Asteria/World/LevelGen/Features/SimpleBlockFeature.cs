using Asteria.Content.Blocks;
using Asteria.Content.Fluids;
using Asteria.Content.Registries;
using Asteria.Core;
using Asteria.Serialization;
using Asteria.World.LevelGen.Features.StateProviders;

namespace Asteria.World.LevelGen.Features;

/// <summary>
/// Places one state selected by a BlockStateProvider, after the state's survival check.
/// Unsupported FallingBlock states automatically enqueue their vanilla placement delay.
/// DoublePlantBlock placement writes both halves; MossyCarpetBlock remains outside
/// this generic feature.
/// </summary>
public sealed record SimpleBlockFeature(
    Holder<BlockStateProvider> ToPlace,
    bool ScheduleTick) : Feature
{
    public static MapCodec<SimpleBlockFeature> MAP_CODEC { get; } =
        RecordCodecBuilder.MapCodec<SimpleBlockFeature>(instance =>
            instance.Group(
                    BlockStateProvider.CODEC
                        .FieldOf("to_place")
                        .ForGetter<SimpleBlockFeature>(static feature => feature.ToPlace),
                    Codecs.BOOL
                        .OptionalFieldOf("schedule_tick", false)
                        .ForGetter<SimpleBlockFeature>(static feature => feature.ScheduleTick))
                .Apply(
                    instance,
                    static (toPlace, scheduleTick) =>
                        new SimpleBlockFeature(toPlace, scheduleTick)));

    public static MapCodec<Feature> TYPE_CODEC { get; } =
        MAP_CODEC.XMap<Feature>(
            static feature => feature,
            static feature => (SimpleBlockFeature)feature);

    public SimpleBlockFeature(Holder<BlockStateProvider> toPlace)
        : this(toPlace, false)
    {
    }

    public SimpleBlockFeature(BlockStateProvider toPlace)
        : this(Holder<BlockStateProvider>.Direct(
            toPlace ?? throw new ArgumentNullException(nameof(toPlace))))
    {
    }

    public MapCodec<Feature> Codec() => TYPE_CODEC;

    public bool Place(
        WorldGenLevel level,
        NoiseBasedChunkGenerator generator,
        IRandomSource random,
        BlockPos origin)
    {
        ArgumentNullException.ThrowIfNull(level);
        ArgumentNullException.ThrowIfNull(generator);
        ArgumentNullException.ThrowIfNull(random);
        ArgumentNullException.ThrowIfNull(origin);

        BlockState? stateToPlace = ToPlace.Value.GetOptionalState(level, random, origin);
        if (stateToPlace is null)
            return false;

        if (stateToPlace.Block is LeavesBlock leaves)
            stateToPlace = leaves.UpdateDistance(stateToPlace, level, origin);

        if (stateToPlace.Block is DoublePlantBlock doublePlant)
        {
            return DoublePlantBlock.PlaceAt(level, stateToPlace, origin, updateFlags: 2);
        }

        if (!stateToPlace.CanSurvive(level, origin))
            return false;

        _ = level.SetBlock(origin, stateToPlace, updateFlags: 2);
        Block placedBlock = level.GetBlockState(origin).Block;
        if (placedBlock is LiquidBlock)
        {
            FluidState placedFluid = level.GetFluidState(origin);
            if (!placedFluid.IsEmpty())
                level.ScheduleFluidTick(origin, placedFluid.Fluid, placedFluid.Fluid.GetTickDelay(level));
        }

        int? scheduledDelay = ScheduleTick ? 1 : null;
        if (placedBlock is FallingBlock fallingBlock &&
            fallingBlock.ShouldFall(level, origin))
        {
            scheduledDelay = fallingBlock.GetDelayAfterPlace();
        }

        if (scheduledDelay is int delay)
            level.ScheduleBlockTick(origin, placedBlock, delay);

        return true;
    }
}
