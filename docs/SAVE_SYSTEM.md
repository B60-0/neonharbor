# Neon Harbor Save/Load Architecture

The save layer is a data-only snapshot system for future Unity gameplay systems. It stores stable string IDs for content references and save-instance IDs for runtime objects such as containers, vehicles, placed objects, and item stacks.

## Core Types

- `SaveGame` is the root versioned model.
- `SaveGame.CurrentSchemaVersion` is the version supported by this build.
- `SaveGameSerializer` reads and writes deterministic JSON with camel-case fields.
- `SaveService` writes slots, loads slots, validates missing content, and applies migrations.
- `SaveMigrationRunner` applies registered `ISaveMigration` hooks in version order.
- `FileSaveStore` persists slot JSON and migration backups.
- `InMemorySaveStore` supports deterministic tests and debug harnesses.

## Sections

`SaveGame` currently contains serializable sections for:

- player
- inventory
- money
- rank
- known products
- customers
- brokers
- suppliers
- properties
- businesses
- vehicles
- police
- weather
- rival faction
- world time

## Missing Content

`SaveContentValidator` checks registry-backed stable IDs against an `ISaveContentCatalog`. Missing content is reported in `SaveLoadResult.ContentReport` and copied into `SaveGame.MissingContent`. The original stable IDs are preserved so removed or disabled content can be restored later without losing player state.

Save-instance IDs, such as `containerId`, `stackId`, `vehicleInstanceId`, and `objectInstanceId`, are not treated as registry content.

## Migration Backups

When `SaveService.Load(slot)` sees an older schema version, it first calls `ISaveStore.Backup(...)` with the raw pre-migration JSON. Only after the backup succeeds does it apply migrations and overwrite the slot with upgraded JSON.

## Debug Hooks

`SaveDebugCommands` registers:

- `nh_save [slot]`
- `nh_load <slot>`

These commands depend on `ISaveGameStateProvider`, implemented by `GameStateSnapshot` as a minimal deterministic bridge until full gameplay systems own their state.

## Tests

Run the full deterministic test executable with:

```powershell
dotnet run --project tests/NeonHarbor.Tests/NeonHarbor.Tests.csproj
```

The current test coverage includes round-trip serialization, stable-ID field checks, migration backup behavior, missing-content preservation, and `nh_save`/`nh_load` command hooks.
