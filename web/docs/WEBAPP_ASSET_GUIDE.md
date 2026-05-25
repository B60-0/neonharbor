# Neon Harbor Web App Asset Guide

This guide defines a practical asset plan for the browser-game version of Neon Harbor. It is aimed at small, reviewable asset drops that can be wired into a web app without carrying Unity-specific assumptions forward.

## Goals

- Keep assets easy to find, replace, cache, and review.
- Favor browser-native formats and predictable naming.
- Support responsive UI, high-DPI screens, keyboard users, and readable contrast.
- Keep all illicit or dangerous subject matter fictional, abstract, and non-instructional.

## Proposed Folder Layout

Use `web/assets` as the browser asset root. Keep source/editable files separate from optimized runtime files when both exist.

```text
web/
  assets/
    icons/
      ui/
      map/
      status/
    sprites/
      characters/
      vehicles/
      props/
      effects/
    tiles/
      districts/
      interiors/
      overlays/
    images/
      backgrounds/
      portraits/
      loading/
    audio/
      music/
      sfx/
      ui/
      ambience/
    fonts/
    source/
      vector/
      raster/
      audio/
```

Recommended use by folder:

- `icons/`: SVG-first symbols for buttons, apps, map markers, inventory categories, status effects, and alerts.
- `sprites/`: Character, vehicle, prop, and effect art intended for gameplay placement or animation.
- `tiles/`: Map and environment tiles, including district ground, building shells, interiors, roads, docks, and lighting overlays.
- `images/`: Larger raster art such as loading screens, portraits, tutorial panels, and non-tiled backdrops.
- `audio/`: Compressed runtime audio split by usage so mute sliders and preloading can be managed cleanly.
- `fonts/`: Licensed web font files only. Include license metadata beside third-party fonts.
- `source/`: Editable originals such as layered art, unoptimized SVGs, and audio project exports. Do not ship directly unless intentionally referenced.

## Naming Conventions

Use lowercase kebab-case names that describe category, subject, state, and variant.

```text
<category>-<subject>-<state>-<variant>.<ext>
```

Examples:

- `icon-map-dead-drop-available.svg`
- `icon-ui-phone-messages.svg`
- `sprite-vehicle-scooter-idle-01.webp`
- `sprite-character-runner-walk-east-02.webp`
- `tile-district-dock-road-wet-01.webp`
- `portrait-broker-marina-neutral.webp`
- `sfx-ui-confirm-01.ogg`

Guidelines:

- Use stable semantic names rather than temporary task names.
- Add numeric variants with two digits: `01`, `02`, `03`.
- Include direction for directional sprites: `north`, `east`, `south`, `west`, or `iso-ne`, `iso-se`, `iso-sw`, `iso-nw`.
- Include state when gameplay needs it: `locked`, `available`, `active`, `disabled`, `alert`, `success`.
- Avoid spaces, uppercase letters, dates, artist initials, and local machine references in filenames.
- Do not reuse a filename for visually different content. Add a new variant instead.

## SVG vs Raster Guidance

Use SVG for:

- UI icons, app icons, map markers, badges, and simple symbols.
- Shape-based art that must recolor with CSS or remain crisp at any scale.
- Monochrome or limited-color status glyphs.

Keep SVGs production-safe:

- Prefer inline-safe SVG without scripts, external references, embedded fonts, or remote images.
- Use `currentColor` for one-color UI glyphs when the app should control color.
- Keep view boxes consistent by category, such as `24x24` for UI icons and `32x32` for map markers.
- Optimize SVGs, but preserve meaningful `title` or accessible labeling at the component layer.

Use raster formats for:

- Painted environments, portraits, textures, complex lighting, sprites, and animation frames.
- Assets with grain, glow, fog, rain, reflections, or detailed material surfaces.

Recommended browser formats:

- `webp` for most runtime sprites, portraits, tiles, and backgrounds.
- `png` when alpha quality must be lossless or tooling support requires it.
- `jpg` only for large opaque background images where compression artifacts are acceptable.
- `avif` can be added later for large static images if build tooling supports fallbacks.

Raster sizing:

- Author at 2x the intended CSS display size for high-DPI screens.
- Keep gameplay sprite sheets power-of-two only if the renderer benefits from it.
- Split very large backgrounds into tiles or layered bands when they need parallax or partial loading.
- Avoid baking text into raster art unless it is decorative and duplicated in accessible UI text.

## Accessibility and Contrast

Assets should remain legible across dark streets, neon UI, rain effects, and small mobile viewports.

- Icon silhouettes must be recognizable at `16px`, `20px`, and `24px`.
- Important UI icons need a minimum 3:1 contrast ratio against their button or panel background.
- Text-bearing art must meet 4.5:1 contrast for normal text or 3:1 for large text.
- Do not communicate gameplay state by color alone. Pair color with shape, icon, label, animation, or placement.
- Provide alt text or accessible labels at the component layer for meaningful images and controls.
- Decorative background art should be hidden from assistive technology.
- Avoid rapid flashing, high-frequency strobe effects, and strong full-screen flicker.
- Keep hit-target artwork aligned to at least `44x44px` interactive controls on touch layouts.

## Palette and Readability Notes

Neon Harbor can use saturated signs, wet pavement reflections, and nightlife color, but core UI should remain readable and restrained.

- Reserve intense neon colors for affordances, alerts, selection, and district identity.
- Back UI panels with neutral dark or light surfaces before placing text over detailed art.
- Test key assets in grayscale to ensure value contrast still carries meaning.
- Keep warning, success, police, customer, supplier, rival, and objective colors distinct.
- Avoid making every asset blue-purple. Use warm signage, pale utility light, green finance cues, red alert accents, and neutral industrial materials to keep scenes readable.

## Safe Fictional Content Boundary

Neon Harbor may depict fictional criminal pressure, contraband economy systems, police attention, rival factions, and risky choices as game abstractions. Assets should support tone and mechanics without becoming real-world instructional material.

Allowed:

- Fictional brand marks, abstract packages, stylized icons, coded map symbols, invented district signage, and non-realistic inventory silhouettes.
- Non-graphic consequences, warning symbols, heat meters, search zones, confiscation markers, and fictional enforcement UI.
- Implied contraband represented through generic parcels, crates, containers, labels, colors, or abstract category icons.

Avoid:

- Real-world drug preparation, use, dosage, packaging instructions, or paraphernalia diagrams.
- Real logos, gangs, agencies, product marks, or location identifiers that imply endorsement or direct real-world mapping.
- Graphic injury detail, realistic weapon operation diagrams, exploit instructions, credential theft imagery, or actionable evasion guidance.
- Any asset that turns a fictional system into a practical real-world how-to.

When in doubt, push assets toward stylized symbols, fictional brands, generic silhouettes, and UI abstraction.

## Asset Pack Backlog

Create these packs in small batches so each can be reviewed and integrated independently.

1. UI Core Icon Pack
   - Phone apps, inventory categories, wallet, map, messages, settings, alerts, confirm/cancel, locked/unlocked, and time controls.

2. Map Marker Pack
   - Districts, properties, suppliers, brokers, customers, dead drops, checkpoints, safe interiors, objectives, search zones, and rival activity.

3. District Tile Starter Pack
   - Dock roads, alleys, storefront edges, industrial floors, apartment interiors, wet pavement overlays, and simple lighting masks.

4. Character Silhouette Pack
   - Player, customer, broker, supplier, rival lookout, employee, and non-lethal police silhouettes with idle and walk states.

5. Vehicle and Prop Pack
   - Scooter, compact car, delivery van, crates, lockers, counters, vending machines, doors, stash containers, and signage.

6. Feedback and Status Pack
   - Heat, trust, suspicion, quality tiers, delivery success, failed sale, confiscated items, cooldown, active order, and weekly reset cues.

7. Audio Placeholder Pack
   - UI blips, phone notification, map open, sale complete, alert pulse, rain loop, distant traffic loop, interior room tone, and short transition sting.

8. Portrait and Contact Pack
   - Stylized contact portraits for early brokers, suppliers, employees, and tutorial contacts, each with neutral and concerned expressions.

## Review Checklist

Before merging an asset pack:

- Files live under the expected `web/assets` folder.
- Names are lowercase kebab-case and include state or variant where needed.
- SVGs contain no scripts, remote references, embedded raster payloads, or hidden metadata.
- Raster files are sized for intended display and compressed for web delivery.
- Meaningful visuals have planned alt text or accessible labels in UI.
- Color is not the only state indicator.
- Fictional content stays abstract and non-instructional.
- Source files are included only when useful and kept out of runtime paths.
