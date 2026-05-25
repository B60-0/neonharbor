export const CURRENT_SAVE_VERSION = 1;

const DEFAULT_SAVE = Object.freeze({
  version: CURRENT_SAVE_VERSION,
  meta: Object.freeze({
    slotId: "autosave",
    playtimeSeconds: 0,
  }),
  world: Object.freeze({
    day: 1,
    minute: 8 * 60,
    districtId: "rust_quay",
    weatherId: "glowclear",
  }),
  player: Object.freeze({
    cash: 0,
    account: 0,
    wantedLevel: 0,
    rankId: "rank.drifter_1",
    position: Object.freeze({ x: 0, y: 1.75, z: 18 }),
  }),
  inventory: Object.freeze({
    items: Object.freeze([]),
    products: Object.freeze([]),
  }),
  progression: Object.freeze({
    knownCustomers: Object.freeze([]),
    hiredBrokers: Object.freeze([]),
    ownedProperties: Object.freeze([]),
    ownedVehicles: Object.freeze([]),
    completedQuestIds: Object.freeze([]),
    completedStepIds: Object.freeze([]),
    completedSignalIds: Object.freeze([]),
  }),
  orders: Object.freeze([]),
  telemetry: Object.freeze({}),
  systems: Object.freeze({}),
});

const ARRAY_PATHS = Object.freeze({
  "inventory.items": true,
  "inventory.products": true,
  "progression.knownCustomers": true,
  "progression.hiredBrokers": true,
  "progression.ownedProperties": true,
  "progression.ownedVehicles": true,
  "progression.completedQuestIds": true,
  "progression.completedStepIds": true,
  "progression.completedSignalIds": true,
  orders: true,
});

export function createNewSave(seed = {}) {
  const source = isPlainObject(seed) ? seed : {};
  const save = mergeSave(DEFAULT_SAVE, normalizeLegacyShape(source));
  return normalizeSave({ ...save, version: CURRENT_SAVE_VERSION });
}

export function serializeSave(save) {
  return JSON.stringify(normalizeSave(migrateSave(save)));
}

export function deserializeSave(payload) {
  const parsed = typeof payload === "string" ? JSON.parse(payload) : payload;
  return normalizeSave(migrateSave(parsed));
}

export function migrateSave(save) {
  if (!isPlainObject(save)) {
    return createNewSave();
  }

  const version = readVersion(save);
  if (version > CURRENT_SAVE_VERSION) {
    throw new Error(`Save version ${version} is newer than supported version ${CURRENT_SAVE_VERSION}.`);
  }

  if (version === CURRENT_SAVE_VERSION) {
    return normalizeSave(save);
  }

  return migrateV0(save);
}

function migrateV0(save) {
  return createNewSave(save);
}

function normalizeSave(save) {
  const source = isPlainObject(save) ? normalizeLegacyShape(save) : {};
  const merged = mergeSave(DEFAULT_SAVE, source);

  return deepFreeze({
    version: CURRENT_SAVE_VERSION,
    meta: {
      slotId: normalizeId(merged.meta.slotId, DEFAULT_SAVE.meta.slotId),
      playtimeSeconds: nonNegativeNumber(merged.meta.playtimeSeconds),
    },
    world: {
      day: positiveInteger(merged.world.day, DEFAULT_SAVE.world.day),
      minute: clampInteger(merged.world.minute, 0, 24 * 60 - 1, DEFAULT_SAVE.world.minute),
      districtId: normalizeId(merged.world.districtId, DEFAULT_SAVE.world.districtId),
      weatherId: normalizeId(merged.world.weatherId, DEFAULT_SAVE.world.weatherId),
    },
    player: {
      cash: nonNegativeInteger(merged.player.cash),
      account: nonNegativeInteger(merged.player.account),
      wantedLevel: nonNegativeInteger(merged.player.wantedLevel),
      rankId: normalizeId(merged.player.rankId, DEFAULT_SAVE.player.rankId),
      position: normalizeVector3(merged.player.position, DEFAULT_SAVE.player.position),
    },
    inventory: {
      items: normalizeInventoryItems(merged.inventory.items),
      products: normalizeArray(merged.inventory.products).map(cloneDataObject),
    },
    progression: {
      knownCustomers: normalizeIdArray(merged.progression.knownCustomers),
      hiredBrokers: normalizeIdArray(merged.progression.hiredBrokers),
      ownedProperties: normalizeIdArray(merged.progression.ownedProperties),
      ownedVehicles: normalizeIdArray(merged.progression.ownedVehicles),
      completedQuestIds: normalizeIdArray(merged.progression.completedQuestIds),
      completedStepIds: normalizeIdArray(merged.progression.completedStepIds),
      completedSignalIds: normalizeIdArray(merged.progression.completedSignalIds),
    },
    orders: normalizeArray(merged.orders).map(cloneDataObject),
    telemetry: cloneDataObject(merged.telemetry),
    systems: cloneDataObject(merged.systems),
  });
}

function normalizeLegacyShape(source) {
  const save = cloneDataObject(source);
  save.meta = isPlainObject(save.meta) ? save.meta : {};
  save.world = isPlainObject(save.world) ? save.world : {};
  save.player = isPlainObject(save.player) ? save.player : {};
  save.inventory = isPlainObject(save.inventory) ? save.inventory : {};
  save.progression = isPlainObject(save.progression) ? save.progression : {};

  copyIfPresent(save, save.world, "day");
  copyIfPresent(save, save.world, "minute");
  copyIfPresent(save, save.world, "districtId");
  copyIfPresent(save, save.world, "weatherId");
  copyIfPresent(save, save.player, "cash");
  copyIfPresent(save, save.player, "account");
  copyIfPresent(save, save.player, "position");

  if (Object.prototype.hasOwnProperty.call(save, "wanted")) {
    save.player.wantedLevel = save.wanted;
  }
  copyIfPresent(save, save.player, "wantedLevel");

  if (Object.prototype.hasOwnProperty.call(save, "rank")) {
    save.player.rankId = save.rank;
  }
  copyIfPresent(save, save.player, "rankId");

  if (Object.prototype.hasOwnProperty.call(save, "inventory") && !isPlainObject(source.inventory)) {
    save.inventory.items = objectInventoryToItems(source.inventory);
  } else if (isPlainObject(source.inventory) && !Array.isArray(source.inventory.items)) {
    save.inventory.items = objectInventoryToItems(source.inventory);
  }

  copyIfPresent(save, save.inventory, "products");
  copyIfPresent(save, save.progression, "knownCustomers");
  copyIfPresent(save, save.progression, "hiredBrokers");
  copyIfPresent(save, save.progression, "ownedProperties");
  copyIfPresent(save, save.progression, "ownedVehicles");
  copyIfPresent(save, save, "orders");
  copyIfPresent(save, save, "telemetry");
  copyIfPresent(save, save, "systems");

  return save;
}

function mergeSave(base, override) {
  return mergeValue(base, override, "");
}

function mergeValue(base, override, path) {
  if (override === undefined) {
    return cloneDataObject(base);
  }

  if (ARRAY_PATHS[path]) {
    return normalizeArray(override).map(cloneDataObject);
  }

  if (isPlainObject(base) && isPlainObject(override)) {
    const keys = new Set([...Object.keys(base), ...Object.keys(override)]);
    const output = {};
    for (const key of keys) {
      output[key] = mergeValue(base[key], override[key], path ? `${path}.${key}` : key);
    }

    return output;
  }

  return cloneDataObject(override);
}

function objectInventoryToItems(inventory) {
  if (inventory instanceof Map) {
    return Array.from(inventory.entries()).map(([itemId, quantity]) => ({ itemId, quantity }));
  }

  if (!isPlainObject(inventory)) {
    return [];
  }

  return Object.entries(inventory)
    .filter(([key, value]) => key !== "items" && Number(value) > 0)
    .map(([itemId, quantity]) => ({ itemId, quantity }));
}

function normalizeInventoryItems(items) {
  return normalizeArray(items)
    .map((item) => ({
      itemId: normalizeId(item?.itemId ?? item?.id ?? item?.productId, ""),
      quantity: nonNegativeInteger(item?.quantity ?? item?.count ?? item?.units),
    }))
    .filter((item) => item.itemId && item.quantity > 0);
}

function normalizeIdArray(value) {
  return normalizeArray(value)
    .map((item) => normalizeId(item, ""))
    .filter(Boolean);
}

function normalizeArray(value) {
  if (value instanceof Set) {
    return Array.from(value);
  }

  return Array.isArray(value) ? value : [];
}

function normalizeVector3(value, fallback) {
  const source = isPlainObject(value) ? value : fallback;
  return {
    x: finiteNumber(source.x, fallback.x),
    y: finiteNumber(source.y, fallback.y),
    z: finiteNumber(source.z, fallback.z),
  };
}

function cloneDataObject(value) {
  if (value instanceof Set) {
    return Array.from(value).map(cloneDataObject);
  }

  if (value instanceof Map) {
    return Object.fromEntries(Array.from(value.entries()).map(([key, child]) => [key, cloneDataObject(child)]));
  }

  if (Array.isArray(value)) {
    return value.map(cloneDataObject);
  }

  if (isPlainObject(value)) {
    return Object.fromEntries(Object.entries(value).map(([key, child]) => [key, cloneDataObject(child)]));
  }

  return value;
}

function copyIfPresent(source, target, sourceKey, targetKey = sourceKey) {
  if (Object.prototype.hasOwnProperty.call(source, sourceKey)) {
    target[targetKey] = source[sourceKey];
  }
}

function readVersion(save) {
  const value = save.version ?? save.schemaVersion ?? 0;
  return Number.isInteger(value) && value >= 0 ? value : 0;
}

function normalizeId(value, fallback) {
  return typeof value === "string" && value.trim() ? value.trim() : fallback;
}

function positiveInteger(value, fallback) {
  const number = Number(value);
  return Number.isInteger(number) && number > 0 ? number : fallback;
}

function nonNegativeInteger(value) {
  const number = Number(value);
  return Number.isInteger(number) && number >= 0 ? number : 0;
}

function nonNegativeNumber(value) {
  const number = Number(value);
  return Number.isFinite(number) && number >= 0 ? number : 0;
}

function finiteNumber(value, fallback) {
  const number = Number(value);
  return Number.isFinite(number) ? number : fallback;
}

function clampInteger(value, min, max, fallback) {
  const number = Number(value);
  if (!Number.isInteger(number)) {
    return fallback;
  }

  return Math.min(max, Math.max(min, number));
}

function isPlainObject(value) {
  return value !== null && typeof value === "object" && Object.getPrototypeOf(value) === Object.prototype;
}

function deepFreeze(value) {
  if (Array.isArray(value)) {
    value.forEach(deepFreeze);
  } else if (value && typeof value === "object") {
    Object.values(value).forEach(deepFreeze);
  }

  return Object.freeze(value);
}
