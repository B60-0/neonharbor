# Debug Commands

`debug-commands.js` exports `createDebugCommands(deps)`, a dependency-free ES module registry for browser game state. It does not integrate itself into the app; callers own console UI, cheat gating, rendering, and persistence policy.

## Create a Registry

```js
import { createDebugCommands } from "./systems/debug-commands.js";

const debug = createDebugCommands({
  state: gameState,
  storage: window.localStorage,
  saveKeyPrefix: "neonharbor",
  save: (slot, state) => ({ success: true, message: `saved=${slot}` }),
  load: (slot, state) => ({ success: true, message: `loaded=${slot}` }),
  reloadData: (state) => ({ success: true, message: "reload_started" }),
  generateOrder: (customerId, state) => ({ success: true, message: `order=${customerId}.custom` })
});

const result = debug.execute("nh_set_cash 500");
```

All dependency callbacks are optional. Without callbacks, the registry mutates the supplied `state` object and uses `localStorage` when available for `nh_save` and `nh_load`. If no state is supplied, it creates an internal debug state.

## Registry API

- `debug.commands`: command descriptors in registration order.
- `debug.register(name, usage, summary, handler)`: adds or replaces a command.
- `debug.execute(commandLine)`: returns `{ success, message }`.
- `debug.tryExecute(commandLine)`: returns `{ handled, result }`.
- `debug.has(name)`: checks whether a command exists.
- `debug.get(name)`: returns one descriptor or `null`.
- `debug.list()`: returns descriptors.
- `debug.snapshot()`: returns a JSON-safe snapshot of the current debug state.

Command parsing supports whitespace-separated arguments plus single-quoted and double-quoted tokens.

## Required Commands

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

Quality values are `Trash`, `Poor`, `Standard`, `Premium`, and `Pristine` case-insensitively. Amounts, quantities, and wanted levels must be integer values; quantities must be positive and balances must be non-negative.

## State Shape

The registry is intentionally forgiving so it can sit beside prototypes and future systems. It recognizes and updates these fields when present:

- Inventory: `state.inventory` or `state.items`, as an object or `Map`.
- Product stacks: `state.products`, as an array.
- Effects: `state.activeEffects`, as a `Set` or array.
- Money: `state.cash`, `state.account`, `state.accountBalance`, or `state.wallet.cash` / `state.wallet.accountBalance`.
- Rank: `state.rankId` or `state.rank`.
- Wanted: `state.wantedLevel` or `state.wanted`.
- Weather: `state.weatherId` or `state.weather`.
- Customers: `state.customers`, as an object or `Map`; `state.knownCustomers`, as a `Set`, is also updated when present.
- Relationships: `state.relationships`, as an object.
- Orders: `state.orders`, as an array.
- Ownership: `state.ownedProperties` and `state.ownedVehicles`, as `Set`s or arrays.
- Saves: `state.savedSlots`, as a `Set` or array.

Missing containers are created on demand.

## Callback Results

Custom handlers and dependency callbacks may return a string, a boolean, or `{ success, message }`. String results are treated as successful output. Exceptions are caught and returned as failed command results.
