using Asteria.Content.Registries;

namespace Asteria.Content.Fluids;

/// <summary>
/// Binds the built-in fluid tag closure to the registered Asteria fluid variants.
/// </summary>
public static class BuiltInFluidTags
{
    public static void BindSupportedValues()
    {
        Holder<Fluid>[] water =
        [
            GetHolder(Fluids.FLOWING_WATER),
            GetHolder(Fluids.WATER)
        ];

        KeyValuePair<TagKey<Fluid>, IEnumerable<Holder<Fluid>>>[] definitions =
        [
            new(FluidTags.Water, water)
        ];

        BuiltInRegistries.Fluid.PrepareTagReload(definitions).Apply();
    }

    private static Holder<Fluid> GetHolder(Fluid fluid) =>
        fluid.BuiltInRegistryHolder ??
        throw new InvalidOperationException(
            $"Built-in fluid {fluid} must have a registry holder before its tags can be bound.");
}
