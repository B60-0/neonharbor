# Vehicle Physics Design Helpers

`vehicle-physics-design.js` exports pure arcade vehicle helpers for the browser game prototype. The module has no Three.js dependency and does not read input devices, mutate scene objects, or attach itself to the app loop.

## Exports

- `DEFAULT_VEHICLE_TUNING`: frozen baseline tuning for a light arcade vehicle.
- `updateVehicleState(state, input, dt, tuning)`: returns the next frozen vehicle state for a single simulation step.
- `clampSpeed(speed, tuning)`: clamps scalar speed between reverse and forward limits.
- `steeringResponse(currentSteering, targetInput, dt, tuning)`: eases steering toward input and recenters when input is released.

## State Shape

`updateVehicleState` accepts plain data:

```js
const state = {
  position: { x: 0, z: 0 },
  heading: 0,
  speed: 0,
  steering: 0
};
```

The returned state has the same fields. `heading` is radians on a top-down X/Z plane. Position integration uses `Math.sin(heading)` for X and `Math.cos(heading)` for Z so a heading of `0` moves forward along positive Z.

## Input Shape

```js
const input = {
  throttle: 1,
  brake: 0,
  steer: -0.25,
  handbrake: false
};
```

Input values are normalized to `-1..1` for throttle and steer, `0..1` for brake, and boolean for handbrake. `accelerate`, `brakeReverse`, and `steering` are also accepted as alias fields for integration with existing control labels.

## Tuning

Tuning values are optional; missing or invalid values fall back to `DEFAULT_VEHICLE_TUNING`.

- Speed: `maxForwardSpeed`, `maxReverseSpeed`
- Longitudinal control: `acceleration`, `brakeDeceleration`, `reverseAcceleration`, `coastDeceleration`
- Turning feel: `grip`, `steeringRate`, `steeringReturnRate`, `steeringSpeedFalloff`, `turnRate`
- Slide control: `handbrakeDrag`, `handbrakeSteeringMultiplier`

These helpers are intentionally renderer-agnostic. A Three.js, canvas, or server simulation caller can map the returned `position`, `heading`, `speed`, and `steering` onto its own runtime objects.
