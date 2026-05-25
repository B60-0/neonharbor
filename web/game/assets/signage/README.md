# Neon Harbor Signage Definitions

This folder contains fictional neon sign metadata for the browser game asset pipeline. The data is intentionally self-contained and is not wired into app code by this asset drop.

## Files

- `signage-definitions.json` - Stable neon sign definitions grouped by existing Neon Harbor district ids.

## Data Shape

Each sign entry includes:

- `id`: Stable sign id for references.
- `text`: Short fictional in-world sign copy.
- `districtId`: Existing district id from the content data.
- `colors`: Hex palette for neon tubes, backing panels, and supporting materials.
- `dimensions`: Approximate width, height, and depth in meters.
- `placementTags`: Semantic tags for district placement, mounting style, and lighting behavior.

The definitions avoid real brands and practical real-world instructional detail. Sign text is short enough to render as low-poly lettering, emissive decals, or simplified icon panels later.
