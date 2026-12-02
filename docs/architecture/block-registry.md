# Block registry, block states, and chunk-section storage

## Reference and scope

**Content inventory:** [Minecraft 26.3 block porting registry](minecraft-block-porting-registry.md) is the authoritative inventory of selected/excluded block IDs, Asteria target identifiers, and planned metadata migrations. Every future block reference introduced by biome, surface-rule, feature, carver, structure, or dimension-generation ports must consult it.

When a future system references a block excluded from that inventory (for example `minecraft:red_sand`), do not add or substitute it silently. Record the concrete source dependency and decide it in the context of that system port; see **References to excluded blocks** in the inventory.

Minecraft Java Edition 26.3 is the reference for architecture, contracts, and behavior. Asteria keeps its own block content; this port follows vanilla systems rather than substituting project-specific designs.

Block-color contracts are checked against the 26.3 sources for [MapColor](https://mc-packet-reference.netlify.app/26.x/source/net/minecraft/world/level/material/mapcolor/), [ARGB](https://mc-packet-reference.netlify.app/26.x/source/net/minecraft/util/argb/), [BlockBehaviour](https://mc-packet-reference.netlify.app/26.x/source/net/minecraft/world/level/block/state/blockbehaviour/) and the `Block` default-map-color accessor.

This stage covers the systems already introduced in Asteria: registries and holders, blocks and block states, block-state IDs, palette storage, and the block-state portion of chunk sections. Fluid behavior is partially integrated: the current block contract includes generic waterlogged containers and scheduled water ticks; the broader fluid lifecycle is tracked separately in [fluids.md](fluids.md). Biome behavior beyond the stored biome holders, data components, network play, and disk persistence remain deferred until their corresponding domain systems are introduced.

## Registry and holder model

- `BuiltInRegistries.Root` is the root registry of registries. It owns the `asteria:root` identity; each child registry is registered there under its own identifier.
- Each built-in registry is registered with an ordered bootstrap loader. Bootstrap executes those loaders in declaration order before freezing the root and its child registries.
- `Registry<T>` follows `MappedRegistry<T>`: location, registry-key, value-identity, numeric-ID, and holder indexes share stable `Holder.Reference<T>` instances.
- Built-in values use the vanilla static `Registry.Register` helper overloads. These accept a concrete value subtype of the registry's declared value type; `RegisterForHolder` likewise accepts subtype values and returns the registry's base-typed reference holder.
- The root registry freezes first. Each child registry then binds all bootstrapped tags to empty, freezes, and validates its default entry when it is a `DefaultedRegistry`.
- `Count`/registry size includes standalone key placeholders. Numeric ID lookup remains separate from key lookup.
- `AsHolderIdMap` exposes registry holders through the vanilla `IdMap<Holder<T>>` view defined by the `Registry` interface.
- Registration records `RegistrationInfo` and aggregates `Lifecycle`; ordinary registration uses the built-in stable metadata.
- Registry freezing binds values, rejects unbound standalone references and unregistered intrusive holders, verifies tag binding, and publishes the bound tag set.
- Intrusive registries require an intrusive holder before registration. A block creates its intrusive holder before its state definition, as vanilla `Block` does.
- `Holder<T>` supports direct and reference variants, key/predicate/tag membership, ownership checks, unwrap/unwrap-key, registered names, and bound/unbound tag behavior. `Holder.Reference<T>` remains subclassable through its protected typed constructor and exposes public standalone/intrusive factories; the intrusive factory is deprecated.
- `HolderSet<T>` supports direct and named sets, the vanilla direct-set factories, ordered contents, membership, random selection, unwrap/unwrap-key, and serialization ownership. Direct sets compare ordered contents and derive their hash codes from those contents; named and other `ListBacked` variants retain object-identity equality. Direct-set membership uses holder equality.
- `HolderGetter<T>` exposes optional and throwing key/tag lookup plus random element selection. Registration lookups create stable standalone placeholders.
- `HolderLookup<T>` and `RegistryLookup` expose element/tag enumeration, registry key and lifecycle metadata, and vanilla-style element filtering.
- `DefaultedRegistry<T>` applies fallback semantics only to the vanilla defaulted lookup paths; exact holder and optional lookups remain exact.
- `HolderGetterProvider` and `HolderLookupProvider` provide typed cross-registry lookup, global element/tag retrieval, registry enumeration, and lifecycle aggregation. The complete tag-loader pipeline and codec serialization context remain deferred.

## Identifiers and resource keys

- `ResourceLocation` follows vanilla identifier parsing, custom separators, validation, ordering, path transformations, and language/debug naming helpers. Its project default namespace is `asteria` (not Minecraft's `minecraft` namespace). `ResolveAgainst` also normalizes and guards the resolved path against escaping its root.
- `RegistryKey<T>` has a private constructor and exposes the vanilla `Create`/`CreateRegistryKey` factories, typed casts, and dependent resource-key creation. `IsFor` compares only the registry identifier, independent of the root key. Its value equality preserves the observable contract of vanilla's weakly interned keys. `TagKey<T>` is a record with a public deprecated canonical constructor and a preferred `Create` factory; it retains the full registry key, compares the entire key for registry membership, and supports typed casts.

## Blocks and block states

- `BlockProperties` is a mutable fluent builder for the modeled `BlockBehaviour.Properties` values. `BlockProperties.OfFullCopy(block)` creates an independent builder and copies every currently modeled scalar, flag, delegate and offset function from the source block's retained properties; callback delegates themselves are retained by reference, matching a shallow copy of those immutable function objects. The legacy copy factory and properties outside Asteria's declared scope remain deferred. Properties include: destroy time, explosion resistance, friction, speed/jump factors, bounce restitution, fall-distance reduction, collision/occlusion, random ticking, dynamic shape, `forceSolidOn`, deprecated `forceSolidOff`, air/tool flags, lava ignition, the deprecated liquid compatibility flag, replaceability, terrain particles, map color, piston push reaction, light/emissive behavior, deterministic offset, suffocation, view blocking and post-process position. Map color accepts either one fixed palette entry or a state-dependent selector. Defaults and setter behavior follow the reference contract. Redstone signal and circuit properties remain outside this offline product. The generic `IsRedstoneConductor` state predicate is the explicit exception: its vanilla default is a full collision shape, and it does not implement signal propagation.
- `Block` snapshots block-level values at construction: explosion resistance, friction, speed/jump factors, bounce restitution, fall-distance reduction, collision, random ticking, and dynamic-shape flags. `GetDefaultMapColor` evaluates the configured map-color selector against the block's current default state. `GetDefaultDestroyTime` reads the retained mutable `BlockProperties.DestroyTimeValue` each time, while each `BlockState.DestroySpeed` keeps the value captured when that state was constructed. It creates its intrusive holder before building states and calls the virtual `CreateBlockStateDefinition` extension point.
- `Block.UpdateShape` exposes the vanilla neighbor-update overloads for `BlockGetter` and `WorldGenLevel`. The world-generation overloads schedule a water tick for waterlogged states and forward to the `BlockGetter` overloads, preserving the optional neighbor state; specialized blocks override the matching signatures so updates dispatch correctly through a `Block` reference.
- `StateProperty<T>` exposes a name, value type, ordered possible values, parsing, serialization, typed `Property.Value` wrappers, `GetAllValues`, and overridable public hash generation. `EnumProperty<T>` accepts any comparable value type with an explicit ordered value list and serialized-name selector, not only CLR enum types; this supports the 26.3 `EnumProperty<Direction>` and `EnumProperty<Direction.Axis>` forms after those value types implement declaration-order comparison. The parameterless-list factory remains restricted to CLR enums. Hashing follows the reference class-identity/string formula, including ordered integer/enum value-list hashing, and `hashCode` caches its generated result.
- `BlockState.GetProperties` exposes the immutable, sorted property collection. `BlockState.GetValues` enumerates typed property/value pairs in the same state-definition order. `BlockState.TypeHolder` returns the owning block's existing holder; registered blocks expose their intrusive built-in registry holder, while unregistered test fixtures use their direct holder.
- `StateDefinition` sorts property names, materializes the Cartesian product in reference order, and links each state to precomputed neighbor states.
- The generic `StateHolder` retains reference identity: `Equals` is sealed and delegates to `Object.Equals`, while `GetHashCode` delegates to `Object.GetHashCode` and remains overridable, matching the vanilla `equals`/ `hashCode` declarations.
- `SupportType` preserves the `FULL`, `CENTER`, `RIGID` order and the 26.3 face-support geometry. `BlockState.IsFaceSturdy` uses the precomputed six-face/support-type cache for static shapes and evaluates the predicate directly for dynamic shapes.
- `BlockState.SetValue`, `TrySetValue`, and `Cycle` resolve through the precomputed neighbor tables; `TryGetValue` provides the optional-value lookup path. `BlockState.WithPropertiesOf` copies properties declared by the source block into the receiver state, and static `BlockState.CopyProperty` copies one requested property through `TrySetValue`. Both preserve the identity-based property lookup: absent or distinct property instances leave the target unchanged. `Block.WithPropertiesOf` remains as a convenience wrapper that starts from the target block's default state.
- `BlockState.Is(tag, predicate)` combines holder tag membership with a caller predicate and evaluates the predicate only after membership succeeds, preserving the reference's short-circuit behavior.
- `PathComputationType` preserves the 26.3 `LAND`, `WATER`, `AIR` order. `BlockState.IsPathfindable` delegates to the owning block: `LAND`/`AIR` require a non-full collision shape using `EmptyBlockGetter` at `BlockPos.Zero`, `WATER` checks the fluid state's `FluidTags.Water` membership, and unknown values return false. `BlockState.SkipRendering` delegates the neighboring state and face direction to the block's virtual hook; the base implementation returns false. `BlockState.CanBeReplaced(Fluid)` follows the separate fluid-placement rule: the state is replaceable when its replaceable flag is set or legacy `IsSolid` is false; the fluid argument does not alter that predicate. `BlockState.GetSeed(BlockPos)` delegates to the owning block, whose default uses the exact `Mth.GetSeed(x, y, z)` coordinate hash.
- A newly constructed `BlockState` starts with `Fluids.EMPTY.DefaultFluidState` before `initCache`; `initCache` then replaces that initial value with the owning block's fluid state. Reads before cache initialization therefore return the empty fluid state rather than throwing.
- Each `BlockState` snapshots the currently modeled state-level `BlockStateBase` values at construction: air, destroy speed, correct-tool requirement, occlusion, random ticking, lava ignition, liquid, replaceability, terrain-particle behavior, map color, piston reaction, light/emissive configuration, offset and the generic suffocation/view-blocking/post-process delegates. The default view-blocking delegate deliberately retains the vanilla closure over the mutable `BlockProperties` instance and therefore observes a later replacement of `IsSuffocatingValue`; an explicit `IsViewBlocking` override replaces that closure. The 62 populated entries of the 64-slot `MapColor` table, brightness values, ARGB calculation and packed-byte mapping follow 26.3; IDs 62 and 63 remain empty and resolve to `NONE`. The generic `IsRedstoneConductor` predicate is retained as a `BlockStateBase` contract; signal-source, analog-output, wire-connection and signal-level APIs remain outside Asteria's local gameplay contract.

- `BlockState.InitCache` follows `BlockStateBase.initCache`: every call refreshes fluid state, random-ticking status, the static collision/face-support cache, legacy solidity, occlusion, skylight propagation and light dampening. It is not guarded by an idempotence flag; reinitialization must recompute derived values.
- Static state-cache construction follows `BlockStateBase.Cache`: after computing the collision shape, it rejects a non-empty shape combined with an offset function unless `dynamicShape` is enabled. The exception uses the block's registered key in its diagnostic; blocks without collision and blocks marked dynamic skip that rejection path. The cache also records whether the collision bounds extend beyond the unit block cell. `HasLargeCollisionShape` returns that cached value for static shapes and conservatively returns true when no static cache exists. `HasOffsetFunction` reflects the state-captured offset delegate, and `IsLightPermeable` follows `!IsSolidRender || LightDampening == 0`. `BlockBehaviorChecks` covers these metadata contracts alongside static, dynamic, empty and out-of-cell collision shapes.
- `BlockState.IsSolid` preserves the deprecated legacy calculation from 26.3, distinct from `IsSolidRender`: `forceSolidOn` wins first, followed by `forceSolidOff`; otherwise a missing collision cache or empty shape is non-solid, a bounds average size of at least `0.7291666666666666` is solid, and a Y extent of at least one block is the final solid condition. The `SolidDebugger` port retains the seven source reasons, their ordinals/messages, first-reason-per-holder behavior keyed by the registered `Holder<Block>`, conflicting-state warning, and grouped dump using `getRegisteredName()` around block-state cache initialization. Test-only unregistered blocks use one stable direct holder. The .NET adaptations are explicit: Java `ScopedValue` is represented by `AsyncLocal`; the Java reason enum is represented by immutable singleton values retaining the same names, ordinals, flags and messages; diagnostic logger output uses `System.Diagnostics.Trace`; and Java system properties are read from `MC_DEBUG_ENABLED` and `MC_DEBUG_CALCULATE_SOLID` environment variables once when `SolidDebugger` is initialized.
- Generic sound/instrument behavior remains excluded with audio. Loot metadata and feature-flag gating have not yet been ported; remaining state-cache work must be compared against the 26.3 methods that are relevant to the local world simulation.
- `Block.BlockStateRegistry` is the global `IdMapper<BlockState>` equivalent. Each state receives its insertion-order ID in its constructor, as soon as `StateDefinition` materializes it; the expected-size hint preallocates both forward and reverse indexes. This map is independent of the built-in block registry and is not frozen with it. `Block.GetId` maps null or unknown states to the air ID (zero), and `Block.StateById` resolves missing IDs to the default air state.

## Paletted storage

- `PalettedContainerStrategy<T>` follows the vanilla cubic dimensions and coordinate layout. Block-state containers use 16³ entries and 4–8 bit local palettes. The 4³ biome strategy exists as a sizing strategy only; biome values and biome storage are deferred.
- Configuration selection follows vanilla single-value, linear, hash-map, and global modes, including distinct resident-memory and packed-storage bit widths for global mode.
- `PalettedContainer<T>` exposes coordinate-based get, set, get-and-set, unchecked mutation, palette enumeration, counting, copying, and recreation.
- Resize builds or reuses the matching configuration data, remaps old palette values, then publishes the resulting snapshot.
- `Acquire`/`Release` use a one-writer detector. Unchecked writes are for callers that already hold the write permit.
- `SingleValuePalette`, `LinearPalette`, `HashMapPalette`, and `GlobalPalette` follow their corresponding vanilla palette contracts.
- `PackedBitStorage` follows `SimpleBitStorage` word packing, per-word indexing, fill, get-all, unpack, and raw-array access. `ZeroBitStorage` represents zero-bit palettes without allocating a packed array.
- Missing palette entries use the dedicated exception type.
- Data codecs, network buffer read/write, NBT packing, and disk serialization are not yet introduced.

## Chunk sections

- `ChunkSection` receives a prebuilt block-state `PalettedContainer` and recalculates its initial non-air count without imposing an additional size check on the supplied container.
- Block-state access is coordinate-based. The flattening formula remains the vanilla `(y << 8) | (z << 4) | x` through the strategy.
- The cached counters are non-air block count, non-empty fluid-state count, randomly-ticking block count, and randomly-ticking fluid count. All four counters are derived only from non-air block states. The ticking counters do not count an air state even if its modeled flags also mark it as randomly ticking. `HasFluid`, `IsRandomlyTickingBlocks`, `IsRandomlyTickingFluids`, and `IsRandomlyTicking` expose the corresponding section gates. The section exposes its state container, can recalculate all four counts, and copies its state container and cached counters. Fluid counter transitions and recalculation are covered by `ChunkSectionFluidChecks`.
- Biome holder storage and resolution are implemented. Section serialization remains deferred until the matching data codecs and persistence systems exist.

## Parity gate

This document records implemented scope; it does not certify total parity. The stage remains open until every behavior and structural contract within the systems above has been compared with Minecraft 26.3 and the relevant checks/build pass. Future systems remain deferred rather than being counted as current-stage defects. No later development stage may begin while a current-scope divergence remains.


## BlockStateBase constructor ordering

The state constructor preserves Minecraft 26.3 callback evaluation order: light emission, shape-for-light-occlusion, then map color, followed by the remaining property snapshots and delegates. Each callback receives the partially initialized state. BlockBehaviorChecks verifies callback order and the values visible during those callbacks.


## IntegerProperty index and parse contracts

`IntegerProperty.IndexOf` mirrors `getInternalIndex`: values above the maximum return -1; all others use unchecked 32-bit `value - minimum`, preserving Java integer overflow. Parsing intentionally does not use this index as a range predicate: Minecraft `getValue(String)` checks `minimum <= value <= maximum` directly, so out-of-range textual values remain rejected even when the index subtraction wraps.


## Block-state codec lifecycle

The full block-state form applies Minecraft 26.3 `FULL_CODEC.stable()` semantics to both successful and failed encode/decode results. When the compact string form is enabled, that branch preserves the registry name codec lifecycle; object-form states retain the stable full-codec lifecycle.


## StateDefinition construction boundary

The generic `StateDefinition` constructor is protected-internal rather than public. This matches Minecraft 26.3's protected constructor while retaining access for the in-assembly validated builder. External callers must create definitions through `StateDefinitionBuilder`, so property name, value-count, serialized-value, and duplicate-name validation cannot be bypassed accidentally.


## Redstone conductor predicate

`BlockProperties.IsRedstoneConductor` and `BlockState.IsRedstoneConductor(level, position)` port the generic `BlockBehaviour.Properties.isRedstoneConductor` contract. The default predicate delegates to the state's full-collision-shape test; a configured predicate is retained by each state and evaluated with the query's level and position.


## Property.parseValue partial-result contract

`StateProperty<T>.ParseValue` mirrors Minecraft 26.3 `Property.parseValue`: decode a serialized property value through `DynamicOps`, transition to the corresponding precomputed state on success, and attach the original state as the partial value on any parsing error. This keeps callers able to retain the original state while reporting invalid input.


## BlockProperties full-copy contract

`BlockProperties.OfFullCopy` mirrors `BlockBehaviour.Properties.ofFullCopy` for the properties modeled in Asteria. It creates a separate mutable builder, copies every current scalar/flag and retains configured delegates without wrapping or altering them. It does not synthesize unsupported audio, feature-flag, loot-table or entity-type properties.


## BlockState type-holder contract

`BlockState.TypeHolder` mirrors `BlockStateBase.typeHolder()`: it exposes the holder of the owning block, reusing the existing registry reference rather than constructing another holder. Test-only unregistered blocks expose the already-established direct holder used by the block-state diagnostics.


## BlockState property-copy contracts

`BlockState.WithPropertiesOf` and `BlockState.CopyProperty` now mirror the corresponding `BlockStateBase` methods in Minecraft 26.3. Copying starts from the receiver state, not necessarily the target block's default state. Each property is copied with `TrySetValue`, retaining property-instance identity: properties absent from the target definition or represented by a distinct same-name instance do not alter the target. The existing `Block.WithPropertiesOf` API remains as a compatibility convenience wrapper over its default state.

## World-generation block content policy

The following temporary substitutions and exclusions are deliberate:

- Color-specific blocks and colored variants are excluded from the initial world-generation block port. Where a biome or placed feature selects a color-specific block, substitute its agreed original/base material; do not port the variant solely to satisfy that reference.
- Color-variant flowers follow the same exclusion policy as colored blocks. Do not port the colored flower variants for initial world generation; apply the agreed base-material substitution.
- Eyeblossom, the Pale Garden flower, is explicitly excluded.
- Sculk blocks and the entire sculk feature family are explicitly excluded.
- Ore blocks are excluded from the initial block catalog. Replace each ore with its actual host material (stone, deepslate, netherrack, or another host as applicable).
- Ore replacement must preserve the original vein-generation behavior: configured vein size, distribution, placement rules, and spatial shape. Replace only the generated block state/material; do not remove the feature or flatten the vein.
- Record these as deferred content decisions, not permanent changes to reference biome data.

## World-generation dependency inventory (audit required before porting)

The previous short list was incomplete and must not be used as the implementation checklist. Build a source-backed inventory from the Minecraft 26.3 biome definitions, placed features, configured features, and surface rules. Cover all three dimensions. Distinguish biome decoration and terrain generation from structures, mobs, loot, and unrelated gameplay systems.

Audit at least these groups:

- **Overworld terrain and geology:** stone, deepslate, bedrock, dirt, coarse dirt, rooted dirt, grass block, podzol, mycelium, mud, clay, gravel, sand, red sand, sandstone, red sandstone, base terracotta, calcite, tuff, dripstone block, granite, diorite, andesite, moss block, and other surface/underground replacement materials.
- **Overworld vegetation:** every tree family and its logs, wood, leaves, saplings, propagules, roots, hanging roots, azalea, moss, grasses, ferns, bushes, ground cover, eligible flowers, mushrooms, vines, cave vines, glow lichen, cactus, sugar cane, bamboo, pumpkins, melons, berries, and other feature-placed plants. Apply the color-variant flower exclusion; eyeblossom is excluded explicitly.
- **Overworld aquatic and coastal features:** seagrass, kelp, lily pads, mangrove vegetation, coral blocks/fans/wall fans, sea pickles, beach/ocean-floor materials, snow layers, ice, packed ice, blue ice, and frosted ice where referenced by biome or feature data.
- **Nether biomes:** netherrack; soul sand and soul soil; basalt and smooth basalt; blackstone; magma block; gravel; bone block; crimson and warped nylium, fungi, stems, hyphae, wart blocks, shroomlight, roots, sprouts, twisting/weeping vines, nether wart, fire, lava placements, and biome-specific ground/ceiling decorations. Nether ore-like veins must remain generated but use their host material instead of ore blocks.
- **End biomes and island generation:** end stone, chorus plant, chorus flower, island terrain/variation, and every other block state referenced by End biome, placed-feature, configured-feature, or island-generation data. Keep End structures (obsidian pillars, gateways, portal platform, End cities/ships) separately classified unless explicitly included in biome/worldgen scope.
- **Caves and underground biomes:** dripstone, pointed dripstone, amethyst geodes (budding amethyst and cluster/bud stages when referenced), calcite, tuff, lush-cave vegetation and water plants, cave mushrooms, and non-sculk Deep Dark content only when independently referenced outside the excluded sculk family.
- **Cross-dimension terrain/features:** audit surface rules, carvers, ore-vein hosts, geodes, springs, and feature replacement targets rather than limiting the inventory to decorative plants.

This is an audit checklist, not a claim that every named block is a direct biome dependency. Every final entry must cite a concrete 26.3 biome, placed-feature, configured-feature, carver, or surface-rule reference and be labeled **required**, **substituted**, **excluded**, or **structure-only** before implementation starts. Do not infer a dependency merely because a block exists in the game.
