# Data Schemas

All authored content lives in `data/` as JSON registry documents. Files use stable IDs and intentionally fictional content.

## Registry Document

Each data file follows this top-level shape:

```json
{
  "schemaVersion": 1,
  "kind": "effects",
  "items": [
    {
      "id": "effect.focus_glow",
      "displayName": "Focus Glow",
      "summary": "Fictional placeholder effect.",
      "tags": ["fictional"]
    }
  ]
}
```

Required fields:

- `schemaVersion`: integer registry schema version.
- `kind`: category name for the file.
- `items`: array of definitions.
- `items[].id`: stable ID. Use lowercase ASCII letters, numbers, `.`, `_`, `-`, `/`, or `:`.
- `items[].displayName`: user-facing original name.

Optional common fields:

- `summary`: short design-facing description.
- `tags`: string array.
- `references`: object containing stable-ID references to other registry entries.

## Businesses

Business definitions are supported through the common registry document shape and the typed content-pack `businesses` array. Business entries add:

- `districtId`: stable ID of the district where the front is located.
- `price`: account-balance purchase cost.
- `buildableSize`, or typed `buildableWidth` and `buildableDepth`: storage/build footprint exposed by the front.
- `maxLaunderingAmount`: maximum queued laundering amount per 24-hour cycle.
- `processingMinutes`: laundering timer length; baseline fronts use `1440`.
- `employeeCap` or `employeeCapacity`: defaults to `0`; front storage areas do not support employees unless explicitly raised.

## Current Stub Files

- `effects.json`
- `additives.json`
- `products.json`
- `customers.json`
- `brokers.json`
- `suppliers.json`
- `employees.json`
- `vehicles.json`
- `properties.json`
- `businesses.json`
- `districts.json`
- `police.json`
- `weather.json`
- `rival_events.json`
- `dead_drops.json`
- `ranks.json`
- `tutorial_quests.json`

## Rank Fields

Rank records use `recordType` to separate `rankTier`, `xpSource`, `netWorthMilestone`, and `storyMilestone` entries inside `ranks.json`. Rank tiers define XP thresholds, unlock grants, customer budget multipliers, and the repeatable Harbor King endgame settings.

## Vehicle Fields

Vehicle definitions extend the common registry item shape with gameplay stats used by Harbor Auto purchases and owned vehicle state:

- `price`: non-negative account-balance cost.
- `cargoSlots`: number of trunk inventory slots.
- `speedRating`: coarse UI/runtime speed tier.
- `topSpeed`: baseline top speed for driving hooks.
- `acceleration`: baseline acceleration for driving hooks.
- `spawnLocationId`: stable location ID for dealership spawn hooks.
- `defaultParkingLocationId`: stable location ID used after purchase.

## Customer Fields

Customer definitions include district, quality standard, favorite effects, product affinities, base budget, min/max orders per week, order time, preferred day, call-police chance, relationship, and dependence. Product and effect references must use stable fictional content IDs; `orderTime` is authored as `HH:mm`.

## Broker Fields

Broker records extend the common registry item fields with `districtId`, `hireCost`, `revenueCut`, `inventorySlots`, and `customerCap`. Broker revenue cut is a decimal fraction of gross sales; stored cash tracks only the player's post-cut earnings until collected.

## Property And Business Fields

Property records may define `price`, `districtId`, `buildableSize`, `loadingBays`, `employeeCap`, `baseTemperatureCelsius`, `hasWater`, `hasPower`, and `supportedFeatures`. `buildableSize` can be an object with `width` and `depth`; loaders also accept legacy `buildableWidth`/`buildableDepth`.

Business records may use the same buildable fields. Businesses default to zero employee capacity unless `employeeCap` or `employeeCapacity` is explicitly authored.

## Supplier Fields

Supplier records extend the common registry item fields with `preferredDistrictId`, `unlock`, `orderPolicy`, `debtPolicy`, and `catalog`. Defaults are 10 items per dead-drop order and 30 in-game minutes per item. Catalog items are fictional stable IDs with abstract unit debt values, not real-world recipes or chemistry.

## Dead Drop Fields

Dead drop records use `districtId`, placeholder `position` coordinates, `enabled`, and optional `allowedSupplierIds` to select supplier delivery locations and create map markers.

## Tutorial Quest Fields

Tutorial quest records use `kind: "tutorial_quests"` with stable quest IDs, ordered stable step IDs, completion signal IDs, blocked-step hints, placeholder dialogue, and optional rewards. Runtime progress stores quest IDs, completed step IDs, signal counts, and granted reward IDs so save/load can resume without duplicating rewards.

## Stability Rules

- Never rename an ID once it has shipped in a save-compatible build.
- Deprecate entries with a field such as `"status": "deprecated"` instead of deleting them.
- Save files should store IDs, quantities, timestamps, and schema versions only.
- Registry loaders must reject duplicate IDs within a category.
- Cross-file references should be validated before gameplay consumes data.

## Typed Content Registry

Agent 01 adds a typed content registry layer for gameplay-facing definitions. Typed files may use top-level arrays such as `effects`, `additives`, `products`, `packages`, `customers`, `brokers`, `suppliers`, `employeeRoles`, `vehicles`, `properties`, `businesses`, `districts`, `policeRules`, `weather`, and `rivalEvents`.

The runtime schema version is `1`, documented by `data/content.schema.json`. `ContentRegistryBuilder` rejects unsupported schema versions, duplicate IDs within each typed category, missing required fields, and broken references such as additive effect IDs or district IDs.

The debug hook for this layer is `nh_reload_data`; it is a reload command stub that callers can bind to their own file loading path.
