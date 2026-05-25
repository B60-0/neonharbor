# Browser Save Schema

`save-schema.js` defines the browser slice save contract without depending on app code or third-party libraries.

## Exports

- `CURRENT_SAVE_VERSION`: current schema version number.
- `createNewSave(seed)`: builds a normalized versioned save from optional seed data.
- `serializeSave(save)`: migrates and normalizes a save, then returns JSON.
- `deserializeSave(payload)`: parses JSON or accepts an object, migrates it, and returns a normalized save object.
- `migrateSave(save)`: upgrades older or legacy browser-shaped saves to `CURRENT_SAVE_VERSION`.

## Shape

The root save is data-only:

```js
{
  version: 1,
  meta: { slotId, playtimeSeconds },
  world: { day, minute, districtId, weatherId },
  player: { cash, account, wantedLevel, rankId, position },
  inventory: { items, products },
  progression: {
    knownCustomers,
    hiredBrokers,
    ownedProperties,
    ownedVehicles,
    completedQuestIds,
    completedStepIds,
    completedSignalIds
  },
  orders,
  telemetry,
  systems
}
```

Stable content references are stored as string IDs. Runtime collections that may be `Set` instances in app state are saved as plain arrays, so JSON remains portable and easy to diff.

## Migration Notes

Version `0` covers unversioned browser state snapshots. The migrator accepts the current web game field names such as `cash`, `account`, `wanted`, `rank`, `inventory`, `knownCustomers`, `hiredBrokers`, `orders`, and `telemetry`, then places them into the versioned schema.

New migrations should preserve unknown IDs and should only coerce collection containers, not rewrite stable ID values.
