export const NPC_RELATIONSHIP_DELTAS = Object.freeze({
  greet: 1,
  small_talk: 1,
  gift: 2,
  help: 2,
  favor: 3,
  complete_errand: 4,
  late: -2,
  ignore: -1,
  missed_meeting: -4,
  lie: -3,
  trespass: -2,
  threaten: -6,
});

export const NPC_WANDER_DEFAULTS = Object.freeze({
  radius: 6,
  minimumRadius: 1.5,
  gridSize: 0.25,
});

export function lookupNpcSchedule(npc, time = "00:00", dayType = "weekday") {
  const normalizedDayType = normalizeDayType(dayType);
  const schedule = normalizeSchedule(npc?.schedule?.[normalizedDayType]);
  const minutes = normalizeMinutes(time);

  if (schedule.length === 0) {
    return Object.freeze({
      npcId: normalizeId(npc?.id),
      dayType: normalizedDayType,
      minutes,
      current: null,
      next: null,
      currentIndex: -1,
      nextIndex: -1,
    });
  }

  let currentIndex = schedule.length - 1;
  for (let index = 0; index < schedule.length; index += 1) {
    if (schedule[index].minutes <= minutes) {
      currentIndex = index;
    } else {
      break;
    }
  }

  const nextIndex = (currentIndex + 1) % schedule.length;

  return Object.freeze({
    npcId: normalizeId(npc?.id),
    dayType: normalizedDayType,
    minutes,
    current: freezeScheduleEntry(schedule[currentIndex]),
    next: freezeScheduleEntry(schedule[nextIndex]),
    currentIndex,
    nextIndex,
  });
}

export function selectNpcBark(npc, seedContext = "") {
  const barks = normalizeBarks(npc);
  if (barks.length === 0) {
    return "";
  }

  const seed = [
    normalizeId(npc?.id),
    normalizeId(npc?.districtId),
    String(seedContext ?? ""),
    barks.length,
  ].join(":");
  const index = Math.floor(seededUnit(seed) * barks.length) % barks.length;

  return barks[index];
}

export function relationshipDelta(npc, interaction = {}, currentTrust = null) {
  const relationship = npc?.relationship ?? {};
  const action = normalizeAction(interaction);
  const topic = normalizeId(readValue(interaction, ["topic", "subject", "tag"], ""));
  const baseDelta = readNumber(interaction, ["delta", "trustDelta"], NPC_RELATIONSHIP_DELTAS[action] ?? 0);
  const likeMatch = includesNormalized(relationship.likes, topic);
  const dislikeMatch = includesNormalized(relationship.dislikes, topic);
  const temperamentModifier = temperamentDelta(relationship.temperament, action);
  const topicDelta = likeMatch ? 1 : dislikeMatch ? -1 : 0;
  const delta = clamp(Math.round(baseDelta + temperamentModifier + topicDelta), -10, 10);
  const startingTrust = Number.isFinite(currentTrust)
    ? currentTrust
    : readNumber(relationship, ["trust", "initialTrust"], 0);

  return Object.freeze({
    npcId: normalizeId(npc?.id),
    action,
    topic,
    delta,
    startingTrust,
    nextTrust: clamp(startingTrust + delta, 0, 100),
    matchedPreference: likeMatch ? "like" : dislikeMatch ? "dislike" : "none",
  });
}

export function generateWanderTarget(origin = {}, seed = "", options = {}) {
  const radius = Math.max(0, readNumber(options, ["radius"], NPC_WANDER_DEFAULTS.radius));
  const minimumRadius = clamp(
    readNumber(options, ["minimumRadius", "minRadius"], NPC_WANDER_DEFAULTS.minimumRadius),
    0,
    radius,
  );
  const gridSize = Math.max(0, readNumber(options, ["gridSize"], NPC_WANDER_DEFAULTS.gridSize));
  const originPoint = normalizePoint(origin);
  const seedBase = [
    originPoint.x,
    originPoint.y,
    originPoint.z,
    String(seed ?? ""),
    radius,
    minimumRadius,
  ].join(":");
  const angle = seededUnit(`${seedBase}:angle`) * Math.PI * 2;
  const distance = minimumRadius + seededUnit(`${seedBase}:distance`) * (radius - minimumRadius);
  const rawTarget = {
    x: originPoint.x + Math.cos(angle) * distance,
    y: originPoint.y,
    z: originPoint.z + Math.sin(angle) * distance,
  };
  const clampedTarget = clampToBounds(rawTarget, options.bounds);
  const target = gridSize > 0 ? snapPoint(clampedTarget, gridSize) : clampedTarget;

  return Object.freeze({
    x: target.x,
    y: target.y,
    z: target.z,
    angle: roundTo(angle, 4),
    distance: roundTo(distance, 4),
  });
}

function normalizeSchedule(schedule) {
  if (!Array.isArray(schedule)) {
    return [];
  }

  return schedule
    .map((entry, index) => ({
      time: typeof entry?.time === "string" ? entry.time.trim() : "00:00",
      minutes: normalizeMinutes(entry?.time),
      location: normalizeId(entry?.location),
      activity: String(entry?.activity ?? "").trim(),
      sourceIndex: index,
    }))
    .sort((left, right) => left.minutes - right.minutes || left.sourceIndex - right.sourceIndex);
}

function freezeScheduleEntry(entry) {
  return Object.freeze({
    time: entry.time,
    minutes: entry.minutes,
    location: entry.location,
    activity: entry.activity,
  });
}

function normalizeBarks(npc) {
  const barks = Array.isArray(npc?.dialogueBarks)
    ? npc.dialogueBarks
    : Array.isArray(npc?.barks)
      ? npc.barks
      : [];

  return barks.filter((bark) => typeof bark === "string" && bark.trim()).map((bark) => bark.trim());
}

function normalizeDayType(dayType) {
  const normalized = normalizeId(dayType);
  return normalized === "weekend" ? "weekend" : "weekday";
}

function normalizeMinutes(value) {
  if (Number.isFinite(value)) {
    return positiveModulo(Math.floor(value), 1440);
  }

  const match = String(value ?? "").trim().match(/^(\d{1,2}):(\d{2})$/);
  if (!match) {
    return 0;
  }

  const hours = clamp(Number(match[1]), 0, 23);
  const minutes = clamp(Number(match[2]), 0, 59);
  return hours * 60 + minutes;
}

function normalizeAction(interaction) {
  if (typeof interaction === "string") {
    return normalizeId(interaction) || "neutral";
  }

  return normalizeId(readValue(interaction, ["action", "kind", "type"], "neutral")) || "neutral";
}

function temperamentDelta(temperament, action) {
  const normalizedTemperament = normalizeId(temperament);
  if (normalizedTemperament === "warm" && (action === "greet" || action === "small_talk")) {
    return 1;
  }

  if (normalizedTemperament === "skeptical" && (action === "gift" || action === "favor")) {
    return -1;
  }

  if (normalizedTemperament === "wary" && (action === "trespass" || action === "threaten")) {
    return -1;
  }

  if (normalizedTemperament === "direct" && action === "lie") {
    return -1;
  }

  return 0;
}

function normalizePoint(point) {
  return {
    x: readNumber(point, ["x"], 0),
    y: readNumber(point, ["y"], 0),
    z: readNumber(point, ["z"], readNumber(point, ["y"], 0)),
  };
}

function clampToBounds(point, bounds) {
  if (!bounds || typeof bounds !== "object") {
    return point;
  }

  return {
    x: clamp(point.x, readNumber(bounds, ["minX"], point.x), readNumber(bounds, ["maxX"], point.x)),
    y: clamp(point.y, readNumber(bounds, ["minY"], point.y), readNumber(bounds, ["maxY"], point.y)),
    z: clamp(point.z, readNumber(bounds, ["minZ"], point.z), readNumber(bounds, ["maxZ"], point.z)),
  };
}

function snapPoint(point, gridSize) {
  return {
    x: roundTo(Math.round(point.x / gridSize) * gridSize, 4),
    y: roundTo(Math.round(point.y / gridSize) * gridSize, 4),
    z: roundTo(Math.round(point.z / gridSize) * gridSize, 4),
  };
}

function includesNormalized(values, target) {
  return Boolean(target) && Array.isArray(values) && values.some((value) => normalizeId(value) === target);
}

function readValue(source, keys, fallback) {
  for (const key of keys) {
    if (source && source[key] !== undefined && source[key] !== null) {
      return source[key];
    }
  }

  return fallback;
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

function normalizeId(value) {
  return String(value ?? "").trim().toLowerCase();
}

function seededUnit(seed) {
  const text = String(seed);
  let hash = 2166136261;

  for (let index = 0; index < text.length; index += 1) {
    hash ^= text.charCodeAt(index);
    hash = Math.imul(hash, 16777619);
  }

  return (hash >>> 0) / 4294967295;
}

function positiveModulo(value, divisor) {
  return ((value % divisor) + divisor) % divisor;
}

function clamp(value, minimum, maximum) {
  return Math.min(maximum, Math.max(minimum, value));
}

function roundTo(value, places) {
  const factor = 10 ** places;
  return Math.round(value * factor) / factor;
}
