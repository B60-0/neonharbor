# World and Map Marker Scaffolding

Agent 06 establishes the first data-driven world slice for districts and map markers. Runtime state stores stable IDs only, so future save files can preserve unknown or missing content without relying on array indexes.

## Data

- `data/districts.json` contains district definitions, unlock conditions, pressure values, rival influence, customer IDs, supplier IDs, and placeholder coordinates for dead drops, checkpoints, vendors, properties, and discoveries.
- `data/map_markers.json` contains marker definitions that are not derived from district locations, such as objectives and vehicles.

Coordinates are placeholder map-space values. They are intentionally not final art or final layout.

## Runtime

- `DistrictManager` evaluates unlocks from rank, contacts, story flags, and manual debug unlocks.
- `MapMarkerManager` derives district markers and filters them by marker kind, district, unlock state, active state, and discovery state.
- `MapMarkerPresenter` converts world markers into UI-facing view models with stable icon keys.

## Tests

Run the deterministic harness with:

```powershell
dotnet run --project src/NeonHarbor.Tests/NeonHarbor.Tests.csproj
```
