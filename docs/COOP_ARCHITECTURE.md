# Co-op Architecture

Neon Harbor co-op starts as a host-authoritative state contract layer, not a polished transport. No Unity Netcode package or alternate multiplayer dependency is currently present in the repo, so the first step is a small abstraction in `NeonHarbor.Core/Networking` and deterministic gameplay-facing contracts in `NeonHarbor.Gameplay/NetState`.

## Dependency Tradeoff

Unity Netcode would provide object replication, RPCs, ownership helpers, and editor tooling. Adding it now would also lock the project into package setup, Unity-version constraints, serialization choices, and scene-object assumptions before the save/state contracts are stable.

The current abstraction keeps state models portable:

- Commands use stable command IDs, actor peer IDs, client sequences, and requested world minutes.
- Host events use stable event IDs, host sequence numbers, authoritative peer IDs, and schema versions.
- A host command ledger makes duplicate command delivery idempotent.
- Gameplay systems expose deterministic contracts before any transport or prediction layer is selected.

## Host-Authoritative Domains

All shared state below is owned by the host. Clients may request mutations, but only accepted host events commit state.

| Domain | Snapshot | Dedupe key | Conflict rule |
|---|---|---|---|
| Inventory transactions | `snapshot.inventory_containers` | `commandId + sourceContainerId + targetContainerId + sourceSlotIndex` | Host serializes transactions by receipt order. Failed target adds roll back source removal. |
| Station timers | `snapshot.production_stations` | `commandId + stationId + recipeId` | Host consumes inputs, starts timers, advances remaining time, and places outputs once. |
| Customer orders | `snapshot.customer_states` | `customerId + activeOrderWindowStartWorldMinute` | Host generates at most one order per customer window. Concurrent requests race by host sequence. |
| Broker sales | `snapshot.broker_states` | `brokerId + hostSalesTickWorldMinute` | Host simulates ticks and applies inventory/cash deltas in stable customer ID order. |
| Vehicle ownership/cargo | `snapshot.vehicle_states` | `vehicleId + cargoContainerId` | Host owns purchase, driver lease, position handoff, and cargo container mutations. |
| Police states | `snapshot.police_states` | `districtId + wantedSubjectId + hostSequence` | Host evaluates suspicion, wanted levels, checkpoints, confiscation, and pursuit state. |
| Properties | `snapshot.property_portfolio` | `propertyId + placedObjectId` | Host owns purchases and build placement. Concurrent placements resolve by host sequence. |
| Saves | `snapshot.save_game` | `saveSlot + hostSequence` | Host captures shared save snapshots. Clients can request saves but cannot write shared save state directly. |

## Ownership Rules

`DeterministicOwnershipResolver` distinguishes state authority from interaction leases:

- `AuthoritativePeerId` is always the host for shared simulation state.
- `InteractionOwnerPeerId` is optional and short-lived, used for a player currently driving a vehicle, operating a station UI, or dragging inventory.
- Leases are acquired by host sequence, so the same command order produces the same result across replays.
- Cargo, station contents, broker inventory, police state, property ownership, and saves never become client-authoritative.

## Network Event Models

`NetworkEventModels.cs` defines first-pass committed event payloads for:

- Inventory transfers.
- Station timer state.
- Customer order generation.
- Broker sales.
- Vehicle owner/driver/cargo state.
- Police state.
- Property mutations.
- Save commits.

These models intentionally store stable IDs, primitive quantities, schema versions through envelopes, and world minutes. They do not store Unity object references, array-index ownership, or content that would break save compatibility.

## Current Deterministic Harnesses

`src/NeonHarbor.Tests/NetStateCoopTests.cs` covers:

- Duplicate inventory transfer commands apply once.
- Duplicate and concurrent station start requests consume inputs and produce outputs once.
- Two player requests for the same customer order window generate a single order.

Run when a .NET SDK is available:

```powershell
dotnet run --project src/NeonHarbor.Tests/NeonHarbor.Tests.csproj
```
