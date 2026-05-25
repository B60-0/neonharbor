# Neon Harbor 3D Web Game

This is the first-person browser prototype. It uses Three.js in the browser, loads the repository JSON registries, and adds local browser-game asset packs for NPCs, vehicles, buildings, props, audio cue metadata, and UI systems.

Run from the repository root:

```powershell
node web/server.mjs 4174
```

Open:

```text
http://127.0.0.1:4174/web/game/index.html
```

Controls:

- Click `Enter Rust Quay` to lock pointer.
- `WASD` move or drive.
- Mouse looks around.
- `Shift` sprint on foot.
- `E` interact.
- `F` exit a vehicle.
- `P` opens the phone.
- `M` opens the map tab.
- Backtick opens the debug console.

Current slice:

- Full-screen first-person 3D city.
- District blocks generated from building definitions.
- NPCs generated from the NPC asset pack.
- Moving/driveable cars generated from the vehicle pack.
- Props, safehouse production interaction, customer sales, minimap, phone UI, telemetry, save/load, and required `nh_*` debug commands.

This remains fictional Neon Harbor content only. It does not include real recipes, real chemistry, or actionable contraband instructions.

Verification:

```powershell
npm.cmd test --prefix web
npm.cmd run test:browser --prefix web
```
