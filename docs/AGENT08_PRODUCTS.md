# Agent 08 Product System

This slice adds the standalone C# product and packaging domain model for Neon Harbor.

## Runtime Surface

- Product definitions use stable string IDs and fictional Neon Goods names from the PRD.
- Quality tiers are `trash`, `poor`, `standard`, `premium`, and `pristine`.
- Product metadata snapshots keep stable IDs, variant name, quality, effects, additive history, crafting history, calculated value, risk, package type, contained units, and creation time.
- Package definitions are data objects with stable IDs, unlock rank IDs, units per package, and stack limits.
- Default packages are `pouch` = 1 unit, `jar` = 5 units, and `crate` = 20 units.
- Debug command hook: `nh_spawn_product <productId> <quality> <quantity>`.

The implementation intentionally contains no real-world recipes, chemistry, or contraband instructions.

## Deterministic Tests

Run the deterministic test harness after installing a C# compiler:

```powershell
.\tests\run-tests.ps1
```

The harness includes product tests for quality mapping, value calculation, package/unpackage behavior, metadata preservation, and the `nh_spawn_product` debug command.
