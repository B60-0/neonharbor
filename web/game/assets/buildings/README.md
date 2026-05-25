# Neon Harbor Building Definitions

This folder contains fictional low-poly building archetype metadata for the browser game asset pipeline. The data is intentionally self-contained and is not wired into app code by this asset drop.

## Files

- `building-definitions.json` - Stable building archetypes grouped by existing Neon Harbor district ids.

## Data Shape

Each building entry includes:

- `id`: Stable kebab/snake-style asset id for references.
- `displayName`: In-world fictional name.
- `districtId`: Existing district id from the content data.
- `footprint`: Width and depth in grid cells.
- `height`: Approximate height in meters.
- `facadeColors`: Hex palette for low-poly facade materials.
- `signage`: Fictional sign style, text, and colors.
- `interactableType`: Gameplay-facing interaction category for future wiring.

The definitions avoid real brands and practical real-world instructional details. Signage text is short so it can be rendered as simple low-poly decals or replaced with iconography later.
