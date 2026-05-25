export const DEFAULT_VEHICLE_TUNING = Object.freeze({
  maxForwardSpeed: 26,
  maxReverseSpeed: 8,
  acceleration: 18,
  brakeDeceleration: 28,
  reverseAcceleration: 10,
  coastDeceleration: 7,
  grip: 1,
  steeringRate: 2.4,
  steeringReturnRate: 3.6,
  steeringSpeedFalloff: 0.55,
  turnRate: 2.8,
  handbrakeDrag: 18,
  handbrakeSteeringMultiplier: 1.35,
});

export function updateVehicleState(state = {}, input = {}, dt = 0, tuning = DEFAULT_VEHICLE_TUNING) {
  const settings = normalizeTuning(tuning);
  const deltaTime = Math.max(0, readNumber({ dt }, ["dt"], 0));
  const currentSpeed = readNumber(state, ["speed"], 0);
  const throttle = clamp(readAxis(input, ["throttle", "accelerate"], 0), -1, 1);
  const brake = clamp(readAxis(input, ["brake", "brakeReverse"], 0), 0, 1);
  const handbrake = Boolean(input?.handbrake);
  const steering = steeringResponse(state?.steering ?? 0, readAxis(input, ["steer", "steering"], 0), deltaTime, settings);
  const speed = nextSpeed(currentSpeed, throttle, brake, handbrake, deltaTime, settings);
  const heading = normalizeAngle(
    readNumber(state, ["heading", "yaw"], 0)
      + steering * turnScale(speed, handbrake, settings) * deltaTime,
  );
  const position = integratePosition(state?.position, heading, speed, deltaTime);

  return Object.freeze({
    position: Object.freeze(position),
    heading,
    speed,
    steering,
  });
}

export function clampSpeed(speed, tuning = DEFAULT_VEHICLE_TUNING) {
  const settings = normalizeTuning(tuning);
  return clamp(readNumber({ speed }, ["speed"], 0), -settings.maxReverseSpeed, settings.maxForwardSpeed);
}

export function steeringResponse(currentSteering = 0, targetInput = 0, dt = 0, tuning = DEFAULT_VEHICLE_TUNING) {
  const settings = normalizeTuning(tuning);
  const deltaTime = Math.max(0, readNumber({ dt }, ["dt"], 0));
  const current = clamp(readNumber({ currentSteering }, ["currentSteering"], 0), -1, 1);
  const target = clamp(readNumber({ targetInput }, ["targetInput"], 0), -1, 1);
  const rate = Math.abs(target) > 0 ? settings.steeringRate : settings.steeringReturnRate;

  return moveToward(current, target, rate * deltaTime);
}

function nextSpeed(speed, throttle, brake, handbrake, dt, tuning) {
  if (handbrake) {
    return clampSpeed(moveToward(speed, 0, tuning.handbrakeDrag * dt), tuning);
  }

  if (brake > 0) {
    if (speed > 0) {
      return clampSpeed(moveToward(speed, 0, tuning.brakeDeceleration * brake * dt), tuning);
    }

    return clampSpeed(speed - tuning.reverseAcceleration * brake * dt, tuning);
  }

  if (throttle > 0) {
    return clampSpeed(speed + tuning.acceleration * throttle * dt, tuning);
  }

  if (throttle < 0) {
    return clampSpeed(speed + tuning.reverseAcceleration * throttle * dt, tuning);
  }

  return clampSpeed(moveToward(speed, 0, tuning.coastDeceleration * dt), tuning);
}

function turnScale(speed, handbrake, tuning) {
  const speedRatio = Math.min(1, Math.abs(speed) / tuning.maxForwardSpeed);
  const speedFalloff = 1 - speedRatio * tuning.steeringSpeedFalloff;
  const handbrakeBoost = handbrake ? tuning.handbrakeSteeringMultiplier : 1;

  return tuning.turnRate * tuning.grip * speedFalloff * handbrakeBoost * Math.sign(speed || 1);
}

function integratePosition(position, heading, speed, dt) {
  const startX = readNumber(position, ["x"], 0);
  const startZ = readNumber(position, ["z", "y"], 0);
  const distance = speed * dt;

  return {
    x: startX + Math.sin(heading) * distance,
    z: startZ + Math.cos(heading) * distance,
  };
}

function normalizeTuning(tuning) {
  return {
    maxForwardSpeed: positiveNumber(tuning?.maxForwardSpeed, DEFAULT_VEHICLE_TUNING.maxForwardSpeed),
    maxReverseSpeed: positiveNumber(tuning?.maxReverseSpeed, DEFAULT_VEHICLE_TUNING.maxReverseSpeed),
    acceleration: positiveNumber(tuning?.acceleration, DEFAULT_VEHICLE_TUNING.acceleration),
    brakeDeceleration: positiveNumber(tuning?.brakeDeceleration, DEFAULT_VEHICLE_TUNING.brakeDeceleration),
    reverseAcceleration: positiveNumber(tuning?.reverseAcceleration, DEFAULT_VEHICLE_TUNING.reverseAcceleration),
    coastDeceleration: positiveNumber(tuning?.coastDeceleration, DEFAULT_VEHICLE_TUNING.coastDeceleration),
    grip: positiveNumber(tuning?.grip, DEFAULT_VEHICLE_TUNING.grip),
    steeringRate: positiveNumber(tuning?.steeringRate, DEFAULT_VEHICLE_TUNING.steeringRate),
    steeringReturnRate: positiveNumber(tuning?.steeringReturnRate, DEFAULT_VEHICLE_TUNING.steeringReturnRate),
    steeringSpeedFalloff: clamp(
      readNumber(tuning, ["steeringSpeedFalloff"], DEFAULT_VEHICLE_TUNING.steeringSpeedFalloff),
      0,
      0.95,
    ),
    turnRate: positiveNumber(tuning?.turnRate, DEFAULT_VEHICLE_TUNING.turnRate),
    handbrakeDrag: positiveNumber(tuning?.handbrakeDrag, DEFAULT_VEHICLE_TUNING.handbrakeDrag),
    handbrakeSteeringMultiplier: positiveNumber(
      tuning?.handbrakeSteeringMultiplier,
      DEFAULT_VEHICLE_TUNING.handbrakeSteeringMultiplier,
    ),
  };
}

function moveToward(current, target, maximumDelta) {
  if (Math.abs(target - current) <= maximumDelta) {
    return target;
  }

  return current + Math.sign(target - current) * maximumDelta;
}

function normalizeAngle(angle) {
  const fullTurn = Math.PI * 2;
  return ((angle % fullTurn) + fullTurn) % fullTurn;
}

function positiveNumber(value, fallback) {
  return Number.isFinite(value) && value > 0 ? value : fallback;
}

function readNumber(source, keys, fallback) {
  for (const key of keys) {
    const value = source?.[key];
    if (Number.isFinite(value)) {
      return value;
    }
  }

  return fallback;
}

function readAxis(source, keys, fallback) {
  for (const key of keys) {
    const value = source?.[key];
    if (Number.isFinite(value)) {
      return value;
    }

    if (typeof value === "boolean") {
      return value ? 1 : 0;
    }
  }

  return fallback;
}

function clamp(value, minimum, maximum) {
  return Math.min(maximum, Math.max(minimum, value));
}
