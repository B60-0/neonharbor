# Input Help

`input-help.js` exports dependency-free data for rendering controls help in the browser game. It does not listen for input, remap keys, persist settings, or wire itself into app UI.

## Exports

- `INPUT_ACTION_GROUPS`: ordered groups for controls help sections.
- `INPUT_ACTION_LABELS`: UI labels keyed by stable action ID.
- `INPUT_DEVICE_LABELS`: display labels for supported control devices.
- `KEYBOARD_MOUSE_BINDINGS`: default keyboard and mouse labels by action ID.
- `GAMEPAD_BINDINGS`: default gamepad labels by action ID.
- `INPUT_BINDINGS_BY_DEVICE`: binding maps keyed by `keyboardMouse` and `gamepad`.
- `getInputActionLabel(actionId)`: returns a display label or the action ID as a fallback.
- `getInputBindings(actionId, deviceId)`: returns default bindings for one action and device.
- `getInputHelpRows(deviceId)`: returns grouped rows with action IDs, labels, and bindings.

## Action IDs

Action IDs are stable strings grouped by gameplay area:

- Movement: `move.forward`, `move.backward`, `move.left`, `move.right`, `move.sprint`, `move.crouch`, `move.jump`
- Camera: `look`, `look.recenter`
- Interaction: `interact.primary`, `interact.secondary`, `interact.cancel`, `hotbar.next`, `hotbar.previous`
- Interface: `ui.phone`, `ui.inventory`, `ui.map`, `ui.pause`
- Vehicle: `vehicle.enterExit`, `vehicle.accelerate`, `vehicle.brakeReverse`, `vehicle.steer`, `vehicle.handbrake`

## Usage

```js
import { getInputHelpRows, INPUT_DEVICE_LABELS } from "./systems/input-help.js";

const deviceId = "keyboardMouse";
const title = INPUT_DEVICE_LABELS[deviceId];
const rows = getInputHelpRows(deviceId);
```

The returned rows are grouped for direct rendering in a controls screen, pause menu, onboarding prompt, or gamepad overlay. Game-specific input systems can keep their own binding logic and use this module only as presentation data.
