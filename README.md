# Neon Harbor

Neon Harbor is pivoting into a browser-playable management sim set in an original neon port city. The existing C# systems remain useful design/reference code, while the runnable client now starts under `web/`. The project uses fictional Neon Goods, fictional additives, original characters, and original worldbuilding.

Important safety boundary: do not add real-world drug recipes, real chemistry, or actionable contraband instructions. Product, additive, and effect data must remain fictional and game-system oriented.

## Repository Layout

```text
NeonHarbor/
  AGENTS.md
  PRD.md
  README.md
  data/                    Data-driven content stubs with stable IDs.
  docs/                    Architecture and data schema notes.
  src/
    NeonHarbor.Core/       Shared contracts, registries, saves, validation.
    NeonHarbor.Gameplay/   Gameplay systems built on Core contracts.
    NeonHarbor.World/      World, districts, simulation, spawning.
    NeonHarbor.UI/         UI and phone/app surfaces.
  tests/
    NeonHarbor.Tests/      Minimal deterministic C# test harness.
  web/                     Browser-playable prototype and SVG asset packs.
  unity/
    Assets/NeonHarbor/     Legacy Unity placeholder folder.
```

## Current Status

This is an early prototype. The web app has a playable management slice; the C# projects remain incomplete systems scaffolding.

## Web App

Run from the repository root:

```powershell
node web/server.mjs
```

Open the first-person 3D prototype at `http://127.0.0.1:4173/web/game/index.html`.

The root web entry `http://127.0.0.1:4173/web/index.html` redirects to the 3D game.

If port `4173` is busy, pass another port, for example `node web/server.mjs 4174`.

Run the web smoke test:

```powershell
node web/tests/smoke.mjs
```

Run the browser/WebGL smoke test:

```powershell
npm.cmd run test:browser --prefix web
```

## Test Harness

When a .NET SDK is installed, run:

```powershell
dotnet run --project tests/NeonHarbor.Tests/NeonHarbor.Tests.csproj
```

The initial tests load a tiny registry fixture and reject duplicate stable IDs.

The newer deterministic gameplay harness, including QA/debug scenarios, runs with:

```powershell
dotnet run --project src/NeonHarbor.Tests/NeonHarbor.Tests.csproj
```

See `docs/QA_DEBUG.md` for the `nh_*` command router, telemetry counters, and deterministic scenario list.

## Agent Rules

Read `AGENTS.md` and `PRD.md` before changing files. Preserve save compatibility, use stable IDs, keep work data-driven, and add tests or deterministic debug harnesses for every new system.
