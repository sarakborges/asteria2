# Fluid domain

## Minecraft 26.3 reference

The current implementation covers the core local-world fluid lifecycle:

- \`Fluid\` owns a state definition, default state, registry holder, fluid-family identity, tick delay and directional replacement contract.
- The built-in registry registers \`empty\`, \`flowing_water\`, \`water\`, \`flowing_lava\` and \`lava\`. All possible states are added to the fluid-state ID map.
- \`FlowingFluid\` supplies the shared \`falling\` and \`level\` properties, source/flowing family identity, amount/height/shape calculation, legacy liquid-block conversion, flow vectors, source regeneration, slope search, vertical/horizontal spreading and scheduled-tick handling.
- \`WaterFluid\` and \`LavaFluid\` define the Overworld delays and horizontal spread parameters. Water supports source regeneration; lava does not by default. Downward lava contact with a liquid water block converts the water position to stone.
- \`LiquidBlock\` stores the vanilla legacy level range 0–15 and maps it to source or flowing fluid states. Lava blocks emit light level 15; water emits no block light.
- Fluid replacement is directional and type-specific. Water can replace sufficiently tall lava while flowing downward; lava does not replace water.
- \`Block\` provides generic waterloggable-container behavior based on the \`waterlogged\` state property. Compatible water flow preserves the target block, fills its container and schedules the contained water tick.
- Cross-collision blocks, leaves, walls and multiface blocks use the same generic waterlogged-fluid lookup. Their block-specific shapes, light and support rules remain separate.
- \`FluidState.GetFlow\` and \`FlowingFluid.GetFlow\` expose normalized flow vectors from neighbouring fluid heights, including the downward component for falling fluid near solid faces. The \`blocks_fluid_flow\` tag suppresses sampling fluid below an empty neighbouring cell.
- \`OverworldWorld\` owns deterministic scheduled block/fluid queues. \`Tick()\` advances local game time and processes due updates. Fluid ticks created through \`WorldGenRegion\` enter the same world queues.
- Fluid tick entries are stored with proto-chunk tick data. \`ChunkSection\` tracks non-empty fluids and randomly ticking fluids independently from block states.

## Remaining work

This is not yet full Minecraft 26.3 fluid parity. The current subsystem still needs:

- Complete lava random-tick/fire behavior, as well as the fire block/tag entries required to support it. Audio, particles, entity effects and item/bucket interactions remain out of scope.
- Game-rule and environment-attribute integration for source conversion and dimension-specific lava speed. The current implementation uses the Overworld defaults.
- The full vanilla fluid-container contract for non-water fluids and blocks whose replacement behavior is driven by \`washed_away_by_fluids\`, rather than the current generic waterlogged-property support.
- Full neighbour-update propagation when blocks or contained fluids change. Current waterlogged updates schedule ticks in their explicit \`UpdateShape\` paths; the local world setter does not yet dispatch the complete vanilla neighbour-update graph.
- Persistence/reload wiring for the in-memory scheduled tick queues. Proto-chunk saved tick containers can pack fluid ticks, but restoring them into the active world scheduler is not yet integrated.
- Further parity/performance work for the fluid spread implementation, including vanilla spread-context caches and exact edge-case validation against the 26.3 source.
- Client-side fluid rendering and surface-face visibility integration. The model currently exposes fluid shapes and flow vectors, not a completed fluid renderer.

The local tests cover registry/state IDs, legacy-level round trips, water and lava spreading, timing, source regeneration, slope selection, flow vectors, replacement rules, waterlogging, lava-water contact and stale tick rejection. The GitHub Actions workflow in `.github/workflows/block-registry.yml` runs this harness and builds `Asteria2.csproj` on pushes to `feature/**` branches and on pull requests targeting `main` or `foundation`. The workflow status must be checked separately for the relevant commit.

## Reference source

- [Fluid — Minecraft 26.3](https://mc-packet-reference.netlify.app/26.x/source/net/minecraft/world/level/material/Fluid/)
- [FluidState — Minecraft 26.3](https://mc-packet-reference.netlify.app/26.x/source/net/minecraft/world/level/material/FluidState/)
- [Fluids — Minecraft 26.3](https://mc-packet-reference.netlify.app/26.x/source/net/minecraft/world/level/material/Fluids/)
- [FlowingFluid — Minecraft 26.3](https://mc-packet-reference.netlify.app/26.x/source/net/minecraft/world/level/material/FlowingFluid/)
- [WaterFluid — Minecraft 26.3](https://mc-packet-reference.netlify.app/26.x/source/net/minecraft/world/level/material/WaterFluid/)
- [LavaFluid — Minecraft 26.3](https://mc-packet-reference.netlify.app/26.x/source/net/minecraft/world/level/material/LavaFluid/)
- [LiquidBlock — Minecraft 26.3](https://mc-packet-reference.netlify.app/26.x/source/net/minecraft/world/level/block/LiquidBlock/)
