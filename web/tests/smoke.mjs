import { readFile } from "node:fs/promises";
import { existsSync } from "node:fs";
import { join, resolve } from "node:path";

const root = resolve(import.meta.dirname, "../..");

const requiredFiles = [
  "web/index.html",
  "web/styles.css",
  "web/src/app.js",
  "web/server.mjs",
  "web/game/index.html",
  "web/game/styles.css",
  "web/game/src/main.js",
  "web/assets/environment/manifest.json",
  "web/assets/characters/manifest.json",
  "web/game/assets/vehicles/vehicle-definitions.json",
  "web/game/assets/npcs/npc-definitions.json",
  "web/game/assets/buildings/building-definitions.json",
  "web/game/assets/props/prop-definitions.json",
  "web/game/assets/audio/audio-cues.json",
  "data/products.json",
  "data/customers.json",
  "data/districts.json"
];

for (const file of requiredFiles) {
  assert(existsSync(join(root, file)), `Missing ${file}`);
}

const [products, customers, districts, environment, characters] = await Promise.all([
  readJson("data/products.json"),
  readJson("data/customers.json"),
  readJson("data/districts.json"),
  readJson("web/assets/environment/manifest.json"),
  readJson("web/assets/characters/manifest.json")
]);
const [vehicles, npcs, buildings, props, audio] = await Promise.all([
  readJson("web/game/assets/vehicles/vehicle-definitions.json"),
  readJson("web/game/assets/npcs/npc-definitions.json"),
  readJson("web/game/assets/buildings/building-definitions.json"),
  readJson("web/game/assets/props/prop-definitions.json"),
  readJson("web/game/assets/audio/audio-cues.json")
]);

assert(products.products.length >= 1, "Expected product data.");
assert(customers.customers.length >= 1, "Expected customer data.");
assert(districts.districts.length >= 1, "Expected district data.");
assert(environment.length >= 6, "Expected environment asset pack.");
assert(characters.length >= 6, "Expected character asset pack.");
assert(vehicles.vehicles.length >= 8, "Expected vehicle pack.");
assert(npcs.npcs.length >= 20, "Expected NPC pack.");
assert(buildings.buildings.length >= 24, "Expected building pack.");
assert(props.props.length >= 24, "Expected prop pack.");
assert(audio.cues.length >= 24, "Expected audio cue pack.");

for (const asset of [...environment.map((item) => ["environment", item]), ...characters.map((item) => ["characters", item])]) {
  const [folder, item] = asset;
  assert(item.id && item.file && item.title, `Incomplete ${folder} asset entry.`);
  assert(existsSync(join(root, "web/assets", folder, item.file)), `Missing ${folder}/${item.file}`);
}

const app = await readFile(join(root, "web/src/app.js"), "utf8");
const game = await readFile(join(root, "web/game/src/main.js"), "utf8");
for (const command of [
  "nh_help",
  "nh_set_cash",
  "nh_set_account",
  "nh_give_item",
  "nh_spawn_product",
  "nh_generate_order",
  "nh_save",
  "nh_load"
]) {
  assert(app.includes(command), `Missing command ${command}`);
  assert(game.includes(command) || game.includes("createDebugCommands"), `Missing game command ${command}`);
}

const gameHtml = await readFile(join(root, "web/game/index.html"), "utf8");
assert(gameHtml.includes("three"), "Game page should load Three.js.");
assert(gameHtml.includes("canvas id=\"game\""), "Game page should include the 3D canvas.");

console.log("web smoke passed");

async function readJson(file) {
  return JSON.parse(await readFile(join(root, file), "utf8"));
}

function assert(condition, message) {
  if (!condition) {
    throw new Error(message);
  }
}
