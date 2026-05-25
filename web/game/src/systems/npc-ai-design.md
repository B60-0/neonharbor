# NPC AI Design Helpers

This module provides dependency-free deterministic helpers for browser NPC prototypes. It does not import data or register itself with app code; callers pass plain NPC definition objects and receive frozen, reproducible results.

## Exports

- `NPC_RELATIONSHIP_DELTAS`: default action-to-trust changes for simple interaction outcomes.
- `NPC_WANDER_DEFAULTS`: default radius, minimum radius, and grid snap size for wander target generation.
- `lookupNpcSchedule(npc, time, dayType)`: returns the current and next schedule entries for an NPC. `time` accepts `HH:MM` or minutes since midnight. `dayType` is `weekday` or `weekend`.
- `selectNpcBark(npc, seedContext)`: selects one `dialogueBarks` entry deterministically from NPC ID, district ID, seed context, and bark count.
- `relationshipDelta(npc, interaction, currentTrust)`: calculates a small trust change from an action, optional topic, NPC preferences, and temperament.
- `generateWanderTarget(origin, seed, options)`: returns a deterministic `{ x, y, z }` target around an origin, with optional radius, minimum radius, grid size, and bounds.

## Expected NPC Shape

The helpers are tuned for `web/game/assets/npcs/npc-definitions.json`:

- `id`: stable NPC ID.
- `districtId`: stable district ID used as part of bark seeding.
- `schedule.weekday` and `schedule.weekend`: arrays of `{ time, location, activity }`.
- `relationship.initialTrust`, `relationship.temperament`, `relationship.likes`, and `relationship.dislikes`.
- `dialogueBarks`: short ambient bark strings.

Missing fields are handled defensively with empty schedules, empty barks, neutral relationship deltas, and zero-valued positions.

## Determinism

All random-looking choices use a stable FNV-style integer hash. The same inputs always produce the same schedule lookup, bark choice, relationship result, or wander target. No global state, timers, `Math.random`, storage, or browser APIs are used.

## Wander Options

`generateWanderTarget(origin, seed, options)` accepts:

- `radius`: maximum distance from the origin. Defaults to `6`.
- `minimumRadius` or `minRadius`: minimum distance from the origin. Defaults to `1.5`.
- `gridSize`: snap size for stable navigation points. Defaults to `0.25`; set to `0` to disable snapping.
- `bounds`: optional `{ minX, maxX, minY, maxY, minZ, maxZ }` clamp.

The returned `angle` and `distance` are included for debugging and tests; movement code can ignore them and use only the coordinates.
