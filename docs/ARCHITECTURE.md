# Architecture

Neon Harbor is organized around a small set of shared contracts in `NeonHarbor.Core`. Gameplay, world, and UI systems should depend on Core contracts instead of depending directly on each other.

## Boundaries

```text
NeonHarbor.Core
  Stable IDs
  Data registry loading contracts
  Save snapshot contracts
  Inventory contracts
  Interactable contracts
  Clock/time contracts
  Debug command contracts
  Data validation contracts

NeonHarbor.Gameplay
  Product, inventory behavior, economy, NPC demand, progression

NeonHarbor.World
  Districts, world objects, weather, police/rival simulation hooks

NeonHarbor.UI
  Phone apps, debug console, HUD, menus

data
  JSON content definitions with stable IDs
```

Co-op prep lives behind dependency-free host-authoritative contracts. See `docs/COOP_ARCHITECTURE.md` for state domains, event models, ownership rules, and the current deterministic harnesses.

## Dependency Rules

- `Core` must not depend on `Gameplay`, `World`, `UI`, or Unity-specific APIs.
- `Gameplay`, `World`, and `UI` may depend on `Core`.
- Cross-system communication should use stable IDs, snapshots, and small interfaces.
- Save data stores IDs and primitive state, not object references or array indexes.
- Registry content is authoritative for authored definitions.

## Save Compatibility

Every save section carries a `schemaVersion`. Future migrations should:

- Back up the previous save before migration.
- Preserve unknown or missing content as unresolved stable IDs where possible.
- Prefer additive fields with defaults over destructive rewrites.
- Keep deterministic seeds for scheduled demand, weather, and rival events.

## Testing Expectations

Every system should include at least one automated test, deterministic debug harness, or documented fixture. Features affecting save state must include a save/load round trip test before they are considered complete.
