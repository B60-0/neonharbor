# QA Debug Layer

The gameplay debug layer lives under `src/NeonHarbor.Gameplay/Debug`.

## Command Router

`DebugCommandRouter` is the shared in-game command router. Register the full PRD command set with:

```csharp
var state = new DebugCommandState(wallet);
var telemetry = new QaTelemetryCounters();
GameplayDebugCommands.RegisterRequired(router, state, telemetry);
```

Supported PRD commands:

- `nh_help`
- `nh_save [slot]`
- `nh_load <slot>`
- `nh_give_item <itemId> <quantity>`
- `nh_spawn_product <productId> <quality> <quantity>`
- `nh_apply_effect <effectId>`
- `nh_set_rank <rankId>`
- `nh_set_cash <amount>`
- `nh_set_account <amount>`
- `nh_unlock_customer <customerId>`
- `nh_set_relationship <customerId> <value>`
- `nh_generate_order <customerId>`
- `nh_set_wanted <level>`
- `nh_weather <weatherId>`
- `nh_buy_property <propertyId>`
- `nh_buy_vehicle <vehicleId>`
- `nh_reload_data`

Commands use stable IDs and fictional debug state. The save/load/reload commands have optional callbacks so Unity or the real save/content systems can replace the in-memory defaults without changing console input.

## Telemetry Counters

`QaTelemetryCounters` tracks deterministic totals and keyed reasons for:

- sales and failed sale reasons
- generated orders by customer
- police encounter reasons
- rival events by kind
- employee blocked reasons
- station throughput units by station
- cash bottleneck reasons

Use `CreateSnapshot()` when tests, UI, or logs need an immutable view of the current counters.

## Deterministic Scenarios

`src/NeonHarbor.Tests/Debug/QaDebugScenarioHarness.cs` covers:

- first sale
- broker sale
- supplier drop
- employee route
- police search
- laundering
- rival influence

The harness also verifies every required `nh_*` command is registered and that all telemetry buckets can be incremented deterministically.

## Running Tests

Preferred command when the .NET SDK is installed:

```powershell
dotnet run --project src/NeonHarbor.Tests/NeonHarbor.Tests.csproj
```

To run only the QA scenarios from another harness or an interactive runner, call:

```csharp
string report = QaDebugScenarioHarness.RunAllAsText();
```

The legacy PowerShell harness is:

```powershell
powershell -ExecutionPolicy Bypass -File tests/run-tests.ps1
```

It is narrower than the SDK project and may need updates as new source folders are added.
