export const NEON_GOODS_FAMILIES = Object.freeze([
  "Bloom",
  "Spark",
  "Spore",
  "Velvet",
]);

export const QUALITY_MULTIPLIERS = Object.freeze({
  flawed: 0.75,
  standard: 1,
  premium: 1.25,
  pristine: 1.55,
});

export const ECONOMY_LIMITS = Object.freeze({
  minimumUnitValue: 1,
  defaultBrokerCutRate: 0.18,
  launderingFeeRate: 0.12,
  launderingMinimumFee: 5,
  launderingBatchSize: 250,
  saleRiskFloor: 0.03,
  saleRiskCeiling: 0.92,
});

const DEFAULT_EFFECT = Object.freeze({
  valueModifier: 0,
  riskModifier: 0,
});

export function calculateUnitValue(product, quality, effects = []) {
  const baseValue = readNumber(product, ["baseValue", "basePrice", "value"], 0);
  const qualityKey = normalizeKey(quality ?? product?.defaultQuality ?? "standard");
  const qualityMultiplier = QUALITY_MULTIPLIERS[qualityKey] ?? QUALITY_MULTIPLIERS.standard;
  const effectBonus = normalizeArray(effects).reduce(
    (total, effect) => total + readNumber(effect ?? DEFAULT_EFFECT, ["valueModifier", "valueBonus"], 0),
    0,
  );

  return Math.max(
    ECONOMY_LIMITS.minimumUnitValue,
    Math.round((baseValue + effectBonus) * qualityMultiplier),
  );
}

export function saleOutcome(order, inventory, riskSeed = 0) {
  const requestedQuantity = Math.max(0, Math.floor(readNumber(order, ["quantity", "units"], 0)));
  const availableQuantity = Math.max(0, Math.floor(readNumber(inventory, ["quantity", "units"], 0)));
  const fulfilledQuantity = Math.min(requestedQuantity, availableQuantity);
  const unitValue = readNumber(order, ["unitValue", "pricePerUnit"], NaN);
  const fallbackUnitValue = calculateUnitValue(
    order?.product ?? inventory?.product,
    order?.quality ?? inventory?.quality,
    order?.effects ?? inventory?.effects ?? [],
  );
  const subtotal = fulfilledQuantity * (Number.isFinite(unitValue) ? unitValue : fallbackUnitValue);
  const effectRisk = normalizeArray(order?.effects ?? inventory?.effects).reduce(
    (total, effect) => total + readNumber(effect ?? DEFAULT_EFFECT, ["riskModifier", "riskBonus"], 0),
    0,
  );
  const demandRisk = readNumber(order, ["risk", "riskModifier"], 0);
  const shortageRisk = requestedQuantity > fulfilledQuantity ? 0.12 : 0;
  const riskScore = clamp(
    ECONOMY_LIMITS.saleRiskFloor + demandRisk + effectRisk / 100 + shortageRisk,
    ECONOMY_LIMITS.saleRiskFloor,
    ECONOMY_LIMITS.saleRiskCeiling,
  );
  const roll = seededRoll(riskSeed);
  const flagged = fulfilledQuantity > 0 && roll < riskScore;

  return Object.freeze({
    requestedQuantity,
    fulfilledQuantity,
    remainingInventory: availableQuantity - fulfilledQuantity,
    subtotal: Math.round(subtotal),
    riskScore: roundTo(riskScore, 4),
    roll: roundTo(roll, 4),
    flagged,
    status: fulfilledQuantity === 0 ? "missed" : fulfilledQuantity < requestedQuantity ? "partial" : "filled",
  });
}

export function launderingPreview(cash) {
  const dirtyCash = Math.max(0, Math.round(readNumber({ cash }, ["cash"], 0)));
  const fee = dirtyCash === 0
    ? 0
    : Math.max(
      ECONOMY_LIMITS.launderingMinimumFee,
      Math.round(dirtyCash * ECONOMY_LIMITS.launderingFeeRate),
    );
  const cleanCash = Math.max(0, dirtyCash - fee);
  const batches = Math.ceil(dirtyCash / ECONOMY_LIMITS.launderingBatchSize);

  return Object.freeze({
    dirtyCash,
    fee,
    cleanCash,
    batches,
    readyInHours: batches * 6,
  });
}

export function brokerPayout(gross, cutRate = ECONOMY_LIMITS.defaultBrokerCutRate) {
  const grossValue = Math.max(0, Math.round(readNumber({ gross }, ["gross"], 0)));
  const normalizedCutRate = clamp(readNumber({ cutRate }, ["cutRate"], ECONOMY_LIMITS.defaultBrokerCutRate), 0, 1);
  const brokerCut = Math.round(grossValue * normalizedCutRate);

  return Object.freeze({
    gross: grossValue,
    cutRate: roundTo(normalizedCutRate, 4),
    brokerCut,
    playerPayout: grossValue - brokerCut,
  });
}

function normalizeArray(value) {
  return Array.isArray(value) ? value : [];
}

function normalizeKey(value) {
  return String(value).trim().toLowerCase();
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

function seededRoll(seed) {
  const text = String(seed);
  let hash = 2166136261;

  for (let index = 0; index < text.length; index += 1) {
    hash ^= text.charCodeAt(index);
    hash = Math.imul(hash, 16777619);
  }

  return (hash >>> 0) / 4294967295;
}

function clamp(value, minimum, maximum) {
  return Math.min(maximum, Math.max(minimum, value));
}

function roundTo(value, places) {
  const factor = 10 ** places;
  return Math.round(value * factor) / factor;
}
