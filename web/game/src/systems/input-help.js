export const INPUT_ACTION_GROUPS = Object.freeze([
  {
    id: "movement",
    label: "Movement",
    actions: ["move.forward", "move.backward", "move.left", "move.right", "move.sprint", "move.crouch", "move.jump"]
  },
  {
    id: "camera",
    label: "Camera",
    actions: ["look", "look.recenter"]
  },
  {
    id: "interaction",
    label: "Interaction",
    actions: ["interact.primary", "interact.secondary", "interact.cancel", "hotbar.next", "hotbar.previous"]
  },
  {
    id: "interface",
    label: "Interface",
    actions: ["ui.phone", "ui.inventory", "ui.map", "ui.pause"]
  },
  {
    id: "vehicle",
    label: "Vehicle",
    actions: ["vehicle.enterExit", "vehicle.accelerate", "vehicle.brakeReverse", "vehicle.steer", "vehicle.handbrake"]
  }
]);

export const INPUT_ACTION_LABELS = Object.freeze({
  "move.forward": "Move Forward",
  "move.backward": "Move Back",
  "move.left": "Move Left",
  "move.right": "Move Right",
  "move.sprint": "Sprint",
  "move.crouch": "Crouch",
  "move.jump": "Jump",
  look: "Look",
  "look.recenter": "Recenter Camera",
  "interact.primary": "Interact",
  "interact.secondary": "Use / Aim",
  "interact.cancel": "Cancel",
  "hotbar.next": "Next Slot",
  "hotbar.previous": "Previous Slot",
  "ui.phone": "Phone",
  "ui.inventory": "Inventory",
  "ui.map": "Map",
  "ui.pause": "Pause",
  "vehicle.enterExit": "Enter / Exit Vehicle",
  "vehicle.accelerate": "Accelerate",
  "vehicle.brakeReverse": "Brake / Reverse",
  "vehicle.steer": "Steer",
  "vehicle.handbrake": "Handbrake"
});

export const INPUT_DEVICE_LABELS = Object.freeze({
  keyboardMouse: "Keyboard / Mouse",
  gamepad: "Gamepad"
});

export const KEYBOARD_MOUSE_BINDINGS = Object.freeze({
  "move.forward": Object.freeze(["W"]),
  "move.backward": Object.freeze(["S"]),
  "move.left": Object.freeze(["A"]),
  "move.right": Object.freeze(["D"]),
  "move.sprint": Object.freeze(["Shift"]),
  "move.crouch": Object.freeze(["Ctrl", "C"]),
  "move.jump": Object.freeze(["Space"]),
  look: Object.freeze(["Mouse"]),
  "look.recenter": Object.freeze(["Middle Mouse"]),
  "interact.primary": Object.freeze(["E", "Left Mouse"]),
  "interact.secondary": Object.freeze(["Right Mouse"]),
  "interact.cancel": Object.freeze(["Esc"]),
  "hotbar.next": Object.freeze(["Mouse Wheel Down"]),
  "hotbar.previous": Object.freeze(["Mouse Wheel Up"]),
  "ui.phone": Object.freeze(["Tab"]),
  "ui.inventory": Object.freeze(["I"]),
  "ui.map": Object.freeze(["M"]),
  "ui.pause": Object.freeze(["Esc"]),
  "vehicle.enterExit": Object.freeze(["F"]),
  "vehicle.accelerate": Object.freeze(["W"]),
  "vehicle.brakeReverse": Object.freeze(["S"]),
  "vehicle.steer": Object.freeze(["A / D"]),
  "vehicle.handbrake": Object.freeze(["Space"])
});

export const GAMEPAD_BINDINGS = Object.freeze({
  "move.forward": Object.freeze(["Left Stick Up"]),
  "move.backward": Object.freeze(["Left Stick Down"]),
  "move.left": Object.freeze(["Left Stick Left"]),
  "move.right": Object.freeze(["Left Stick Right"]),
  "move.sprint": Object.freeze(["Left Stick Press"]),
  "move.crouch": Object.freeze(["B / Circle"]),
  "move.jump": Object.freeze(["A / Cross"]),
  look: Object.freeze(["Right Stick"]),
  "look.recenter": Object.freeze(["Right Stick Press"]),
  "interact.primary": Object.freeze(["X / Square"]),
  "interact.secondary": Object.freeze(["Left Trigger"]),
  "interact.cancel": Object.freeze(["B / Circle"]),
  "hotbar.next": Object.freeze(["Right Bumper"]),
  "hotbar.previous": Object.freeze(["Left Bumper"]),
  "ui.phone": Object.freeze(["View / Select"]),
  "ui.inventory": Object.freeze(["D-Pad Up"]),
  "ui.map": Object.freeze(["D-Pad Right"]),
  "ui.pause": Object.freeze(["Menu / Start"]),
  "vehicle.enterExit": Object.freeze(["Y / Triangle"]),
  "vehicle.accelerate": Object.freeze(["Right Trigger"]),
  "vehicle.brakeReverse": Object.freeze(["Left Trigger"]),
  "vehicle.steer": Object.freeze(["Left Stick"]),
  "vehicle.handbrake": Object.freeze(["A / Cross"])
});

export const INPUT_BINDINGS_BY_DEVICE = Object.freeze({
  keyboardMouse: KEYBOARD_MOUSE_BINDINGS,
  gamepad: GAMEPAD_BINDINGS
});

export function getInputActionLabel(actionId) {
  return INPUT_ACTION_LABELS[actionId] || actionId;
}

export function getInputBindings(actionId, deviceId = "keyboardMouse") {
  const deviceBindings = INPUT_BINDINGS_BY_DEVICE[deviceId] || INPUT_BINDINGS_BY_DEVICE.keyboardMouse;
  return deviceBindings[actionId] || Object.freeze([]);
}

export function getInputHelpRows(deviceId = "keyboardMouse") {
  return INPUT_ACTION_GROUPS.map((group) => Object.freeze({
    id: group.id,
    label: group.label,
    actions: Object.freeze(group.actions.map((actionId) => Object.freeze({
      id: actionId,
      label: getInputActionLabel(actionId),
      bindings: getInputBindings(actionId, deviceId)
    })))
  }));
}

