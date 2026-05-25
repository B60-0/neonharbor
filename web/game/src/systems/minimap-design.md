# Minimap Design Helpers

This module provides dependency-free helpers for projecting world positions onto a north-up minimap, keeping off-map markers inside the minimap edge, and resolving stable marker styles.

## Exports

- `DEFAULT_MINIMAP_CONFIG`: frozen defaults for minimap size, edge padding, and prototype world bounds.
- `MINIMAP_MARKER_STYLES`: frozen style tokens keyed by marker kind.
- `projectWorldToMinimap(worldPosition, config)`: maps a world position to minimap coordinates. It reads `x` plus `z`, with `y` as a fallback for 2D callers, and returns `x`, `y`, normalized coordinates, and `isInside`.
- `clampMarkerToMinimap(point, config)`: clamps projected coordinates inside the minimap padding and returns `x`, `y`, and `isClamped`.
- `getMinimapMarkerStyle(markerKind)`: returns a frozen copy of the style for a marker kind, falling back to `default`.

## Coordinate Model

The minimap is north-up and rectangular. World `x` projects left-to-right, while world `z` projects top-to-bottom. Bounds are supplied as `minX`, `maxX`, `minZ`, and `maxZ`; callers can pass a district-specific config without changing the helper behavior.

Projection does not clamp. This keeps the raw projected point useful for deciding whether to show a normal marker, an edge marker, or an off-screen direction indicator. Use `clampMarkerToMinimap` as a second step when a marker should remain visible at the minimap edge.

## Marker Styles

Marker styles are presentation tokens only. They avoid DOM, canvas, and asset dependencies so the same data can drive HTML, canvas, or test previews. Unknown marker kinds resolve to the neutral `default` style.
