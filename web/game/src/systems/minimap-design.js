export const DEFAULT_MINIMAP_CONFIG = Object.freeze({
  width: 180,
  height: 180,
  padding: 8,
  worldBounds: Object.freeze({
    minX: -120,
    maxX: 120,
    minZ: -120,
    maxZ: 120,
  }),
});

export const MINIMAP_MARKER_STYLES = deepFreeze({
  player: {
    label: "Player",
    shape: "triangle",
    fill: "#f8f871",
    stroke: "#101720",
    radius: 5,
    priority: 100,
  },
  customer: {
    label: "Customer",
    shape: "circle",
    fill: "#69e8ff",
    stroke: "#092330",
    radius: 4,
    priority: 70,
  },
  supplier: {
    label: "Supplier",
    shape: "diamond",
    fill: "#ffbf69",
    stroke: "#2b1708",
    radius: 4,
    priority: 65,
  },
  safehouse: {
    label: "Safehouse",
    shape: "square",
    fill: "#7dff9d",
    stroke: "#0a2714",
    radius: 4,
    priority: 60,
  },
  vehicle: {
    label: "Vehicle",
    shape: "rect",
    fill: "#d5e0ff",
    stroke: "#18213a",
    radius: 4,
    priority: 45,
  },
  police: {
    label: "Police",
    shape: "chevron",
    fill: "#ff5d73",
    stroke: "#310812",
    radius: 5,
    priority: 90,
  },
  rival: {
    label: "Rival",
    shape: "hex",
    fill: "#b875ff",
    stroke: "#1f0b34",
    radius: 5,
    priority: 80,
  },
  objective: {
    label: "Objective",
    shape: "star",
    fill: "#ffffff",
    stroke: "#24314a",
    radius: 5,
    priority: 75,
  },
  default: {
    label: "Marker",
    shape: "circle",
    fill: "#aeb8c6",
    stroke: "#1c2533",
    radius: 3,
    priority: 10,
  },
});

const DEFAULT_MARKER_STYLE = MINIMAP_MARKER_STYLES.default;

export function projectWorldToMinimap(worldPosition, config = DEFAULT_MINIMAP_CONFIG) {
  const resolvedConfig = normalizeConfig(config);
  const bounds = resolvedConfig.worldBounds;
  const worldX = readNumber(worldPosition, ["x", "worldX", "left"], 0);
  const worldZ = readNumber(worldPosition, ["z", "worldZ", "y", "top"], 0);
  const normalizedX = normalizeRange(worldX, bounds.minX, bounds.maxX);
  const normalizedY = normalizeRange(worldZ, bounds.minZ, bounds.maxZ);

  return Object.freeze({
    x: roundTo(normalizedX * resolvedConfig.width, 4),
    y: roundTo(normalizedY * resolvedConfig.height, 4),
    normalizedX: roundTo(normalizedX, 6),
    normalizedY: roundTo(normalizedY, 6),
    isInside: normalizedX >= 0 && normalizedX <= 1 && normalizedY >= 0 && normalizedY <= 1,
  });
}

export function clampMarkerToMinimap(point, config = DEFAULT_MINIMAP_CONFIG) {
  const resolvedConfig = normalizeConfig(config);
  const padding = clamp(resolvedConfig.padding, 0, Math.min(resolvedConfig.width, resolvedConfig.height) / 2);
  const minimumX = padding;
  const maximumX = resolvedConfig.width - padding;
  const minimumY = padding;
  const maximumY = resolvedConfig.height - padding;
  const x = readNumber(point, ["x", "left"], 0);
  const y = readNumber(point, ["y", "top"], 0);
  const clampedX = clamp(x, minimumX, maximumX);
  const clampedY = clamp(y, minimumY, maximumY);

  return Object.freeze({
    x: roundTo(clampedX, 4),
    y: roundTo(clampedY, 4),
    isClamped: clampedX !== x || clampedY !== y,
  });
}

export function getMinimapMarkerStyle(markerKind) {
  const key = normalizeKey(markerKind);
  const style = MINIMAP_MARKER_STYLES[key] || DEFAULT_MARKER_STYLE;

  return Object.freeze({ ...style });
}

function normalizeConfig(config) {
  const base = config || DEFAULT_MINIMAP_CONFIG;
  const bounds = base.worldBounds || DEFAULT_MINIMAP_CONFIG.worldBounds;
  const width = positiveNumber(base.width, DEFAULT_MINIMAP_CONFIG.width);
  const height = positiveNumber(base.height, DEFAULT_MINIMAP_CONFIG.height);

  return {
    width,
    height,
    padding: Math.max(0, readNumber(base, ["padding"], DEFAULT_MINIMAP_CONFIG.padding)),
    worldBounds: {
      minX: readNumber(bounds, ["minX"], DEFAULT_MINIMAP_CONFIG.worldBounds.minX),
      maxX: readNumber(bounds, ["maxX"], DEFAULT_MINIMAP_CONFIG.worldBounds.maxX),
      minZ: readNumber(bounds, ["minZ"], DEFAULT_MINIMAP_CONFIG.worldBounds.minZ),
      maxZ: readNumber(bounds, ["maxZ"], DEFAULT_MINIMAP_CONFIG.worldBounds.maxZ),
    },
  };
}

function normalizeRange(value, minimum, maximum) {
  const span = maximum - minimum;
  return span === 0 ? 0.5 : (value - minimum) / span;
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

function normalizeKey(value) {
  return String(value ?? "").trim().toLowerCase();
}

function clamp(value, minimum, maximum) {
  return Math.min(maximum, Math.max(minimum, value));
}

function roundTo(value, places) {
  const factor = 10 ** places;
  return Math.round(value * factor) / factor;
}

function deepFreeze(value) {
  if (Array.isArray(value)) {
    value.forEach(deepFreeze);
  } else if (value && typeof value === "object") {
    Object.values(value).forEach(deepFreeze);
  }

  return Object.freeze(value);
}
