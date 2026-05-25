# Neon Harbor 3D Web Game Roadmap

This roadmap turns the current first-person Three.js prototype into a complete browser-playable Neon Harbor game while preserving the repository's data-driven contracts, stable IDs, and fictional safety posture.

## Current Baseline

- Browser prototype in `web/game` with first-person movement, pointer lock, simple driving, city blocks, NPC customers, interactables, phone tabs, minimap, debug console, telemetry counters, and localStorage save/load.
- Content loads from shared `data/*.json` registries, but runtime state is still mostly in one client object.
- The full C# systems and docs define the intended contracts for saves, inventory, economy, police, rivals, vehicles, stations, businesses, co-op prep, and deterministic tests.

## Milestones

### 1. Stabilize The Prototype

- Split `main.js` into small modules for renderer/world, player, interaction, UI, content loading, debug commands, and state.
- Add a web game state schema with `schemaVersion`, stable IDs, and explicit save sections.
- Keep the current Rust Quay loop playable while replacing ad hoc state mutations with named system calls.
- Gate completion on `node web/tests/smoke.mjs`, manual pointer-lock sanity checks, save/load round trip, and no console errors.

### 2. MVP Vertical Slice

- Implement the MVP loop: start new save, acquire inputs, produce fictional goods, mix, package, sell to customer, earn cash, deposit, buy upgrade/property, save, reload, and continue.
- Add in-world station interactions for safehouse production, packaging, storage, ATM/bank, supplier pickup, customer handoff, and basic broker actions.
- Promote phone tabs into usable Orders, Inventory, Map, Products, Ledger, Vehicles, Debug, and Settings views.
- Keep all product/additive/effect content fictional and abstract.

### 3. Living District

- Replace placeholder city generation with authored district zones, navigable streets, safehouses, businesses, customer hangouts, suppliers, brokers, checkpoints, dead drops, and vehicle spawn points.
- Add day/time progression, weather transitions, customer schedules, traffic placeholders, and district unlocks.
- Add police suspicion/search states and rival events as systemic pressure, not graphic escalation.

### 4. Progression And Automation

- Add rank progression, unlock grants, customer budget scaling, property upgrades, employees, broker selling, business fronts, laundering timers, vehicle ownership/cargo, and station queues.
- Add tutorial quests that teach movement, phone, supplies, production, packaging, customer unlock, first sale, deposit, and first property.
- Ensure every long-running timer persists and resumes deterministically after save/load.

### 5. Full Game Expansion

- Expand to all target districts with unique identities, customer segments, suppliers, rivals, safehouses, businesses, vehicles, and environmental set pieces.
- Add late-game logistics planning, automation bottlenecks, rival district influence, higher-rank unlocks, achievement hooks, and optional host-authoritative co-op once single-player state is stable.
- Build content tooling for validating registries, missing assets, save references, and balance ranges.

### 6. Polish, Accessibility, And Release Hardening

- Add settings for sensitivity, FOV, graphics quality, audio levels, keybind hints, reduced motion, subtitles/text scale, color-safe UI, and save slot management.
- Improve onboarding, failure messaging, loading/error states, and recoverable save errors.
- Lock release criteria around performance budgets, browser compatibility, smoke tests, save migration tests, accessibility pass, and safety review.

## Core Systems To Build

- **State and saves:** Versioned web save model, migration runner, backup-before-migration behavior, missing-content preservation, deterministic seeds, and multi-slot UI.
- **Content registry:** Shared loader for products, effects, additives, customers, districts, vehicles, suppliers, brokers, businesses, ranks, police, weather, rivals, markers, and tutorial quests.
- **Player and interaction:** Collision, crouch/jump if retained, hold interactions, range/priority rules, prompts, carried items, vehicle enter/exit, containers, doors, stations, NPCs, and hiding spots.
- **Inventory and economy:** Stack metadata, quality, package type, transfer rollback, hotbar, wallet/account balances, net worth, pricing, laundering abstraction, and transaction telemetry.
- **Production and products:** Data-driven recipes, station states, timers, inputs/outputs, mixing variants, packaging, product manager display, and fictional effect labels.
- **NPC demand:** Customer unlocks, relationships, order windows, budgets, demand generation, failed sale handling, broker stock requests, and scheduled repeatability.
- **World pressure:** Police suspicion, checkpoints, searches, non-lethal outcomes, rival events, district influence, weather visibility modifiers, and safe recovery points.
- **UI:** HUD, phone apps, minimap/world map, inventory, product manager, business ledger, broker board, tutorial tracker, debug console, settings, save slots, and error toasts.
- **Telemetry/debug:** Keep `nh_*` commands deterministic, add scenario runners for core loops, expose counters for sales, failed sales, orders, police, rivals, employees, stations, saves, and performance.

## Asset Needs

- Modular low-poly city kit: streets, docks, canals, alleys, interiors, safehouses, businesses, checkpoints, dead drops, signage, props, and weather decals.
- Character set: player hands, customers, suppliers, brokers, employees, police placeholders, rival silhouettes, and readable variations by district.
- Vehicle set: owned and ambient vehicles with simple LODs, thumbnails, cargo states, parking markers, and collision bounds.
- UI assets: consistent phone icons, map markers, product/package icons, status icons, save/settings controls, and feedback toasts.
- Audio later: rain, footsteps, vehicles, phone pings, station loops, UI cues, ambient districts, and restrained police/rival alerts.
- Every asset needs a manifest entry, stable ID where referenced by save/content, source/license note, size budget, and fallback placeholder.

## Testing Plan

- Keep `node web/tests/smoke.mjs` as the fast gate for boot, content load, smoke interactions, and console health.
- Add browser scenario tests for new game, tutorial, production, mix, package, sell, deposit, buy property, save, reload, vehicle use, and debug commands.
- Add save compatibility fixtures for each released `schemaVersion`, including missing content and migration backup behavior.
- Add deterministic system tests around orders, station timers, inventory transfers, broker sales, police/rival events, and time windows.
- Add visual/performance checks for empty canvas, HUD overlap, mobile/desktop layout, pointer lock recovery, minimap render, and asset load failures.
- Run manual QA on keyboard-only flows, pointer lock, settings, save slots, reload recovery, browser refresh, and long-session stability before milestone signoff.

## Performance Targets

- Baseline targets: 60 FPS on a typical desktop browser, 30 FPS on lower-end laptops, no long frame spikes during saves, data loads, or phone rendering.
- Use object pooling for NPCs, vehicles, rain, projectiles/effects if added, and transient UI toasts.
- Add LODs, frustum culling, instancing for repeated buildings/props, texture atlases, capped pixel ratio, and quality presets.
- Keep main-thread work bounded: incremental content loading, batched DOM updates, debounced save writes, and no per-frame JSON/string-heavy work.
- Track budgets for draw calls, triangles, texture memory, save size, localStorage/IndexedDB use, startup time, and scenario test duration.

## Save Compatibility Rules

- Save stable IDs and primitive state, never array indexes, DOM state, Three.js objects, or generated object references.
- Every major save section carries `schemaVersion`; migrations are additive by default and back up the previous save before overwriting.
- Missing content must stay recoverable as unresolved stable IDs so disabled or renamed content does not destroy player progress.
- Timers, order windows, weather, rivals, police, and demand generation must store deterministic seeds or resolved timestamps.
- New systems are incomplete until they have save/load coverage and documented migration expectations.

## Safety Boundaries

- Keep Neon Goods, additives, recipes, effects, suppliers, and logistics fictional, abstract, and game-system oriented.
- Do not add real-world recipes, chemistry, sourcing, trafficking procedures, evasion tactics, or actionable contraband instructions.
- Police, combat, health, and rival systems should use stylized non-graphic consequences and recovery loops.
- Avoid real brands, real places presented as operational guides, real person likenesses, private data, credentials, or local machine paths in source.
- Safety review is a release gate for any new content pack, quest text, debug command, supplier/broker flow, or tutorial step that could drift toward real-world instruction.

