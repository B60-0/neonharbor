# QA Playtest Scenarios

These scenarios cover deterministic manual browser checks for the standalone first-person web prototype. Keep all observations fictional and game-system oriented; do not add real-world product, supplier, or evasion instructions to test notes.

## Run Targets

Start the browser prototype from the repository root:

```powershell
node web/server.mjs
```

Open the first-person game at:

```text
http://127.0.0.1:4173/web/game/index.html
```

If port `4173` is busy, use the browser-game README convention:

```powershell
node web/server.mjs 4174
```

Then open:

```text
http://127.0.0.1:4174/web/game/index.html
```

Fast web smoke test:

```powershell
node web/tests/smoke.mjs
```

Headless browser smoke test for the 3D game:

```powershell
node web/tests/game-browser-smoke.mjs
```

Deterministic gameplay and QA/debug harness:

```powershell
dotnet run --project src/NeonHarbor.Tests/NeonHarbor.Tests.csproj
```

Legacy PowerShell harness, when needed:

```powershell
powershell -ExecutionPolicy Bypass -File tests/run-tests.ps1
```

## Browser Reset

Before each browser scenario, use a fresh page session or reset state through the debug console.

1. Open the run URL.
2. Click `Enter Rust Quay`.
3. Click the canvas to lock pointer.
4. Press backtick to open the debug console.
5. Run only fictional `nh_*` commands and stable IDs from repository data.

Default starting state should include `Drifter I`, `$320` cash, `$0 acct`, wanted level `0`, `6` Seafoam Bloom units, known Rust Quay customers, active orders, visible minimap, phone tabs, NPCs, and vehicles.

## Scenario Matrix

| Scenario | Primary browser coverage | Automated reference |
|---|---|---|
| First sale | NPC interaction, inventory decrement, cash increase, sale telemetry | `QaDebugScenarioHarness` first sale via `dotnet run --project src/NeonHarbor.Tests/NeonHarbor.Tests.csproj` |
| Broker sale | Debug setup, broker command/state readiness, telemetry review | `QaDebugScenarioHarness` broker sale |
| Supplier drop | Supplier/dead-drop data visibility, debug item grant, inventory review | `QaDebugScenarioHarness` supplier drop |
| Employee route | Debug/state readiness, telemetry review | `QaDebugScenarioHarness` employee route |
| Police search | Wanted/debug setup, customer sale flag path, police telemetry | `QaDebugScenarioHarness` police search |
| Laundering | Cash/account transition and cash bottleneck telemetry | `QaDebugScenarioHarness` laundering |
| Rival influence | Rival event telemetry and district pressure readiness | `QaDebugScenarioHarness` rival influence |
| Vehicle entry/drive/exit | Vehicle prompt, driving state, minimap movement, exit state | `node web/tests/game-browser-smoke.mjs` plus manual pass |
| Minimap navigation | District signs, map tab, minimap player/target orientation | `node web/tests/game-browser-smoke.mjs` canvas boot check |
| Phone/debug console | Phone tabs and `nh_*` command execution | `node web/tests/smoke.mjs` command presence check |
| Save/load | Browser debug save/load and localStorage round trip | `node web/tests/smoke.mjs`; C# save tests in .NET harness |

## First Sale

Purpose: verify the direct customer sale loop from first-person interaction.

Setup:

1. Reset the browser session.
2. Open the phone with `P`; confirm `Orders` lists Rust Quay customers.
3. Optional deterministic inventory top-up: run `nh_spawn_product bloom_seafoam Standard 6` or `nh_give_item bloom_seafoam 6`.

Steps:

1. Close the phone.
2. Walk to a nearby Rust Quay NPC until the interaction prompt appears.
3. Press `E`.
4. Reopen the phone and inspect `Inventory` and `Debug`.

Expected:

- Objective text reports a completed fictional sale, or names the product needed if inventory was insufficient.
- Cash increases on success.
- `Inventory` shows fewer `Seafoam Bloom` units on success.
- Phone `Debug` telemetry increments `Sales`.
- If the deterministic sale outcome flags risk, wanted level and `Police Encounters` may increment by `1`.

## Broker Sale

Purpose: verify broker sale readiness in the browser and deterministic broker sale coverage in the system harness.

Setup:

1. Reset the browser session.
2. Run `nh_set_cash 2000`.
3. Run `nh_spawn_product bloom_seafoam Standard 10`.
4. Open phone `Debug` and record baseline telemetry.

Steps:

1. Confirm `data/brokers.json` stable browser content is represented by the loaded app state through no console errors and normal boot.
2. Run the .NET deterministic harness command from this document.
3. In the browser, use the phone `Debug` tab to confirm telemetry remains readable after the setup commands.

Expected:

- Browser accepts debug setup commands without errors.
- Automated harness reports broker sale coverage.
- No browser console errors occur during phone/debug review.
- Test notes should reference fictional broker IDs such as `broker_rust_quay` only as game data, not real logistics.

## Supplier Drop

Purpose: verify supplier/dead-drop readiness and deterministic supplier drop coverage.

Setup:

1. Reset the browser session.
2. Run `nh_give_item bloom_seafoam 1` to confirm inventory command routing.
3. Open phone `Inventory`.

Steps:

1. Confirm inventory updates after the debug grant.
2. Navigate toward Rust Quay interactable props and district signage to confirm world interaction prompts still work after inventory changes.
3. Run the .NET deterministic harness command from this document.

Expected:

- Browser inventory updates deterministically.
- World prompts still appear and interact after debug inventory mutation.
- Automated harness covers supplier drop timer/marker behavior.
- Test notes may cite fictional IDs such as `vendor_tide_kiosk` and `dead_drop.rust_quay_locker`.

## Employee Route

Purpose: verify employee route scenario is covered by deterministic tests and browser telemetry can expose route-blocking counters.

Setup:

1. Reset the browser session.
2. Open phone `Debug`.
3. Record `Employee Blocked` and `Station Throughput`.

Steps:

1. Interact with `Tide Motel Room` to produce fictional Seafoam Bloom.
2. Reopen phone `Debug`.
3. Run the .NET deterministic harness command from this document.

Expected:

- `Station Throughput` increments after safehouse production.
- `Employee Blocked` remains visible in the debug telemetry list.
- Automated harness covers employee route success and blocked reasons.

## Police Search

Purpose: verify wanted state and police encounter telemetry paths.

Setup:

1. Reset the browser session.
2. Run `nh_set_wanted 1`.
3. Run `nh_spawn_product bloom_seafoam Standard 6`.

Steps:

1. Confirm HUD shows `Wanted 1`.
2. Complete a first sale with a Rust Quay NPC.
3. Open phone `Debug`.
4. Run the .NET deterministic harness command from this document.

Expected:

- HUD wanted level reflects debug setup.
- Sale interaction remains playable while wanted.
- `Police Encounters` is visible and may increment if the deterministic sale outcome is flagged.
- Automated harness covers search outcomes without relying on real-world evasion details.

## Laundering

Purpose: verify the fictional cash-to-account abstraction and deterministic laundering coverage.

Setup:

1. Reset the browser session.
2. Run `nh_set_cash 600`.
3. Confirm HUD cash is `$600`.

Steps:

1. Use the browser slice's available laundering interaction if exposed by the current build.
2. If no browser interaction is exposed, record that the current browser slice requires system harness coverage.
3. Run the .NET deterministic harness command from this document.

Expected:

- Browser HUD and phone telemetry remain stable after cash debug setup.
- Automated harness covers laundering start/complete, limits, unavailable funds, and cash bottlenecks.
- Any browser limitation is logged as "not exposed in current web slice," not as a failed system test.

## Rival Influence

Purpose: verify rival pressure readiness through telemetry and deterministic system coverage.

Setup:

1. Reset the browser session.
2. Open phone `Debug`.
3. Record `Rival Events`.

Steps:

1. Use district signs or the map tab to confirm district navigation data is visible.
2. Run the .NET deterministic harness command from this document.
3. Return to browser and confirm phone/debug UI remains responsive.

Expected:

- `Rival Events` telemetry is visible.
- District map data remains readable.
- Automated harness covers fictional rival influence changes, using IDs such as `blacklight_watch` or `blacklight_price_cut`.

## Vehicle Entry, Drive, Exit

Purpose: verify first-person vehicle control.

Setup:

1. Reset the browser session.
2. Approach a visible vehicle until its prompt appears.

Steps:

1. Press `E` to enter.
2. Confirm objective title changes to `Driving`.
3. Hold `W` to drive forward.
4. Use `A` and `D` to steer.
5. Use `S` to reverse/brake.
6. Press `F` to exit.

Expected:

- HUD text changes to the driving prompt.
- Minimap player marker moves while driving.
- Vehicle responds to forward, reverse, and steering input.
- `Vehicle Entries` increments in phone `Debug`.
- Pressing `F` returns the player to first-person walking with objective text `Back on foot.`

## Minimap Navigation

Purpose: verify world orientation, district tracking, and phone map consistency.

Setup:

1. Reset the browser session.
2. Open phone map with `M`.

Steps:

1. Confirm district cards render in the phone map.
2. Close the phone.
3. Walk or drive toward a district sign.
4. Press `E` on the sign.
5. Watch the minimap while moving away from and back toward the sign.

Expected:

- Phone map lists authored district names and identities.
- Interacting with a district sign changes the tracked district and objective title.
- Minimap remains visible and updates player orientation and nearby targets.
- No HUD or phone overlap blocks the minimap at the default desktop viewport.

## Phone And Debug Console

Purpose: verify browser management surfaces and command routing.

Setup:

1. Reset the browser session.
2. Press `P`.

Steps:

1. Cycle through `Orders`, `Inventory`, `Map`, and `Debug`.
2. Press backtick.
3. Run `nh_help`.
4. Run `nh_set_cash 777`.
5. Run `nh_set_account 123`.
6. Run `nh_generate_order mira_ash`.
7. Press `Escape`.

Expected:

- Phone tabs render without console errors.
- Debug console returns command output.
- HUD cash and account values update.
- `Orders Generated` increments after `nh_generate_order mira_ash`.
- `Escape` closes phone/debug overlays.

## Save And Load

Purpose: verify browser localStorage save/load round trip.

Setup:

1. Reset the browser session.
2. Press backtick.

Steps:

1. Run `nh_set_cash 999`.
2. Run `nh_set_account 111`.
3. Run `nh_save qa_slot`.
4. Run `nh_set_cash 1`.
5. Run `nh_load qa_slot`.
6. Refresh the page.
7. Open the debug console and run `nh_load qa_slot` again.

Expected:

- Save command returns success.
- Load command restores the saved cash/account values.
- Save data survives browser refresh in localStorage.
- Phone and HUD remain responsive after load.
- For deeper save compatibility, run the .NET harness command listed above.

## Reporting Template

Use this format when handing playtest results to another agent:

```text
Scenario: <name>
Run URL: http://127.0.0.1:4173/web/game/index.html
Build command: node web/server.mjs
Test commands run: <commands and pass/fail>
Browser: <browser/version if known>
Result: Pass / Fail / Blocked
Notes: <short fictional, non-actionable observation>
Changed files: web/game/docs/QA_PLAYTEST_SCENARIOS.md
```
