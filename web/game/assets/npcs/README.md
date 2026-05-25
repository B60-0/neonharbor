# NPC Definitions

`npc-definitions.json` is a data-only pack for first-person 3D NPC spawning, scheduling, relationship, portrait, outfit, and ambient dialogue systems. It contains original Neon Harbor characters and avoids real-world contraband details.

## Top-Level Fields

- `schemaVersion`: Integer version for future data migrations.
- `npcs`: Array of NPC definition objects.

## NPC Fields

- `id`: Stable lowercase kebab-case identifier. Save files, quests, schedules, and dialogue references should use this instead of `displayName`.
- `displayName`: Player-facing name for UI, subtitles, interaction prompts, or contact lists.
- `role`: Short in-world occupation or social role.
- `districtId`: Stable district identifier where the NPC primarily appears.
- `schedule`: Object grouped by day type. Each day type contains ordered entries with:
  - `time`: Local in-game time in 24-hour `HH:MM` format.
  - `location`: Stable location or waypoint identifier.
  - `activity`: Short non-instructional activity label for ambient behavior.
- `relationship`: Starting social tuning for contact, trust, and bark selection:
  - `initialTrust`: Integer baseline from 0 to 100.
  - `temperament`: Short behavior descriptor.
  - `likes`: Preference tags that can drive affinity gains.
  - `dislikes`: Preference tags that can drive affinity losses.
- `portraitSeed`: Stable seed string for deterministic portrait generation or lookup.
- `outfit`: Hex colors for procedural clothing or material assignment:
  - `primaryColor`: Main clothing color.
  - `secondaryColor`: Supporting clothing color.
  - `accentColor`: Small highlight color.
- `dialogueBarks`: Short ambient lines for proximity, idle, or interaction flavor.

## Authoring Notes

- Keep IDs stable after release. Add a new NPC instead of renaming an existing ID.
- Keep schedules abstract and location-based so app code can map entries onto 3D waypoints later.
- Dialogue should reveal personality and district flavor without giving real-world harmful or instructional details.
- Outfit colors should have readable contrast in rainy, neon-lit streets.
