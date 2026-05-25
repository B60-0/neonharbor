# Weather Design Helpers

This module provides dependency-free, deterministic weather profiles for Neon Harbor's browser prototype. Weather names are fictional and tuned for mood, readability, and simple gameplay modifiers.

## Exports

- `WEATHER_PROFILES`: frozen weather profile objects with stable IDs, fictional names, summaries, gameplay multipliers, and visual parameters.
- `chooseWeather(day, districtId)`: returns a deterministic profile for a game day and district ID. The same inputs always select the same profile.
- `weatherVisualParams(weatherId)`: returns a frozen copy of visual parameters for a profile ID, falling back to `glowclear` for unknown IDs.

## Profile Shape

Each profile includes:

- `id`: stable lowercase ID for saves, debug commands, or UI state.
- `name`: fictional display name.
- `summary`: short UI-friendly flavor text.
- `weight`: base selection weight.
- `districts`: optional district-specific weight bonuses keyed by content district ID, such as `rust_quay` or `glass_market`.
- `gameplay`: visibility, foot traffic, police visibility, and vehicle grip multipliers.
- `visual`: sky tint, fog tint and density, precipitation type and intensity, puddle gloss, neon bloom, and wind speed.

## Determinism

`chooseWeather` normalizes the day and district ID, hashes them with a stable FNV-style integer hash, and walks the weighted profile list. This keeps daily previews reproducible without storing random state or adding dependencies.
