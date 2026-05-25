const REQUIRED_COMMANDS = [
  {
    name: "nh_help",
    usage: "nh_help",
    summary: "List available debug commands."
  },
  {
    name: "nh_save",
    usage: "nh_save [slot]",
    summary: "Save the current game."
  },
  {
    name: "nh_load",
    usage: "nh_load <slot>",
    summary: "Load a saved game slot."
  },
  {
    name: "nh_give_item",
    usage: "nh_give_item <itemId> <quantity>",
    summary: "Add an item by stable ID."
  },
  {
    name: "nh_spawn_product",
    usage: "nh_spawn_product <productId> <quality> <quantity>",
    summary: "Spawn a fictional product."
  },
  {
    name: "nh_apply_effect",
    usage: "nh_apply_effect <effectId>",
    summary: "Apply a fictional gameplay effect."
  },
  {
    name: "nh_set_rank",
    usage: "nh_set_rank <rankId>",
    summary: "Set player rank."
  },
  {
    name: "nh_set_cash",
    usage: "nh_set_cash <amount>",
    summary: "Set cash balance."
  },
  {
    name: "nh_set_account",
    usage: "nh_set_account <amount>",
    summary: "Set account balance."
  },
  {
    name: "nh_unlock_customer",
    usage: "nh_unlock_customer <customerId>",
    summary: "Unlock a customer."
  },
  {
    name: "nh_set_relationship",
    usage: "nh_set_relationship <customerId> <value>",
    summary: "Set customer relationship value."
  },
  {
    name: "nh_generate_order",
    usage: "nh_generate_order <customerId>",
    summary: "Generate a deterministic customer order."
  },
  {
    name: "nh_set_wanted",
    usage: "nh_set_wanted <level>",
    summary: "Set wanted level."
  },
  {
    name: "nh_weather",
    usage: "nh_weather <weatherId>",
    summary: "Set weather by stable ID."
  },
  {
    name: "nh_buy_property",
    usage: "nh_buy_property <propertyId>",
    summary: "Buy a property by stable ID."
  },
  {
    name: "nh_buy_vehicle",
    usage: "nh_buy_vehicle <vehicleId>",
    summary: "Buy a vehicle by stable ID."
  },
  {
    name: "nh_reload_data",
    usage: "nh_reload_data",
    summary: "Reload registry data."
  }
];

const QUALITY_TIERS = new Set(["trash", "poor", "standard", "premium", "pristine"]);
const DEFAULT_SAVE_SLOT = "autosave";
const DEFAULT_SAVE_KEY_PREFIX = "neonharbor";

export function createDebugCommands(deps = {}) {
  const state = deps.state || createDefaultDebugState();
  const descriptors = new Map();
  const handlers = new Map();

  const registry = {
    get commands() {
      return Array.from(descriptors.values());
    },
    register,
    execute,
    tryExecute,
    has: (name) => handlers.has(name),
    get: (name) => descriptors.get(name) || null,
    list: () => Array.from(descriptors.values()),
    snapshot: () => snapshotState(state)
  };

  for (const command of REQUIRED_COMMANDS) {
    register(command.name, command.usage, command.summary, commandHandler(command.name));
  }

  return registry;

  function register(name, usage, summary, handler) {
    if (!name || typeof name !== "string" || !name.trim()) {
      throw new Error("Command name cannot be empty.");
    }

    if (typeof handler !== "function") {
      throw new Error(`Debug command ${name} needs a handler.`);
    }

    const descriptor = Object.freeze({
      name,
      usage: usage || name,
      summary: summary || "",
      requiresCheatsEnabled: true
    });

    descriptors.set(name, descriptor);
    handlers.set(name, handler);
    return registry;
  }

  function execute(commandLine) {
    const parts = parseCommandLine(commandLine);
    if (parts.length === 0) {
      return fail("empty_command");
    }

    const [name, ...args] = parts;
    const handler = handlers.get(name);
    if (!handler) {
      return fail("unknown_command");
    }

    try {
      return normalizeResult(handler(args, { state, deps, registry, commandLine }));
    } catch (error) {
      return fail(error && error.message ? error.message : String(error));
    }
  }

  function tryExecute(commandLine) {
    const result = execute(commandLine);
    return {
      handled: result.success || (result.message !== "unknown_command" && result.message !== "empty_command"),
      result
    };
  }

  function commandHandler(name) {
    const handlersByName = {
      nh_help: help,
      nh_save: save,
      nh_load: load,
      nh_give_item: giveItem,
      nh_spawn_product: spawnProduct,
      nh_apply_effect: applyEffect,
      nh_set_rank: setRank,
      nh_set_cash: (args) => setMoney("cash", args, "cash"),
      nh_set_account: (args) => setMoney("account", args, "account"),
      nh_unlock_customer: unlockCustomer,
      nh_set_relationship: setRelationship,
      nh_generate_order: generateOrder,
      nh_set_wanted: setWanted,
      nh_weather: setWeather,
      nh_buy_property: buyProperty,
      nh_buy_vehicle: buyVehicle,
      nh_reload_data: reloadData
    };

    return handlersByName[name];
  }

  function help(args) {
    if (args.length !== 0) {
      return fail("usage: nh_help");
    }

    return ok(registry.commands
      .map((command) => `${command.usage} - ${command.summary}`)
      .join("\n"));
  }

  function save(args) {
    if (args.length > 1) {
      return fail("usage: nh_save [slot]");
    }

    const slot = args[0] || DEFAULT_SAVE_SLOT;
    requireId(slot, "slot");

    if (typeof deps.save === "function") {
      return normalizeResult(deps.save(slot, state));
    }

    const storage = deps.storage || getBrowserStorage();
    if (storage) {
      storage.setItem(saveKey(slot), JSON.stringify(serializeState(state)));
    }

    getSet(state, "savedSlots").add(slot);
    return ok(`saved=${slot}`);
  }

  function load(args) {
    if (args.length !== 1) {
      return fail("usage: nh_load <slot>");
    }

    const slot = requireId(args[0], "slot");

    if (typeof deps.load === "function") {
      return normalizeResult(deps.load(slot, state));
    }

    const storage = deps.storage || getBrowserStorage();
    if (storage) {
      const saved = storage.getItem(saveKey(slot));
      if (!saved) {
        return fail("slot_not_found");
      }

      hydrateState(state, JSON.parse(saved));
      state.lastLoadedSlot = slot;
      return ok(`loaded=${slot}`);
    }

    state.lastLoadedSlot = slot;
    return getSet(state, "savedSlots").has(slot) ? ok(`loaded=${slot}`) : fail("slot_not_found");
  }

  function giveItem(args) {
    if (args.length !== 2 || !isPositiveInt(args[1])) {
      return fail("usage: nh_give_item <itemId> <quantity>");
    }

    const itemId = requireId(args[0], "itemId");
    const quantity = Number(args[1]);
    const total = addQuantity(state.inventory || state.items || ensureObject(state, "inventory"), itemId, quantity);
    return ok(`${itemId}=${total}`);
  }

  function spawnProduct(args) {
    if (args.length !== 3 || !QUALITY_TIERS.has(String(args[1]).toLowerCase()) || !isPositiveInt(args[2])) {
      return fail("usage: nh_spawn_product <productId> <quality> <quantity>");
    }

    const productId = requireId(args[0], "productId");
    const quality = normalizeQuality(args[1]);
    const quantity = Number(args[2]);
    const stack = { productId, quality, quantity };
    ensureArray(state, "products").push(stack);
    addQuantity(state.inventory || state.items || ensureObject(state, "inventory"), productId, quantity);
    return ok(`spawned=${productId}:${quality}:${quantity}`);
  }

  function applyEffect(args) {
    if (args.length !== 1) {
      return fail("usage: nh_apply_effect <effectId>");
    }

    const effectId = requireId(args[0], "effectId");
    getSet(state, "activeEffects").add(effectId);
    return ok(`effect=${effectId}`);
  }

  function setRank(args) {
    if (args.length !== 1) {
      return fail("usage: nh_set_rank <rankId>");
    }

    const rankId = requireId(args[0], "rankId");
    setFirstExisting(state, ["rankId", "rank"], rankId, "rankId");
    return ok(`rank=${rankId}`);
  }

  function setMoney(kind, args, outputName) {
    if (args.length !== 1 || !isNonNegativeInt(args[0])) {
      return fail(`usage: nh_set_${outputName} <amount>`);
    }

    const amount = Number(args[0]);
    if (state.wallet && typeof state.wallet === "object") {
      const walletKey = kind === "account" && "accountBalance" in state.wallet ? "accountBalance" : kind;
      state.wallet[walletKey] = amount;
    } else if (kind === "account") {
      setFirstExisting(state, ["account", "accountBalance"], amount, "account");
    } else {
      state.cash = amount;
    }

    return ok(`${outputName}=${amount}`);
  }

  function unlockCustomer(args) {
    if (args.length !== 1) {
      return fail("usage: nh_unlock_customer <customerId>");
    }

    const customerId = requireId(args[0], "customerId");
    getCustomer(customerId).isUnlocked = true;
    if (state.knownCustomers instanceof Set) {
      state.knownCustomers.add(customerId);
    }

    return ok(`customer_unlocked=${customerId}`);
  }

  function getCustomer(customerId) {
    if (state.customers instanceof Map) {
      if (!state.customers.has(customerId)) {
        state.customers.set(customerId, { customerId, isUnlocked: false, relationship: 0 });
      }

      return state.customers.get(customerId);
    }

    const customers = ensureObject(state, "customers");
    if (!customers[customerId]) {
      customers[customerId] = { customerId, isUnlocked: false, relationship: 0 };
    }

    return customers[customerId];
  }

  function setRelationship(args) {
    if (args.length !== 2 || !isFiniteNumber(args[1])) {
      return fail("usage: nh_set_relationship <customerId> <value>");
    }

    const customerId = requireId(args[0], "customerId");
    const value = clamp(Number(args[1]), 0, 1);
    const customer = getCustomer(customerId);
    customer.isUnlocked = true;
    customer.relationship = value;
    if (state.knownCustomers instanceof Set) {
      state.knownCustomers.add(customerId);
    }

    ensureObject(state, "relationships")[customerId] = value;
    return ok(`relationship=${customerId}:${formatNumber(value)}`);
  }

  function generateOrder(args) {
    if (args.length !== 1) {
      return fail("usage: nh_generate_order <customerId>");
    }

    const customerId = requireId(args[0], "customerId");
    getCustomer(customerId).isUnlocked = true;
    if (state.knownCustomers instanceof Set) {
      state.knownCustomers.add(customerId);
    }

    if (typeof deps.generateOrder === "function") {
      return normalizeResult(deps.generateOrder(customerId, state));
    }

    const orders = ensureArray(state, "orders");
    const sequence = orders.length + 1;
    const order = {
      id: `${customerId}.debug_order.${String(sequence).padStart(4, "0")}`,
      orderId: `${customerId}.debug_order.${String(sequence).padStart(4, "0")}`,
      customerId,
      sequence
    };
    orders.push(order);

    if (state.telemetry && typeof state.telemetry === "object") {
      state.telemetry.ordersGenerated = (Number(state.telemetry.ordersGenerated) || 0) + 1;
    }

    return ok(`order=${order.orderId}`);
  }

  function setWanted(args) {
    if (args.length !== 1 || !isNonNegativeInt(args[0])) {
      return fail("usage: nh_set_wanted <level>");
    }

    const level = Number(args[0]);
    setFirstExisting(state, ["wantedLevel", "wanted"], level, "wantedLevel");
    return ok(`wanted=${level}`);
  }

  function setWeather(args) {
    if (args.length !== 1) {
      return fail("usage: nh_weather <weatherId>");
    }

    const weatherId = requireId(args[0], "weatherId");
    setFirstExisting(state, ["weatherId", "weather"], weatherId, "weatherId");
    return ok(`weather=${weatherId}`);
  }

  function buyProperty(args) {
    if (args.length !== 1) {
      return fail("usage: nh_buy_property <propertyId>");
    }

    const propertyId = requireId(args[0], "propertyId");
    const added = !getSet(state, "ownedProperties").has(propertyId);
    getSet(state, "ownedProperties").add(propertyId);
    return ok(added ? `property_owned=${propertyId}` : `property_already_owned=${propertyId}`);
  }

  function buyVehicle(args) {
    if (args.length !== 1) {
      return fail("usage: nh_buy_vehicle <vehicleId>");
    }

    const vehicleId = requireId(args[0], "vehicleId");
    const added = !getSet(state, "ownedVehicles").has(vehicleId);
    getSet(state, "ownedVehicles").add(vehicleId);
    return ok(added ? `vehicle_owned=${vehicleId}` : `vehicle_already_owned=${vehicleId}`);
  }

  function reloadData(args) {
    if (args.length !== 0) {
      return fail("usage: nh_reload_data");
    }

    if (typeof deps.reloadData === "function") {
      return normalizeResult(deps.reloadData(state));
    }

    state.dataReloadCount = (Number(state.dataReloadCount) || 0) + 1;
    return ok(`reload_count=${state.dataReloadCount}`);
  }

  function saveKey(slot) {
    return `${deps.saveKeyPrefix || DEFAULT_SAVE_KEY_PREFIX}.${slot}`;
  }
}

export { REQUIRED_COMMANDS };

function createDefaultDebugState() {
  return {
    rankId: "rank.drifter_1",
    cash: 0,
    account: 0,
    wantedLevel: 0,
    weatherId: "weather.clear",
    inventory: {},
    products: [],
    activeEffects: new Set(),
    customers: {},
    relationships: {},
    orders: [],
    ownedProperties: new Set(),
    ownedVehicles: new Set(),
    savedSlots: new Set(),
    dataReloadCount: 0,
    lastLoadedSlot: null
  };
}

function parseCommandLine(commandLine) {
  if (typeof commandLine !== "string" || !commandLine.trim()) {
    return [];
  }

  const parts = [];
  const pattern = /"([^"\\]*(?:\\.[^"\\]*)*)"|'([^'\\]*(?:\\.[^'\\]*)*)'|(\S+)/g;
  let match;
  while ((match = pattern.exec(commandLine)) !== null) {
    parts.push(unescapeToken(match[1] ?? match[2] ?? match[3]));
  }

  return parts;
}

function unescapeToken(value) {
  return String(value).replace(/\\(["'\\])/g, "$1");
}

function ok(message) {
  return Object.freeze({ success: true, message: message || "" });
}

function fail(message) {
  return Object.freeze({ success: false, message: message || "" });
}

function normalizeResult(result) {
  if (result && typeof result === "object" && "success" in result && "message" in result) {
    return Object.freeze({ success: Boolean(result.success), message: String(result.message ?? "") });
  }

  if (typeof result === "boolean") {
    return result ? ok("") : fail("");
  }

  return ok(String(result ?? ""));
}

function requireId(value, label) {
  if (typeof value !== "string" || !value.trim()) {
    throw new Error(`${label} cannot be empty.`);
  }

  return value.trim();
}

function isPositiveInt(value) {
  const number = Number(value);
  return Number.isInteger(number) && number > 0;
}

function isNonNegativeInt(value) {
  const number = Number(value);
  return Number.isInteger(number) && number >= 0;
}

function isFiniteNumber(value) {
  const number = Number(value);
  return Number.isFinite(number);
}

function normalizeQuality(value) {
  const text = String(value).toLowerCase();
  return text.charAt(0).toUpperCase() + text.slice(1);
}

function addQuantity(target, id, quantity) {
  if (target instanceof Map) {
    const total = (Number(target.get(id)) || 0) + quantity;
    target.set(id, total);
    return total;
  }

  const total = (Number(target[id]) || 0) + quantity;
  target[id] = total;
  return total;
}

function ensureObject(target, key) {
  if (!target[key] || typeof target[key] !== "object" || Array.isArray(target[key])) {
    target[key] = {};
  }

  return target[key];
}

function ensureArray(target, key) {
  if (!Array.isArray(target[key])) {
    target[key] = [];
  }

  return target[key];
}

function getSet(target, key) {
  if (target[key] instanceof Set) {
    return target[key];
  }

  if (Array.isArray(target[key])) {
    target[key] = new Set(target[key]);
    return target[key];
  }

  target[key] = new Set();
  return target[key];
}

function setFirstExisting(target, keys, value, fallbackKey) {
  const key = keys.find((candidate) => Object.prototype.hasOwnProperty.call(target, candidate)) || fallbackKey;
  target[key] = value;
}

function clamp(value, min, max) {
  return Math.min(max, Math.max(min, value));
}

function formatNumber(value) {
  return Number(value).toFixed(3).replace(/\.?0+$/, "");
}

function getBrowserStorage() {
  try {
    return globalThis.localStorage || null;
  } catch {
    return null;
  }
}

function serializeState(state) {
  return JSON.parse(JSON.stringify(state, (_key, value) => {
    if (value instanceof Set) {
      return { __debugType: "Set", values: Array.from(value) };
    }

    if (value instanceof Map) {
      return { __debugType: "Map", entries: Array.from(value.entries()) };
    }

    return value;
  }));
}

function hydrateState(target, saved) {
  for (const key of Object.keys(target)) {
    delete target[key];
  }

  Object.assign(target, reviveCollections(saved));
}

function reviveCollections(value) {
  if (Array.isArray(value)) {
    return value.map(reviveCollections);
  }

  if (value && typeof value === "object") {
    if (value.__debugType === "Set") {
      return new Set(value.values || []);
    }

    if (value.__debugType === "Map") {
      return new Map(value.entries || []);
    }

    return Object.fromEntries(Object.entries(value).map(([key, child]) => [key, reviveCollections(child)]));
  }

  return value;
}

function snapshotState(state) {
  return serializeState(state);
}
