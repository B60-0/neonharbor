# Neon Harbor Web

This folder contains the browser-playable prototype for Neon Harbor. It is a dependency-free static web app that reads the existing registry JSON from `data/`.

Run from the repository root:

```powershell
node web/server.mjs
```

Then open the first-person 3D prototype:

```text
http://127.0.0.1:4173/web/game/index.html
```

If that port is busy:

```powershell
node web/server.mjs 4174
```

Smoke test:

```powershell
node web/tests/smoke.mjs
```

Browser/WebGL smoke test:

```powershell
npm.cmd run test:browser --prefix web
```

The app includes a first-person 3D city, NPCs, drivable cars, minimap, phone UI, order generation, inventory operations, broker/supplier actions, cash laundering abstraction, telemetry, and a browser debug console with `nh_*` commands. Content remains fictional Neon Harbor worldbuilding and avoids real-world recipes, chemistry, or actionable contraband details.

The older dashboard code remains in `web/src/`, but `/web/index.html` now redirects to `/web/game/index.html`.
