# Audio Cue Metadata

This folder contains placeholder sound design metadata for the first-person browser game. It intentionally includes no audio binaries.

## Files

- `audio-cues.json` lists planned browser audio cues with stable IDs, gameplay categories, implementation notes, suggested synth approaches, mix volume, and tags.

## Cue Fields

- `id`: Stable snake-case cue identifier for future code references.
- `category`: Gameplay or presentation group, such as `footsteps`, `car`, `UI`, `sale`, `police`, `rain`, `phone`, `NPC`, `station`, or `rival`.
- `description`: Short design intent for when the cue should play.
- `suggestedSynth`: Placeholder synthesis direction for later Web Audio, Tone.js, or recorded asset work.
- `volume`: Suggested normalized mix level from `0.0` to `1.0`.
- `tags`: Searchable labels for asset tooling and implementation planning.

Future audio work can replace these placeholders with generated or recorded files while preserving cue IDs for app integration.
