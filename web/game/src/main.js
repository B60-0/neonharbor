import * as THREE from "three";
import { calculateUnitValue, launderingPreview, saleOutcome } from "./systems/economy-design.js";
import { createDebugCommands } from "./systems/debug-commands.js";
import { chooseWeather, weatherVisualParams } from "./systems/weather-design.js";

const DATA = {
  products: "../../data/products.json",
  customers: "../../data/customers.json",
  districts: "../../data/districts.json",
  brokers: "../../data/brokers.json",
  suppliers: "../../data/suppliers.json",
  effects: "../../data/effects.json",
  buildings: "./assets/buildings/building-definitions.json",
  vehicles: "./assets/vehicles/vehicle-definitions.json",
  npcs: "./assets/npcs/npc-definitions.json",
  props: "./assets/props/prop-definitions.json",
  audio: "./assets/audio/audio-cues.json"
};

const keys = new Set();
const pointer = { locked: false, yaw: 0, pitch: 0 };
const clock = new THREE.Clock();
const interactables = [];
const npcs = [];
const cars = [];
const debugLines = [];

let content;
let renderer;
let scene;
let camera;
let player;
let activeVehicle = null;
let nearestInteractable = null;
let phoneTab = "orders";
let debugRegistry;

const game = {
  day: 1,
  minute: 8 * 60,
  districtId: "rust_quay",
  cash: 320,
  account: 0,
  wanted: 0,
  rank: "Drifter I",
  inventory: { bloom_seafoam: 6 },
  orders: [],
  knownCustomers: new Set(["mira_ash", "cust_ollie_park", "cust_reed_mallow", "cust_tansy_cho"]),
  hiredBrokers: new Set(),
  telemetry: {
    sales: 0,
    failedSales: 0,
    ordersGenerated: 0,
    policeEncounters: 0,
    rivalEvents: 0,
    employeeBlocked: 0,
    stationThroughput: 0,
    cashBottlenecks: 0,
    npcInteractions: 0,
    vehicleEntries: 0
  }
};

const dom = {
  canvas: document.getElementById("game"),
  boot: document.getElementById("boot"),
  start: document.getElementById("startGame"),
  cash: document.getElementById("cash"),
  account: document.getElementById("account"),
  wanted: document.getElementById("wanted"),
  rank: document.getElementById("rank"),
  objectiveTitle: document.getElementById("objectiveTitle"),
  objectiveText: document.getElementById("objectiveText"),
  prompt: document.getElementById("prompt"),
  minimap: document.getElementById("minimap"),
  phone: document.getElementById("phone"),
  phoneBody: document.getElementById("phoneBody"),
  closePhone: document.getElementById("closePhone"),
  debugPanel: document.getElementById("debugPanel"),
  debugForm: document.getElementById("debugForm"),
  debugInput: document.getElementById("debugInput"),
  debugLog: document.getElementById("debugLog")
};

boot();

async function boot() {
  content = Object.fromEntries(await Promise.all(Object.entries(DATA).map(async ([key, url]) => {
    const response = await fetch(url);
    return [key, await response.json()];
  })));

  setupThree();
  setupDebug();
  buildWorld();
  generateOrders();
  bindInput();
  updateHud();
  animate();
  window.__NEON_HARBOR_READY = {
    districts: content.districts.districts.length,
    npcs: npcs.length,
    cars: cars.length
  };
}

function setupDebug() {
  debugRegistry = createDebugCommands({
    state: game,
    saveKeyPrefix: "neonharbor.3d",
    generateOrder: (customerId) => {
      const customer = content.customers.customers.find((item) => item.id === customerId) || content.customers.customers[0];
      const order = createOrder(customer, game.orders.length);
      game.orders.push(order);
      game.telemetry.ordersGenerated += 1;
      return { success: true, message: `order=${order.id}` };
    },
    reloadData: () => ({ success: true, message: "reload_data=refresh_page" })
  });
}

function setupThree() {
  renderer = new THREE.WebGLRenderer({ canvas: dom.canvas, antialias: true, preserveDrawingBuffer: true });
  renderer.setPixelRatio(Math.min(window.devicePixelRatio || 1, 2));
  renderer.setSize(window.innerWidth, window.innerHeight);
  renderer.shadowMap.enabled = true;
  renderer.setClearColor(0x05070a, 1);

  scene = new THREE.Scene();
  scene.fog = new THREE.FogExp2(0x071019, 0.012);

  camera = new THREE.PerspectiveCamera(72, window.innerWidth / window.innerHeight, 0.1, 900);
  player = {
    position: new THREE.Vector3(0, 1.75, 18),
    velocity: new THREE.Vector3(),
    radius: 0.7,
    speed: 10,
    inCarSpeed: 28
  };

  const hemi = new THREE.HemisphereLight(0xa6dbff, 0x10151d, 1.3);
  scene.add(hemi);

  const moon = new THREE.DirectionalLight(0xaee7ff, 1.5);
  moon.position.set(-20, 40, 18);
  moon.castShadow = true;
  moon.shadow.mapSize.width = 2048;
  moon.shadow.mapSize.height = 2048;
  scene.add(moon);

  window.addEventListener("resize", () => {
    camera.aspect = window.innerWidth / window.innerHeight;
    camera.updateProjectionMatrix();
    renderer.setSize(window.innerWidth, window.innerHeight);
  });
}

function buildWorld() {
  const ground = new THREE.Mesh(
    new THREE.PlaneGeometry(520, 260, 24, 12),
    new THREE.MeshStandardMaterial({ color: 0x101821, roughness: 0.92, metalness: 0.06 })
  );
  ground.rotation.x = -Math.PI / 2;
  ground.receiveShadow = true;
  scene.add(ground);

  addWater();
  addRoads();
  addDistricts();
  addProps();
  addSafehouse();
  addNPCs();
  addCars();
  applyWeather();
  addWeather();
}

function addWater() {
  const water = new THREE.Mesh(
    new THREE.PlaneGeometry(520, 44),
    new THREE.MeshStandardMaterial({ color: 0x06384c, roughness: 0.38, metalness: 0.35, transparent: true, opacity: 0.88 })
  );
  water.rotation.x = -Math.PI / 2;
  water.position.set(0, 0.02, -84);
  scene.add(water);
}

function applyWeather() {
  const profile = chooseWeather(game.day, game.districtId);
  const visual = weatherVisualParams(profile.id);
  scene.fog = new THREE.FogExp2(colorHex(visual.fogTint), visual.fogDensity);
  renderer.setClearColor(colorHex(visual.skyTint), 1);
  return visual;
}

function addRoads() {
  const roadMat = new THREE.MeshStandardMaterial({ color: 0x161b21, roughness: 0.85 });
  for (let z = -45; z <= 48; z += 31) {
    const road = new THREE.Mesh(new THREE.BoxGeometry(500, 0.08, 7), roadMat);
    road.position.set(0, 0.04, z);
    scene.add(road);
  }
  for (let x = -190; x <= 190; x += 38) {
    const road = new THREE.Mesh(new THREE.BoxGeometry(6, 0.09, 150), roadMat);
    road.position.set(x, 0.05, -4);
    scene.add(road);
  }
}

function addDistricts() {
  const districts = content.districts.districts;
  districts.forEach((district, districtIndex) => {
    const origin = districtOrigin(districtIndex);
    const archetypes = content.buildings.buildings.filter((building) => building.districtId === district.id);
    const count = Math.max(8, archetypes.length || 10 + districtIndex * 2);
    for (let i = 0; i < count; i += 1) {
      const archetype = archetypes[i % Math.max(1, archetypes.length)];
      const row = Math.floor(i / 5);
      const col = i % 5;
      const width = archetype ? archetype.footprint.width * 3 : 8 + ((i + districtIndex) % 3) * 3;
      const depth = archetype ? archetype.footprint.depth * 3 : 8 + ((i * 2) % 4) * 2;
      const height = archetype ? archetype.height : 8 + ((i * 7 + districtIndex) % 9) * 3;
      const x = origin.x + col * 18 - 36;
      const z = origin.z + row * 24 - 18;
      addBuilding(x, z, width, depth, height, district, i, archetype);
    }
    addDistrictSign(origin.x - 46, origin.z - 40, district.displayName);
  });
}

function addBuilding(x, z, width, depth, height, district, index, archetype) {
  const palette = [0x173549, 0x432547, 0x293b28, 0x49351c, 0x25364a, 0x3c2732];
  const facade = archetype?.facadeColors?.[0] ? colorHex(archetype.facadeColors[0]) : palette[index % palette.length];
  const body = new THREE.Mesh(
    new THREE.BoxGeometry(width, height, depth),
    new THREE.MeshStandardMaterial({ color: facade, roughness: 0.72, metalness: 0.08 })
  );
  body.position.set(x, height / 2, z);
  body.castShadow = true;
  body.receiveShadow = true;
  scene.add(body);

  const neon = new THREE.Mesh(
    new THREE.BoxGeometry(width * 0.74, 0.18, 0.12),
    new THREE.MeshBasicMaterial({ color: colorHex(archetype?.signage?.colors?.[0] || (index % 2 ? "#ff5f9c" : "#38d7ff")) })
  );
  neon.position.set(x, Math.max(2.4, height * 0.55), z + depth / 2 + 0.08);
  scene.add(neon);

  if (index % 4 === 0) {
    addInteractable({
      id: `door.${district.id}.${index}`,
      label: archetype?.displayName || `${district.displayName} lobby`,
      type: archetype?.interactableType || "door",
      position: new THREE.Vector3(x, 1.2, z + depth / 2 + 1.4),
      radius: 3,
      action: () => message(`You check ${district.displayName} postings. Nothing urgent.`)
    });
  }
}

function addDistrictSign(x, z, label) {
  const post = new THREE.Mesh(new THREE.BoxGeometry(0.6, 5, 0.6), new THREE.MeshStandardMaterial({ color: 0x2a3540 }));
  post.position.set(x, 2.5, z);
  scene.add(post);

  const sign = new THREE.Mesh(new THREE.BoxGeometry(10, 2.6, 0.4), new THREE.MeshBasicMaterial({ color: 0xff5f9c }));
  sign.position.set(x, 5.2, z);
  scene.add(sign);

  addInteractable({
    id: `sign.${label.toLowerCase().replace(/\s+/g, "_")}`,
    label,
    type: "district",
    position: new THREE.Vector3(x, 1.2, z),
    radius: 5,
    action: () => {
      const district = content.districts.districts.find((item) => item.displayName === label);
      if (district) {
        game.districtId = district.id;
      }
      message(`Now tracking ${label}.`);
    }
  });
}

function addSafehouse() {
  const group = new THREE.Group();
  const base = new THREE.Mesh(new THREE.BoxGeometry(14, 5, 12), new THREE.MeshStandardMaterial({ color: 0x19364a, roughness: 0.8 }));
  base.position.y = 2.5;
  group.add(base);
  const roof = new THREE.Mesh(new THREE.BoxGeometry(16, 1.2, 13), new THREE.MeshStandardMaterial({ color: 0x0b1118, roughness: 0.7 }));
  roof.position.y = 5.6;
  group.add(roof);
  const door = new THREE.Mesh(new THREE.BoxGeometry(2, 3, 0.2), new THREE.MeshBasicMaterial({ color: 0xffd166 }));
  door.position.set(0, 1.5, 6.1);
  group.add(door);
  group.position.set(-18, 0, 18);
  scene.add(group);

  addInteractable({
    id: "prop_tide_motel_room",
    label: "Tide Motel Room",
    type: "safehouse",
    position: new THREE.Vector3(-18, 1.2, 25),
    radius: 5,
    action: () => {
      addInventory("bloom_seafoam", 2);
      game.telemetry.stationThroughput += 2;
      message("Safehouse station produced 2 Seafoam Bloom.");
    }
  });
}

function addProps() {
  const propDefs = content.props.props;
  content.districts.districts.forEach((district, districtIndex) => {
    const origin = districtOrigin(districtIndex);
    const districtProps = propDefs.filter((prop) => prop.placementTags?.includes(district.id)).slice(0, 8);
    districtProps.forEach((prop, index) => {
      const x = origin.x - 48 + (index % 4) * 28;
      const z = origin.z + 42 + Math.floor(index / 4) * 14;
      addPropMesh(prop, x, z);
    });
  });
}

function addPropMesh(prop, x, z) {
  const dims = prop.dimensions || { width: 1, depth: 1, height: 1 };
  const material = new THREE.MeshStandardMaterial({ color: colorHex(prop.colors?.[0] || "#607d8b"), roughness: 0.72, metalness: 0.08 });
  let mesh;
  if (prop.category === "streetlight") {
    const group = new THREE.Group();
    const pole = new THREE.Mesh(new THREE.CylinderGeometry(0.08, 0.1, dims.height, 8), material);
    pole.position.y = dims.height / 2;
    group.add(pole);
    const lamp = new THREE.Mesh(new THREE.SphereGeometry(0.28, 10, 10), new THREE.MeshBasicMaterial({ color: colorHex(prop.colors?.[2] || "#7dd3fc") }));
    lamp.position.y = dims.height;
    group.add(lamp);
    mesh = group;
  } else {
    mesh = new THREE.Mesh(new THREE.BoxGeometry(dims.width, dims.height, dims.depth), material);
    mesh.position.y = dims.height / 2;
  }
  mesh.position.x = x;
  mesh.position.z = z;
  scene.add(mesh);

  if (prop.interactableHints?.length) {
    addInteractable({
      id: prop.id,
      label: prop.displayName,
      type: prop.category,
      position: new THREE.Vector3(x, 1, z),
      radius: 2.5,
      action: () => message(`${prop.displayName}: ${prop.interactableHints[0].replaceAll("_", " ")}.`)
    });
  }
}

function addNPCs() {
  const sourceNpcs = content.npcs.npcs.slice(0, 20);
  sourceNpcs.forEach((npcDef, index) => {
    const districtId = normalizeDistrictId(npcDef.districtId);
    const districtIndex = content.districts.districts.findIndex((district) => district.id === districtId);
    const origin = districtOrigin(Math.max(0, districtIndex));
    const npc = createNPC(npcDef, index);
    npc.position.set(origin.x - 28 + (index % 8) * 8, 0, origin.z + 24 + Math.floor(index / 8) * 7);
    npc.userData.base = npc.position.clone();
    npc.userData.phase = index * 0.7;
    scene.add(npc);
    npcs.push(npc);
    addInteractable({
      id: npcDef.id,
      label: npcDef.displayName,
      type: "npc",
      position: npc.position,
      radius: 3.5,
      action: () => interactNPC(npcDef)
    });
  });
}

function createNPC(npcDef, index) {
  const group = new THREE.Group();
  const colors = [npcDef.outfit?.primaryColor, npcDef.outfit?.secondaryColor, npcDef.outfit?.accentColor]
    .filter(Boolean)
    .map(colorHex);
  const body = new THREE.Mesh(
    new THREE.CapsuleGeometry(0.42, 1.2, 4, 8),
    new THREE.MeshStandardMaterial({ color: colors[index % colors.length], roughness: 0.65 })
  );
  body.position.y = 1.25;
  body.castShadow = true;
  group.add(body);
  const head = new THREE.Mesh(new THREE.SphereGeometry(0.34, 12, 12), new THREE.MeshStandardMaterial({ color: 0xf3c7a2 }));
  head.position.y = 2.22;
  group.add(head);
  group.userData.npc = npcDef;
  return group;
}

function addCars() {
  const vehicleDefs = content.vehicles.vehicles.slice(0, 9);
  vehicleDefs.forEach((vehicle, index) => {
    const districtIndex = content.districts.districts.findIndex((district) => district.id === vehicle.spawnDistrictId);
    const origin = districtOrigin(Math.max(0, districtIndex));
    const x = origin.x + ((index % 3) - 1) * 15;
    const z = origin.z - 33 + Math.floor(index / 3) * 12;
    const car = createCar(colorHex(vehicle.color), vehicle.class);
    car.position.set(x, 0.55, z);
    car.userData = { id: vehicle.id, displayName: vehicle.displayName, speed: vehicle.speed / 10, handling: vehicle.handling, routeCenter: new THREE.Vector3(x, 0.55, z), t: Math.random() * 100 };
    scene.add(car);
    cars.push(car);
    addInteractable({
      id: vehicle.id,
      label: vehicle.displayName,
      type: "vehicle",
      position: car.position,
      radius: 4,
      action: () => enterVehicle(car)
    });
  });
}

function createCar(color, vehicleClass = "car") {
  const group = new THREE.Group();
  const isVan = vehicleClass.includes("van") || vehicleClass.includes("truck");
  const body = new THREE.Mesh(new THREE.BoxGeometry(isVan ? 5.2 : 4.4, isVan ? 1.8 : 1.1, isVan ? 8.4 : 7), new THREE.MeshStandardMaterial({ color, roughness: 0.48, metalness: 0.2 }));
  body.position.y = 0.7;
  body.castShadow = true;
  group.add(body);
  const cabin = new THREE.Mesh(new THREE.BoxGeometry(3.2, 1.2, 2.8), new THREE.MeshStandardMaterial({ color: 0x111821, roughness: 0.25, metalness: 0.35 }));
  cabin.position.set(0, 1.55, -0.6);
  group.add(cabin);
  const light = new THREE.Mesh(new THREE.BoxGeometry(3.4, 0.18, 0.12), new THREE.MeshBasicMaterial({ color: 0xffffff }));
  light.position.set(0, 0.85, 3.56);
  group.add(light);
  return group;
}

function addWeather() {
  const rainMat = new THREE.LineBasicMaterial({ color: 0x8fdfff, transparent: true, opacity: 0.24 });
  const geo = new THREE.BufferGeometry();
  const points = [];
  for (let i = 0; i < 420; i += 1) {
    const x = randomRange(-240, 240);
    const y = randomRange(5, 52);
    const z = randomRange(-115, 105);
    points.push(x, y, z, x + 0.4, y - 2.8, z + 0.2);
  }
  geo.setAttribute("position", new THREE.Float32BufferAttribute(points, 3));
  scene.add(new THREE.LineSegments(geo, rainMat));
}

function bindInput() {
  dom.start.addEventListener("click", () => {
    dom.boot.classList.add("hidden");
    dom.canvas.requestPointerLock();
  });
  dom.canvas.addEventListener("click", () => dom.canvas.requestPointerLock());

  document.addEventListener("pointerlockchange", () => {
    pointer.locked = document.pointerLockElement === dom.canvas;
  });
  document.addEventListener("mousemove", (event) => {
    if (!pointer.locked) return;
    pointer.yaw -= event.movementX * 0.0022;
    pointer.pitch = clamp(pointer.pitch - event.movementY * 0.002, -1.25, 1.25);
  });
  document.addEventListener("keydown", (event) => {
    keys.add(event.code);
    if (event.code === "KeyE") interact();
    if (event.code === "KeyF") exitVehicle();
    if (event.code === "KeyP" || event.code === "KeyM") togglePhone(event.code === "KeyM" ? "map" : phoneTab);
    if (event.code === "Backquote") toggleDebug();
    if (event.code === "Escape") {
      dom.phone.classList.add("hidden");
      dom.debugPanel.classList.add("hidden");
    }
  });
  document.addEventListener("keyup", (event) => keys.delete(event.code));

  dom.closePhone.addEventListener("click", () => dom.phone.classList.add("hidden"));
  document.querySelectorAll("[data-phone-tab]").forEach((button) => {
    button.addEventListener("click", () => renderPhone(button.dataset.phoneTab));
  });
  dom.debugForm.addEventListener("submit", (event) => {
    event.preventDefault();
    runDebug(dom.debugInput.value);
  });
}

function animate() {
  const dt = Math.min(0.05, clock.getDelta());
  updatePlayer(dt);
  updateNPCs(dt);
  updateCars(dt);
  updateCamera();
  findNearest();
  updateHud();
  renderMinimap();
  renderer.render(scene, camera);
  requestAnimationFrame(animate);
}

function updatePlayer(dt) {
  if (activeVehicle) {
    updateVehicleControl(dt);
    player.position.copy(activeVehicle.position).add(new THREE.Vector3(0, 2.2, -1.5).applyAxisAngle(new THREE.Vector3(0, 1, 0), activeVehicle.rotation.y));
    return;
  }

  const forward = new THREE.Vector3(Math.sin(pointer.yaw), 0, Math.cos(pointer.yaw));
  const right = new THREE.Vector3(forward.z, 0, -forward.x);
  const move = new THREE.Vector3();
  if (keys.has("KeyW")) move.add(forward);
  if (keys.has("KeyS")) move.sub(forward);
  if (keys.has("KeyD")) move.add(right);
  if (keys.has("KeyA")) move.sub(right);
  if (move.lengthSq() > 0) move.normalize();
  const speed = keys.has("ShiftLeft") ? player.speed * 1.65 : player.speed;
  player.position.addScaledVector(move, speed * dt);
  player.position.x = clamp(player.position.x, -245, 245);
  player.position.z = clamp(player.position.z, -115, 110);
}

function updateVehicleControl(dt) {
  const turn = (keys.has("KeyA") ? 1 : 0) + (keys.has("KeyD") ? -1 : 0);
  const throttle = (keys.has("KeyW") ? 1 : 0) + (keys.has("KeyS") ? -0.55 : 0);
  activeVehicle.rotation.y += turn * dt * 2.2;
  const forward = new THREE.Vector3(Math.sin(activeVehicle.rotation.y), 0, Math.cos(activeVehicle.rotation.y));
  activeVehicle.position.addScaledVector(forward, throttle * player.inCarSpeed * dt);
}

function updateNPCs(dt) {
  npcs.forEach((npc, index) => {
    npc.userData.phase += dt;
    npc.position.x = npc.userData.base.x + Math.sin(npc.userData.phase) * 1.2;
    npc.position.z = npc.userData.base.z + Math.cos(npc.userData.phase * 0.7) * 1.2;
    npc.rotation.y += dt * (0.35 + index * 0.005);
  });
}

function updateCars(dt) {
  cars.forEach((car) => {
    if (car === activeVehicle) return;
    car.userData.t += dt * car.userData.speed;
    const radius = 16;
    car.position.x = car.userData.routeCenter.x + Math.sin(car.userData.t) * radius;
    car.position.z = car.userData.routeCenter.z + Math.cos(car.userData.t) * radius;
    car.rotation.y = car.userData.t + Math.PI / 2;
  });
}

function updateCamera() {
  camera.rotation.order = "YXZ";
  camera.rotation.y = pointer.yaw;
  camera.rotation.x = pointer.pitch;
  camera.position.copy(player.position);
}

function findNearest() {
  nearestInteractable = null;
  let best = Infinity;
  for (const item of interactables) {
    const distance = player.position.distanceTo(item.position);
    if (distance < item.radius && distance < best) {
      best = distance;
      nearestInteractable = item;
    }
  }
}

function updateHud() {
  dom.cash.textContent = `$${game.cash}`;
  dom.account.textContent = `$${game.account} acct`;
  dom.wanted.textContent = `Wanted ${game.wanted}`;
  dom.rank.textContent = game.rank;
  const district = districtById(game.districtId);
  dom.objectiveTitle.textContent = activeVehicle ? "Driving" : district.displayName;
  dom.objectiveText.textContent = activeVehicle
    ? "WASD to drive, F to exit. Follow the minimap to customers."
    : `${game.orders.length} active orders. P phone, M map, E interact, \` console.`;
  if (nearestInteractable) {
    dom.prompt.textContent = `E - ${nearestInteractable.label}`;
    dom.prompt.classList.remove("hidden");
  } else {
    dom.prompt.classList.add("hidden");
  }
  if (!dom.phone.classList.contains("hidden")) renderPhone(phoneTab);
}

function renderMinimap() {
  const ctx = dom.minimap.getContext("2d");
  ctx.clearRect(0, 0, 180, 180);
  ctx.fillStyle = "rgba(6, 12, 18, 0.86)";
  ctx.fillRect(0, 0, 180, 180);
  ctx.strokeStyle = "rgba(56, 215, 255, 0.25)";
  for (let i = 0; i <= 180; i += 30) {
    ctx.beginPath();
    ctx.moveTo(i, 0);
    ctx.lineTo(i, 180);
    ctx.moveTo(0, i);
    ctx.lineTo(180, i);
    ctx.stroke();
  }
  drawMiniPoint(ctx, player.position, "#a8f060", 5);
  for (const npc of npcs) drawMiniPoint(ctx, npc.position, "#ffd166", 2);
  for (const car of cars) drawMiniPoint(ctx, car.position, "#ff5f9c", 3);
}

function drawMiniPoint(ctx, position, color, size) {
  const x = 90 + position.x * 0.34;
  const y = 90 + position.z * 0.58;
  ctx.fillStyle = color;
  ctx.beginPath();
  ctx.arc(x, y, size, 0, Math.PI * 2);
  ctx.fill();
}

function interact() {
  if (!nearestInteractable) {
    return;
  }
  nearestInteractable.action();
  game.telemetry.npcInteractions += nearestInteractable.type === "npc" ? 1 : 0;
}

function interactNPC(npcDef) {
  const districtId = normalizeDistrictId(npcDef.districtId);
  const customers = content.customers.customers.filter((customer) => customer.districtId === districtId);
  const customer = customers[Math.abs(stableHash(npcDef.id)) % Math.max(1, customers.length)] || content.customers.customers[0];
  game.knownCustomers.add(customer.id);
  const order = game.orders.find((item) => item.customerId === customer.id) || createOrder(customer, 0);
  const available = game.inventory[order.productId] || 0;
  if (available >= order.unitCount) {
    const product = productById(order.productId);
    const unitValue = calculateUnitValue(product, product.defaultQuality, effectsForProduct(product));
    const outcome = saleOutcome(
      { ...order, units: order.unitCount, unitValue, effects: effectsForProduct(product), risk: customer.policeCallChance },
      { units: available, product, quality: product.defaultQuality },
      `${game.day}:${customer.id}`
    );
    game.inventory[order.productId] = outcome.remainingInventory;
    game.cash += Math.max(order.budget, outcome.subtotal);
    game.telemetry.sales += 1;
    game.orders = game.orders.filter((item) => item.id !== order.id);
    if (outcome.flagged) {
      game.wanted += 1;
      game.telemetry.policeEncounters += 1;
    }
    const bark = npcDef.dialogueBarks?.[game.telemetry.npcInteractions % npcDef.dialogueBarks.length] || "Good to see you.";
    message(`${npcDef.displayName}: "${bark}" Sale completed for $${Math.max(order.budget, outcome.subtotal)}.`);
  } else {
    game.telemetry.failedSales += 1;
    message(`${customer.displayName}: "Ping me when you have ${productById(order.productId).displayName}."`);
  }
}

function enterVehicle(car) {
  activeVehicle = car;
  game.telemetry.vehicleEntries += 1;
  message("Vehicle entered. Press F to exit.");
}

function exitVehicle() {
  if (!activeVehicle) return;
  player.position.copy(activeVehicle.position).add(new THREE.Vector3(3, 1.75, 0));
  activeVehicle = null;
  message("Back on foot.");
}

function togglePhone(tab = phoneTab) {
  dom.phone.classList.toggle("hidden");
  if (!dom.phone.classList.contains("hidden")) renderPhone(tab);
}

function renderPhone(tab) {
  phoneTab = tab;
  if (tab === "orders") {
    dom.phoneBody.innerHTML = game.orders.map((order) => `
      <article class="phone-card">
        <strong>${order.customerName}</strong>
        <span>${order.unitCount} ${productById(order.productId).displayName} | $${order.budget}</span>
      </article>
    `).join("") || `<p>No active orders.</p>`;
  } else if (tab === "inventory") {
    dom.phoneBody.innerHTML = Object.entries(game.inventory).map(([id, count]) => `
      <article class="phone-card"><strong>${productById(id).displayName}</strong><span>${count} units</span></article>
    `).join("");
  } else if (tab === "map") {
    dom.phoneBody.innerHTML = content.districts.districts.map((district) => `
      <article class="phone-card"><strong>${district.displayName}</strong><span>${district.identity}</span></article>
    `).join("");
  } else {
    dom.phoneBody.innerHTML = Object.entries(game.telemetry).map(([key, value]) => `
      <article class="phone-card"><strong>${labelize(key)}</strong><span>${value}</span></article>
    `).join("");
  }
}

function toggleDebug() {
  dom.debugPanel.classList.toggle("hidden");
  if (!dom.debugPanel.classList.contains("hidden")) {
    dom.debugInput.focus();
  }
}

function runDebug(line) {
  const result = debugRegistry.execute(line);
  debugLines.push(`> ${line}\n${result.message}`);
  dom.debugLog.textContent = debugLines.slice(-12).join("\n");
}

function generateOrders() {
  game.orders = content.customers.customers
    .filter((customer) => game.knownCustomers.has(customer.id))
    .slice(0, 5)
    .map(createOrder);
  game.telemetry.ordersGenerated += game.orders.length;
}

function createOrder(customer, index) {
  const productId = customer.productAffinityIds[index % customer.productAffinityIds.length] || "bloom_seafoam";
  return {
    id: `${customer.id}.${game.day}.${index}`,
    customerId: customer.id,
    customerName: customer.displayName,
    productId,
    unitCount: 1 + (index % 2),
    budget: customer.baseBudget + index * 10,
    districtId: customer.districtId
  };
}

function addInteractable(item) {
  interactables.push(item);
}

function districtById(id) {
  return content.districts.districts.find((district) => district.id === id) || content.districts.districts[0];
}

function productById(id) {
  return content.products.products.find((product) => product.id === id) || { id, displayName: id, baseValue: 25 };
}

function districtOrigin(index) {
  const x = -180 + (index % 4) * 120;
  const z = -34 + Math.floor(index / 4) * 76;
  return { x, z };
}

function giveItem(id, count, messageText) {
  const amount = Math.max(1, Number(count) || 1);
  game.inventory[id] = (game.inventory[id] || 0) + amount;
  return messageText || `${id}=${game.inventory[id]}`;
}

function setNumber(key, value) {
  const next = Math.max(0, Number(value) || 0);
  game[key] = next;
  return `${key}=${next}`;
}

function launderPlayerCash() {
  const preview = launderingPreview(Math.min(300, game.cash));
  if (preview.dirtyCash <= 0) {
    game.telemetry.cashBottlenecks += 1;
    return "cash_short";
  }
  game.cash -= preview.dirtyCash;
  game.account += preview.cleanCash;
  return `accounted $${preview.cleanCash}`;
}

function message(text) {
  dom.objectiveText.textContent = text;
}

function serialize() {
  return {
    ...game,
    knownCustomers: [...game.knownCustomers],
    hiredBrokers: [...game.hiredBrokers]
  };
}

function hydrate(saved) {
  Object.assign(game, saved);
  game.knownCustomers = new Set(saved.knownCustomers || []);
  game.hiredBrokers = new Set(saved.hiredBrokers || []);
}

function effectsForProduct(product) {
  const ids = product.startingEffectIds || [];
  return ids.map((id) => content.effects.effects.find((effect) => effect.id === id)).filter(Boolean);
}

function normalizeDistrictId(value) {
  return String(value || "").replaceAll("-", "_");
}

function stableHash(value) {
  let hash = 0;
  for (let i = 0; i < value.length; i += 1) {
    hash = Math.imul(hash ^ value.charCodeAt(i), 16777619);
  }
  return hash;
}

function colorHex(value) {
  if (typeof value === "number") return value;
  return Number.parseInt(String(value || "#38d7ff").replace("#", ""), 16);
}

function labelize(value) {
  return value.replace(/([A-Z])/g, " $1").replace(/^./, (first) => first.toUpperCase());
}

function randomRange(min, max) {
  return min + Math.random() * (max - min);
}

function clamp(value, min, max) {
  return Math.max(min, Math.min(max, value));
}
