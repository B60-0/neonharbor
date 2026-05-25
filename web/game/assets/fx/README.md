# Neon Harbor VFX Definitions

This folder contains fictional, deterministic visual-effect metadata for the browser game asset pipeline. The data is an asset drop only and is not wired into app code.

## Files

- `fx-definitions.json` - Compact effect definitions for neon sparks, rain splashes, sale feedback, police pulses, rival influence haze, vehicle trails, phone notifications, safehouse production feedback, and other world or UI cues.

## Data Shape

Each effect entry includes:

- `id`: Stable snake-case effect id for future code references.
- `displayName`: Human-readable tooling name.
- `category`: Broad effect family such as `neon`, `rain`, `sale`, `police`, `rival`, `vehicle`, `phone`, `safehouse`, `npc`, `ui`, `world`, `weather`, or `lighting`.
- `trigger`: Suggested fictional game event that could spawn the effect.
- `seed`: Stable integer seed for deterministic variation.
- `durationMs`: Intended effect lifetime in milliseconds.
- `emitter`: Spawn shape, rate, burst count, and spread angle.
- `particles`: Renderer-friendly particle sprite, count, size, speed, and gravity hints.
- `colors`: Hex palette for particle tinting.
- `blendMode`: Suggested browser render blend, usually `alpha`, `additive`, or `screen`.
- `light`: Optional transient point-light hint, or `null` when no light is needed.
- `tags`: Searchable labels for asset tooling and implementation planning.

The effects are intentionally abstract and non-actionable. Safehouse and sale feedback describe visual affordances only; they do not contain real chemistry, recipes, or contraband instructions.
