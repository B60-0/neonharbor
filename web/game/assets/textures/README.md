# Neon Harbor Material Palettes

This folder contains fictional procedural material definitions for low-poly browser rendering. The data is an asset drop only and is not wired into app code.

## Files

- `material-palettes.json` - Renderer-friendly material palette entries for streets, interiors, vehicles, props, signage, weather effects, and harbor surfaces.

## Data Shape

Each material entry includes:

- `id`: Stable material id for procedural meshes and kit pieces.
- `displayName`: Human-readable material name for tooling.
- `baseColor`: Hex color used as the primary albedo color.
- `roughness`: Scalar from `0` to `1` for lighting response.
- `metalness`: Scalar from `0` to `1` for metallic response.
- `emissiveColor`: Optional hex glow color for neon or light-catching surfaces.
- `tags`: Semantic tags for filtering by surface type, district kit, weather state, or renderer behavior.

The palette favors simple PBR-style properties that can be applied directly to low-poly geometry or used as seeds for subtle procedural variation.
