# Neon Harbor Prop Definitions

This folder contains fictional low-poly prop metadata for the browser game asset pipeline. The data is intentionally self-contained and is not wired into app code by this asset drop.

## Files

- `prop-definitions.json` - Street furniture, utility props, safehouse furniture, loading props, and station dressing definitions.

## Data Shape

Each prop entry includes:

- `id`: Stable prop id for references.
- `displayName`: In-world fictional prop name.
- `category`: Broad prop family for filtering and kit assembly.
- `dimensions`: Approximate width, depth, and height in meters.
- `colors`: Hex palette for low-poly material assignment.
- `placementTags`: Semantic tags for district, room, and placement rules.
- `interactableHints`: Non-binding gameplay hooks for future interaction wiring.

The definitions avoid real brands and avoid practical real-world instructional detail. Interactable hints describe intended game affordances only; app code can map or ignore them later.
