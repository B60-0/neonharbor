const dataFiles = {
  products: "../data/products.json",
  customers: "../data/customers.json",
  districts: "../data/districts.json",
  brokers: "../data/brokers.json",
  suppliers: "../data/suppliers.json",
  effects: "../data/effects.json"
};

const qualityMultiplier = {
  Trash: 0.45,
  Poor: 0.72,
  Standard: 1,
  Premium: 1.35,
  Pristine: 1.75
};

const state = {
  day: 1,
  rank: "Drifter I",
  cash: 260,
  account: 0,
  wanted: 0,
  selectedDistrictId: "rust_quay",
  inventory: {},
  orders: [],
  knownCustomers: new Set(["mira_ash", "cust_ollie_park", "cust_reed_mallow"]),
  hiredBrokers: new Set(),
  telemetry: {
    sales: 0,
    failedSales: 0,
    ordersGenerated: 0,
    policeEncounters: 0,
    rivalEvents: 0,
    employeeBlocked: 0,
    stationThroughput: 0,
    cashBottlenecks: 0
  },
  log: []
};

let content = {};
let assets = {
  environment: [],
  characters: []
};

const $ = (id) => document.getElementById(id);

init();

async function init() {
  try {
    const loaded = await Promise.all(Object.entries(dataFiles).map(async ([key, url]) => [key, await fetchJson(url)]));
    content = Object.fromEntries(loaded);
    await loadAssets();
    seedInventory();
    bindEvents();
    generateOrders();
    log("system", "Web app ready. Fictional Neon Goods only.");
    render();
  } catch (error) {
    $("subtitle").textContent = "Could not load web app data. Run from the local server.";
    log("error", error.message);
    renderLog();
  }
}

async function fetchJson(url) {
  const response = await fetch(url);
  if (!response.ok) {
    throw new Error(`Failed to load ${url}: ${response.status}`);
  }

  return response.json();
}

async function loadAssets() {
  assets.environment = await optionalManifest("./assets/environment/manifest.json", "./assets/environment/");
  assets.characters = await optionalManifest("./assets/characters/manifest.json", "./assets/characters/");
}

async function optionalManifest(url, basePath) {
  try {
    const response = await fetch(url);
    if (!response.ok) {
      return [];
    }

    const manifest = await response.json();
    const entries = Array.isArray(manifest.assets) ? manifest.assets : manifest;
    return entries.map((entry) => ({ ...entry, src: `${basePath}${entry.file}` }));
  } catch {
    return [];
  }
}

function bindEvents() {
  $("advanceTime").addEventListener("click", () => {
    state.day += 1;
    state.wanted = Math.max(0, state.wanted - 1);
    generateOrders();
    log("time", `Day ${state.day}. Heat cooled by one step.`);
    render();
  });

  $("generateOrders").addEventListener("click", () => {
    generateOrders();
    log("orders", "Customer order windows refreshed.");
    render();
  });

  $("makeBatch").addEventListener("click", () => {
    const product = firstProductForDistrict();
    addInventory(product.id, 3);
    state.telemetry.stationThroughput += 3;
    log("station", `Made 3 units of ${product.displayName}.`);
    render();
  });

  $("sellDirect").addEventListener("click", () => {
    resolveDirectSale();
    render();
  });

  $("brokerTick").addEventListener("click", () => {
    resolveBrokerTick();
    render();
  });

  $("supplierDrop").addEventListener("click", () => {
    resolveSupplierDrop();
    render();
  });

  $("launderCash").addEventListener("click", () => {
    launderCash();
    render();
  });

  $("resetRun").addEventListener("click", () => {
    Object.assign(state, {
      day: 1,
      rank: "Drifter I",
      cash: 260,
      account: 0,
      wanted: 0,
      selectedDistrictId: "rust_quay",
      inventory: {},
      orders: [],
      knownCustomers: new Set(["mira_ash", "cust_ollie_park", "cust_reed_mallow"]),
      hiredBrokers: new Set(),
      telemetry: {
        sales: 0,
        failedSales: 0,
        ordersGenerated: 0,
        policeEncounters: 0,
        rivalEvents: 0,
        employeeBlocked: 0,
        stationThroughput: 0,
        cashBottlenecks: 0
      },
      log: []
    });
    seedInventory();
    generateOrders();
    log("system", "Run reset.");
    render();
  });

  $("helpCommand").addEventListener("click", () => {
    $("debugInput").value = "nh_help";
    runCommand("nh_help");
  });

  $("debugForm").addEventListener("submit", (event) => {
    event.preventDefault();
    runCommand($("debugInput").value);
  });
}

function seedInventory() {
  state.inventory = {};
  addInventory("bloom_seafoam", 4);
}

function generateOrders() {
  const district = selectedDistrict();
  const districtCustomers = content.customers.customers
    .filter((customer) => district.customerIds.includes(customer.id))
    .filter((customer) => state.knownCustomers.has(customer.id))
    .slice(0, 4);

  state.orders = districtCustomers.map((customer, index) => {
    const productId = customer.productAffinityIds[index % customer.productAffinityIds.length] || "bloom_seafoam";
    const product = productById(productId);
    const unitCount = 1 + ((state.day + index) % 2);
    const budget = customer.baseBudget + state.day * 8;
    return {
      id: `${customer.id}.day_${state.day}`,
      customerId: customer.id,
      customerName: customer.displayName,
      districtId: customer.districtId,
      productId,
      productName: product.displayName,
      unitCount,
      budget,
      risk: customer.policeCallChance
    };
  });

  state.telemetry.ordersGenerated += state.orders.length;
}

function resolveDirectSale() {
  const order = state.orders[0];
  if (!order) {
    state.telemetry.failedSales += 1;
    log("sale", "No active order to sell into.");
    return;
  }

  if ((state.inventory[order.productId] || 0) < order.unitCount) {
    state.telemetry.failedSales += 1;
    state.telemetry.cashBottlenecks += 1;
    log("sale", `${order.customerName} wanted ${order.productName}, but inventory was short.`);
    return;
  }

  removeInventory(order.productId, order.unitCount);
  const revenue = order.budget;
  state.cash += revenue;
  state.telemetry.sales += 1;
  if (order.risk * 100 > 2 + state.day) {
    state.wanted += 1;
    state.telemetry.policeEncounters += 1;
  }
  state.orders.shift();
  log("sale", `Sold ${order.unitCount} ${order.productName} to ${order.customerName} for $${revenue}.`);
}

function resolveBrokerTick() {
  const broker = content.brokers.brokers.find((item) => item.districtId === state.selectedDistrictId) || content.brokers.brokers[0];
  if (!state.hiredBrokers.has(broker.id)) {
    if (state.cash < broker.hireCost) {
      state.telemetry.cashBottlenecks += 1;
      log("broker", `${broker.displayName} needs $${broker.hireCost} to come online.`);
      return;
    }

    state.cash -= broker.hireCost;
    state.hiredBrokers.add(broker.id);
    log("broker", `${broker.displayName} hired for ${selectedDistrict().displayName}.`);
  }

  const order = state.orders[0];
  if (!order || (state.inventory[order.productId] || 0) < 1) {
    state.telemetry.failedSales += 1;
    log("broker", "Broker found no stocked matching order.");
    return;
  }

  removeInventory(order.productId, 1);
  const gross = Math.max(1, Math.floor(order.budget / order.unitCount));
  const cut = Math.floor(gross * broker.revenueCut);
  state.cash += gross - cut;
  state.telemetry.sales += 1;
  state.orders.shift();
  log("broker", `${broker.displayName} moved 1 ${order.productName}; player kept $${gross - cut}.`);
}

function resolveSupplierDrop() {
  const supplier = content.suppliers.suppliers.find((item) => item.preferredDistrictId === state.selectedDistrictId) || content.suppliers.suppliers[0];
  const stock = supplier.catalog.find((item) => item.definitionType === "product") || supplier.catalog[0];
  if (state.cash < stock.price) {
    state.telemetry.cashBottlenecks += 1;
    log("supplier", `${supplier.displayName} quote is $${stock.price}; cash is short.`);
    return;
  }

  state.cash -= stock.price;
  addInventory(stock.definitionId, 2);
  log("supplier", `${supplier.displayName} dropped 2 ${productById(stock.definitionId).displayName}.`);
}

function launderCash() {
  const amount = Math.min(300, state.cash);
  if (amount < 100) {
    state.telemetry.cashBottlenecks += 1;
    log("ledger", "Need at least $100 cash to move funds through a front.");
    return;
  }

  state.cash -= amount;
  const clean = Math.floor(amount * 0.85);
  state.account += clean;
  log("ledger", `Moved $${clean} into account after business fees.`);
}

function runCommand(commandLine) {
  const [command, ...args] = commandLine.trim().split(/\s+/).filter(Boolean);
  if (!command) {
    return;
  }

  const output = debugCommands[command] ? debugCommands[command](args) : `unknown_command ${command}`;
  log("debug", `> ${commandLine}\n${output}`);
  render();
}

const debugCommands = {
  nh_help: () => Object.keys(debugCommands).sort().join("\n"),
  nh_set_cash: ([amount]) => setNumber("cash", amount, "cash"),
  nh_set_account: ([amount]) => setNumber("account", amount, "account"),
  nh_set_wanted: ([level]) => setNumber("wanted", level, "wanted"),
  nh_set_rank: ([rankId]) => {
    state.rank = rankId || state.rank;
    return `rank=${state.rank}`;
  },
  nh_give_item: ([itemId, quantity]) => {
    if (!itemId || !positiveInt(quantity)) {
      return "usage: nh_give_item <itemId> <quantity>";
    }
    addInventory(itemId, Number(quantity));
    return `${itemId}=${state.inventory[itemId]}`;
  },
  nh_spawn_product: ([productId, quality, quantity]) => {
    if (!productId || !quality || !positiveInt(quantity)) {
      return "usage: nh_spawn_product <productId> <quality> <quantity>";
    }
    addInventory(productId, Number(quantity));
    return `spawned=${productId}:${quality}:${quantity}`;
  },
  nh_generate_order: ([customerId]) => {
    if (customerId) {
      state.knownCustomers.add(customerId);
    }
    generateOrders();
    return `orders=${state.orders.length}`;
  },
  nh_unlock_customer: ([customerId]) => {
    if (!customerId) {
      return "usage: nh_unlock_customer <customerId>";
    }
    state.knownCustomers.add(customerId);
    return `customer_unlocked=${customerId}`;
  },
  nh_set_relationship: ([customerId, value]) => {
    if (!customerId || Number.isNaN(Number(value))) {
      return "usage: nh_set_relationship <customerId> <value>";
    }
    state.knownCustomers.add(customerId);
    return `relationship=${customerId}:${Math.max(0, Math.min(1, Number(value)))}`;
  },
  nh_weather: ([weatherId]) => `weather=${weatherId || "clear"}`,
  nh_apply_effect: ([effectId]) => `effect=${effectId || "none"}`,
  nh_buy_property: ([propertyId]) => `property_owned=${propertyId || "unknown"}`,
  nh_buy_vehicle: ([vehicleId]) => `vehicle_owned=${vehicleId || "unknown"}`,
  nh_save: ([slot = "autosave"]) => {
    localStorage.setItem(`neonharbor.${slot}`, JSON.stringify(serializeState()));
    return `saved=${slot}`;
  },
  nh_load: ([slot = "autosave"]) => {
    const saved = localStorage.getItem(`neonharbor.${slot}`);
    if (!saved) {
      return "slot_not_found";
    }
    hydrateState(JSON.parse(saved));
    return `loaded=${slot}`;
  },
  nh_reload_data: () => {
    init();
    return "reload_started";
  }
};

function setNumber(key, value, label) {
  if (!positiveInt(value, true)) {
    return `usage: nh_set_${label} <amount>`;
  }
  state[key] = Number(value);
  return `${label}=${state[key]}`;
}

function render() {
  if (!content.districts) {
    return;
  }

  const district = selectedDistrict();
  $("subtitle").textContent = `${district.displayName} | Day ${state.day} | ${district.identity}`;
  $("cashMeter").textContent = `$${state.cash} cash`;
  $("accountMeter").textContent = `$${state.account} account`;
  $("wantedMeter").textContent = `Wanted ${state.wanted}`;
  $("rankMeter").textContent = state.rank;
  renderMap();
  renderScene();
  renderOrders();
  renderInventory();
  renderTelemetry();
  renderAssets();
  renderLog();
}

function renderMap() {
  const map = $("districtMap");
  map.innerHTML = "";
  const districts = content.districts.districts;
  const minX = Math.min(...districts.map((district) => firstCoordinate(district).x));
  const maxX = Math.max(...districts.map((district) => firstCoordinate(district).x));
  const minY = Math.min(...districts.map((district) => firstCoordinate(district).y));
  const maxY = Math.max(...districts.map((district) => firstCoordinate(district).y));

  for (const district of districts) {
    const coord = firstCoordinate(district);
    const left = scale(coord.x, minX, maxX, 5, 78);
    const top = scale(coord.y, minY, maxY, 12, 76);
    const node = document.createElement("button");
    node.type = "button";
    node.className = `district-node ${district.id === state.selectedDistrictId ? "active" : ""} ${district.unlockCondition?.alwaysUnlocked ? "" : "locked"}`;
    node.style.left = `${left}%`;
    node.style.top = `${top}%`;
    node.innerHTML = `<strong>${district.displayName}</strong><br><span>Pressure ${Math.round(district.basePolicePressure * 100)}%</span>`;
    node.addEventListener("click", () => {
      state.selectedDistrictId = district.id;
      log("map", `Selected ${district.displayName}.`);
      render();
    });
    map.appendChild(node);
  }
}

function renderScene() {
  const district = selectedDistrict();
  const asset = pickEnvironmentAsset(district);
  $("scene").innerHTML = `
    <img src="${asset}" alt="${district.displayName} scene">
    <div class="scene-copy">
      <h2>${district.displayName}</h2>
      <p>${district.identity}</p>
      <div>
        <span class="tag">${district.customerIds.length} customers</span>
        <span class="tag">${district.supplierIds.length} suppliers</span>
        <span class="tag">${district.deadDropCandidates.length} dead drops</span>
      </div>
      <p class="muted">Rival influence ${Math.round(district.rivalInfluence * 100)}%. Police pressure ${Math.round(district.basePolicePressure * 100)}%.</p>
    </div>
  `;
}

function renderOrders() {
  $("orders").innerHTML = state.orders.length
    ? state.orders.map((order) => `
      <article class="order">
        <strong>${order.customerName}</strong>
        <span>${order.unitCount} ${order.productName} | Budget $${order.budget}</span>
        <p class="muted">${order.districtId} | attention risk ${Math.round(order.risk * 100)}%</p>
      </article>
    `).join("")
    : `<p class="muted">No active orders. Generate new windows or unlock customers.</p>`;
}

function renderInventory() {
  const rows = Object.entries(state.inventory)
    .filter(([, quantity]) => quantity > 0)
    .map(([productId, quantity]) => {
      const product = productById(productId);
      const value = Math.round(product.baseValue * (qualityMultiplier[product.defaultQuality] || 1));
      return `<div class="inventory-row"><strong>${product.displayName}</strong><span>${quantity} units | est. $${value}/unit</span></div>`;
    });
  $("inventory").innerHTML = rows.join("") || `<p class="muted">No stocked Neon Goods yet.</p>`;
}

function renderTelemetry() {
  $("telemetry").innerHTML = Object.entries(state.telemetry).map(([key, value]) => `
    <div class="metric"><b>${value}</b><span>${labelize(key)}</span></div>
  `).join("");
}

function renderAssets() {
  const allAssets = [...assets.environment, ...assets.characters].slice(0, 4);
  $("assetStrip").innerHTML = allAssets.map((asset) => {
    return `<img src="${asset.src}" alt="${asset.title || asset.id || "Neon Harbor asset"}">`;
  }).join("");
}

function renderLog() {
  $("consoleLog").textContent = state.log.slice(-16).join("\n");
}

function addInventory(productId, quantity) {
  state.inventory[productId] = (state.inventory[productId] || 0) + quantity;
}

function removeInventory(productId, quantity) {
  state.inventory[productId] = Math.max(0, (state.inventory[productId] || 0) - quantity);
}

function selectedDistrict() {
  return content.districts.districts.find((district) => district.id === state.selectedDistrictId) || content.districts.districts[0];
}

function firstProductForDistrict() {
  const customer = content.customers.customers.find((item) => selectedDistrict().customerIds.includes(item.id));
  return productById(customer?.productAffinityIds?.[0] || "bloom_seafoam");
}

function productById(productId) {
  return content.products.products.find((product) => product.id === productId) || {
    id: productId,
    displayName: productId,
    baseValue: 25,
    defaultQuality: "Standard",
    startingEffectIds: []
  };
}

function firstCoordinate(district) {
  return district.properties?.[0]?.coordinate ||
    district.vendors?.[0]?.coordinate ||
    district.deadDropCandidates?.[0]?.coordinate ||
    { x: 0, y: 0 };
}

function scale(value, min, max, outMin, outMax) {
  if (max === min) {
    return (outMin + outMax) / 2;
  }
  return outMin + ((value - min) / (max - min)) * (outMax - outMin);
}

function pickEnvironmentAsset(district) {
  const match = assets.environment.find((asset) => asset.tags?.includes(district.id)) || assets.environment[0];
  return match?.src || "./assets/environment/district-backdrop.svg";
}

function positiveInt(value, allowZero = false) {
  const number = Number(value);
  return Number.isInteger(number) && (allowZero ? number >= 0 : number > 0);
}

function labelize(value) {
  return value.replace(/([A-Z])/g, " $1").replace(/^./, (first) => first.toUpperCase());
}

function log(channel, message) {
  state.log.push(`[${channel}] ${message}`);
}

function serializeState() {
  return {
    ...state,
    knownCustomers: [...state.knownCustomers],
    hiredBrokers: [...state.hiredBrokers]
  };
}

function hydrateState(saved) {
  Object.assign(state, saved);
  state.knownCustomers = new Set(saved.knownCustomers || []);
  state.hiredBrokers = new Set(saved.hiredBrokers || []);
}
