
# Neon Harbor - Product Requirements Document and Multi-Agent Build Plan

**Document version:** 1.0  
**Prepared for:** A from-scratch standalone game/app build  
**Working title:** Neon Harbor  
**Target build style:** Open-world first-person management sim with crafting, logistics, NPC demand, automation, vehicles, enforcement pressure, rival faction pressure, and optional co-op.  
**Important boundary:** Neon Harbor should preserve the *systems shape* of the reference game category while using original IP, original city, original names, original UI text, original art, original characters, original dialogue, and purely fictional product/crafting content. Do not implement real-world drug recipes, real chemistry, or actionable real-world contraband instructions.

---

## 1. Executive summary

Neon Harbor is a standalone first-person open-world logistics and management game. The player arrives in a decaying neon-lit port city with no money, no inventory, and no trusted contacts. Through exploration, social networking, fictional product crafting, delivery, pricing, relationship building, and increasingly automated production, the player grows from a street-level operator into a citywide underground distributor.

The core experience is a combination of tactile moment-to-moment play and expanding systems management. Early play is hands-on: walk around, gather supplies, produce low-volume fictional goods, meet customers, make direct deliveries, and avoid enforcement. Midgame shifts toward structured production: rent properties, buy stations, stock storage, hire workers, recruit brokers, manage suppliers, drive cargo, and tune product effects for individual customer preferences. Endgame becomes an optimization and territory game: automate multi-step production lines, route products across districts, launder cash through front businesses, defend market share from a rival syndicate, and decide whether to negotiate, compete, or eliminate rival influence.

The game must support a deep data-driven architecture. Products, effects, fictional ingredients, recipes, customers, suppliers, brokers, employees, properties, businesses, vehicles, weather, police rules, and rival faction events should all be authored as data definitions with stable IDs. This allows Codex or separate implementation agents to build the app piece by piece without hard-coding core content.

---

## 2. Product vision

### 2.1 One-sentence pitch

Build an open-world first-person underground logistics empire in a rain-slick neon harbor city by producing fictional goods, serving NPC demand, automating properties, outsmarting law enforcement, and competing with a rival syndicate.

### 2.2 Player promise

The player should always feel that each small manual task can eventually become part of a larger machine. Walking deliveries become vehicle routes. Direct sales become broker networks. Manual station work becomes employee automation. Cash piles become banked funds through front businesses. Local customers become district control. Production recipes become a strategic puzzle of effects, quality, price, risk, and preference matching.

### 2.3 Design pillars

1. **Tactile first-person management:** Every system begins as something the player can physically do in the world.
2. **Automation as progression:** Employees, brokers, suppliers, vehicles, and properties turn repetitive actions into management decisions.
3. **Fictional recipe puzzle:** Mixing is a deterministic effect-transformation game, not a real recipe system.
4. **NPC demand simulation:** Customers are data-driven agents with budgets, schedules, product preferences, quality standards, and risk behavior.
5. **Pressure without pure punishment:** Police, rivals, curfews, searches, and checkpoints add risk, but the player should be able to plan around them.
6. **Original world/IP:** Neon Harbor must not copy names, map layouts, dialogue, art, models, or UI text from another title.
7. **Buildable by independent agents:** The codebase must expose clear contracts so separate agents can implement systems in parallel.

---

## 3. Scope and target platform

### 3.1 Recommended engine and language

Default recommendation: **Unity with C#** for a first-person 3D city game, vehicles, interactable world objects, and future co-op support. The PRD is written to be engine-aware but system-oriented. If another engine is chosen, keep the data contracts and subsystem responsibilities intact.

### 3.2 Target platforms

- Primary: Windows PC.
- Secondary: Steam Deck-friendly controls if performance allows.
- Future: Linux, macOS, or console ports only after the PC vertical slice is stable.

### 3.3 Game modes

- Single-player: required.
- Online co-op: planned V1/V2, but all systems should be designed with host-authoritative state from the start.
- Mod support: not the current goal, but data-driven content is required for maintainability.

### 3.4 Content rating and safety posture

Neon Harbor is a mature fictional crime-management game. Products are imaginary contraband consumables called **Neon Goods**. No real drug names, no real chemical instructions, no real-world production steps, and no real medical claims should appear in gameplay content.

---

## 4. Feature parity target in original terms

Neon Harbor should include the following feature categories:

| Reference feature category | Neon Harbor feature target |
|---|---|
| Open-world city | Neon Harbor, a multi-district port city with unlockable districts. |
| First-person movement | Walk, sprint, crouch, interact, carry items, enter vehicles, hide. |
| Production | Fictional product chains with stations, timers, inputs, quality, and outputs. |
| Mixing | Fictional additives transform product effects and value. |
| Product manager | Phone app for product listings, prices, effects, quality, addictiveness/risk, and favorites. |
| Customers | NPC customers with unlocks, samples, budgets, schedules, quality standards, effect preferences, and police-call chance. |
| Dealers | Renamed as brokers; they sell supplied inventory to assigned customers for a cut. |
| Suppliers | Renamed as vendors; they provide seeds, spores, kits, and fictional materials through messages/dead drops. |
| Employees | Cleaners, growers, handlers, chemists/technicians to automate property tasks. |
| Properties | Rent/buy production spaces with buildable tiles, water/power, loading bays, employee caps, temperature. |
| Businesses | Front businesses used for laundering cash into account balance; also small buildable areas. |
| Money | Cash, account balance, weekly deposit cap, laundering queues, net worth. |
| Vehicles | Purchasable vehicles with speed, cargo slots, trunk storage, ownership, and future customization. |
| Police | Patrols, searches, checkpoints, wanted levels, curfew, confiscation, fines, chase behavior. |
| Rival faction | The Blacklight Syndicate competes for customers, ambushes, steals drops, and offers truce/tribute. |
| Weather/events | Clear, overcast, fog, light rain, heavy rain, lightning; effects on visibility, NPC behavior, and sales. |
| Side activities | Trash-for-cash, pawn shop, pickpocketing minigame, gambling, graffiti influence, ATM/vending vandalism. |
| Co-op | Host-authoritative shared save, synced inventories, timers, vehicles, NPC orders, police state. |

---

## 5. Core gameplay loop

```text
Explore Neon Harbor
  -> meet contacts and unlock customers
  -> buy or scavenge fictional supplies
  -> produce base Neon Goods
  -> improve quality or wait for refinement
  -> mix with fictional additives for effects and value
  -> package products
  -> sell directly, stock brokers, or assign deliveries
  -> earn cash
  -> deposit limited cash or launder through fronts
  -> buy stations, properties, vehicles, workers, and businesses
  -> expand to new districts and products
  -> manage police, curfews, checkpoints, and rival pressure
```

The player should be able to answer three questions at any time:

1. What product should I make next?
2. Who wants it and when?
3. What bottleneck should I remove next?

---

## 6. MVP, V1, and full release scope

### 6.1 MVP vertical slice

The MVP should include one playable district, one safehouse/property, one base product line, one fictional additive/mixing loop, direct sales, a simple phone, three to five customers, one supplier, one broker, basic police suspicion, cash/account balances, a save system, and debug commands.

MVP acceptance: a player can start a new save, acquire inputs, produce an item, mix it, package it, sell it to an unlocked customer, earn cash, deposit some cash, buy an upgrade, save, reload, and continue.

### 6.2 V1 feature-complete target

V1 should include six districts, four product categories, 45+ customers, six brokers, four suppliers, employees, properties, businesses, vehicles, full police states, weather, side activities, and a rival faction arc.

### 6.3 Post-launch candidates

- Full co-op polish.
- More districts.
- More vehicles and vehicle customization.
- Deeper home/property decoration.
- More rival factions.
- Seasonal events.
- Legal business passive-income layer.
- Steam Workshop or external content packs.

---

## 7. World and districts

### 7.1 City premise

Neon Harbor is a fictional coastal city built around an old port, elevated rail lines, shuttered factories, nightlife blocks, and wealthy waterfront towers. Districts unlock as rank, contacts, and story pressure increase.

### 7.2 District table

| District | Unlock stage | Customer standard | Police pressure | Identity |
|---|---|---|---|---|
| Rust Quay | Tutorial / Rank 1 | Very Low to Low | Low | Motel row, pawn shop, cheap convenience store, first safehouse. |
| Lantern Row | Early | Low | Low-medium | Apartments, diners, old retail, first broker expansion. |
| Glass Market | Mid | Moderate | Medium | Downtown shops, legal vendors, auto dealer, first fronts. |
| Tideworks | Mid-late | Moderate | Medium-high | Industrial docks, warehouses, supplier routes, large properties. |
| Coral Heights | Late | High | High | Wealthy residential, larger budgets, higher standards. |
| Skyline Pier | Endgame | High to Very High | Very High | Premium customers, rival HQ pressure, final territory play. |
| Storm Drains | Special | Contextual | Low patrol, high environmental risk | Hidden cool-temperature property and traversal shortcuts. |

### 7.3 District requirements

Each district must define:

- Unlock condition.
- Ambient NPC routes.
- Police patrol density and checkpoint schedules.
- Rival influence value.
- Customer list and standards.
- Broker contact.
- Supplier or vendor access if any.
- Stash/dead-drop candidates.
- At least one vendor or side activity.
- At least one discovery collectible or graffiti zone.

---

## 8. Progression system

### 8.1 Rank bands

Use five tiers per rank band. Rank names are original:

| Band | Tiers | Function |
|---|---:|---|
| Drifter | I-V | Tutorial, first property, basic crop line, bags. |
| Runner | I-V | Lantern Row, jars, early additives, better tools. |
| Mixer | I-V | Mixing stations, second product category, first broker. |
| Fixer | I-V | Downtown, suppliers, employees, packaging upgrades. |
| Operator | I-V | Businesses, vehicles, larger properties. |
| Captain | I-V | Docks, advanced production, brick packaging. |
| Architect | I-V | Multi-station automation, employee caps, improved suppliers. |
| Mogul | I-V | Coral Heights, high-standard customers, laundering expansion. |
| Baron | I-V | Skyline Pier, rival finale path, premium product chain. |
| Harbor King | repeatable | Endgame prestige, cosmetic unlocks, challenge scaling. |

### 8.2 XP sources

- Completing direct sales.
- Unlocking new customers through samples.
- Discovering new mixes.
- Completing supplier orders.
- Escaping wanted states.
- Graffiti/territory actions.
- Opening new properties/businesses.
- Finishing story milestones.
- Solving production bottlenecks/tutorial goals.

### 8.3 Unlock pacing

Do not unlock every system at once. The intended progression is:

1. Direct production and selling.
2. Packaging and product listings.
3. Customer preferences.
4. Suppliers and dead drops.
5. Mixing.
6. Brokers.
7. Properties and furniture placement.
8. Employees and automation.
9. Vehicles.
10. Businesses/laundering.
11. Advanced police/rival systems.
12. Endgame territory control.

---

## 9. Player, camera, and interaction requirements

### 9.1 Player controller

Required features:

- First-person movement.
- Walk, sprint, crouch.
- Jump, mantle optional.
- Stamina optional for sprinting.
- Interact raycast with prompt.
- Hold-to-interact support.
- Carry item/object support.
- Enter/exit vehicle.
- Hide in valid hiding spots.
- Open phone UI.
- Hotbar item use.
- Basic health state and respawn/hospital flow.

### 9.2 Interaction model

All interactables implement a common contract:

```csharp
public interface IInteractable
{
    string InteractionLabel { get; }
    bool CanInteract(PlayerContext player);
    void Interact(PlayerContext player);
}
```

The interaction system must support vendors, containers, stations, NPCs, vehicles, doors, ATMs, dead drops, furniture, beds, hiding spots, and pickup items.

---

## 10. Inventory, items, and containers

### 10.1 Inventory rules

- Player starts with limited inventory slots.
- Items can stack up to item-defined limits.
- Containers have slot counts and optional accepted item filters.
- Product packages are item containers with embedded metadata.
- Cash is both a currency value and a physical stack item for storage/net worth display.
- Vehicle trunks are containers.
- Broker inventories are containers.
- Station input/output slots are containers with rules.

### 10.2 Item categories

| Category | Examples |
|---|---|
| Supply | Seeds, grow medium, starter kits, fictional additives, station fuels. |
| Product | Base Neon Goods, mixed variants, packaged units. |
| Package | Pouch, jar, crate. |
| Tool | Trimmer, watering can, grabber, spray bottle, skateboard. |
| Station | Mixer, grow pod, packaging bench, press, dryer, oven, cauldron-like fictional processor. |
| Furniture | Bed, locker, shelf, table, light, display cabinet. |
| Currency | Cash stack. |
| Valuables | Pawnable objects. |
| Equipment | Cosmetic clothing, non-realistic weapons if included. |

### 10.3 Product metadata

Every product item must persist:

- Product definition ID.
- Variant name.
- Quality tier.
- Effects list.
- Addictiveness/risk score.
- Base value and calculated value.
- Ingredient/additive history.
- Package type and contained units.
- Created timestamp.

---

## 11. Fictional product system

### 11.1 Product categories

Neon Harbor includes four fictional product families. These are game objects only, not real substances.

| Product family | Gameplay role | Production style |
|---|---|---|
| Bloom Goods | First product, crop-like, accessible, quality improves with care and drying. | Seeds/kits, grow pods, water, growth timer, harvest, optional drying. |
| Spark Goods | Second product, lab-station product, higher value/risk, relies on supplier kits. | Fictional precursor kit, processor station, timed station minigame. |
| Spore Goods | Third product, temperature-sensitive, cooler property advantages. | Spores, substrate trays, humidity/temp management, harvest cycles. |
| Velvet Goods | Late-game advanced product, multi-stage premium chain. | Rare plant starter, drying/refinement, advanced station, high-end packaging. |

### 11.2 Product definitions

Initial product examples:

| Product ID | Display name | Family | Base value | Default quality | Unlock |
|---|---|---|---:|---|---|
| bloom_seafoam | Seafoam Bloom | Bloom | 35 | Standard | Drifter II |
| bloom_emberleaf | Emberleaf Bloom | Bloom | 45 | Standard | Drifter V |
| bloom_nightmint | Nightmint Bloom | Bloom | 60 | Standard | Runner III |
| spark_bluecoil | Bluecoil Spark | Spark | 80 | Standard | Mixer I |
| spark_staticglass | Staticglass Spark | Spark | 110 | Standard | Fixer III |
| spore_mooncap | Mooncap Spore | Spore | 95 | Standard | Operator I |
| spore_wisp | Wisp Spore | Spore | 130 | Standard | Captain I |
| velvet_tide | Tide Velvet | Velvet | 175 | Standard | Baron I |

### 11.3 Product lifecycle

```text
Supply input
  -> raw production material
  -> base product
  -> quality adjustment
  -> mixed variant
  -> package
  -> listed product
  -> direct sale / broker inventory / storage
```

### 11.4 Product Manager app

The phone Product Manager must show:

- Product name and variant name.
- Family.
- Quality.
- Effects.
- Addictiveness/risk score.
- Suggested price.
- Asking price.
- Whether listed for direct sales.
- Favorite/pinned toggle.
- Created/known recipes.
- Inventory count by location.

The player can edit asking price, toggle listing, rename variants if allowed, pin favorites, and inspect effect history.

---

## 12. Quality system

### 12.1 Quality tiers

| Tier | Internal score | Customer meaning |
|---|---:|---|
| Trash | 0.00 | May satisfy only very-low-standard customers. |
| Poor | 0.25 | Early low-budget fallback. |
| Standard | 0.50 | Normal baseline. |
| Premium | 0.75 | Satisfies high-standard customers. |
| Pristine | 1.00 | Endgame quality; gives strong bonus. |

### 12.2 Quality calculation

Quality is derived from:

- Product family baseline.
- Input quality.
- Station tier.
- Player minigame performance.
- Growth additive bonuses or penalties.
- Drying/refinement time.
- Temperature/humidity fit.
- Employee skill if automated.

Suggested formula:

```text
qualityScore = baseQuality
             + inputBonus
             + stationBonus
             + careBonus
             + refinementBonus
             - speedPenalty
             - neglectPenalty
```

Clamp the result to 0.0-1.0 and map to the nearest quality tier.

### 12.3 Customer quality bonus

If product quality exceeds a customer's standard, sale value and relationship gain may increase. Suggested tuning: +15% sale bonus per tier above standard, capped at +60%.

---

## 13. Mixing and effect system

### 13.1 Design intent

Mixing is a deterministic puzzle. Fictional additives transform a product's existing effects, then add their own effect if possible. The order of additives matters. The player discovers profitable combinations and customer-specific combinations through experimentation.

### 13.2 Effect list

| Effect ID | Display name | Value modifier | Gameplay notes |
|---|---|---:|---|
| rush | Rush | +8 | Popular with active/nightlife customers. |
| calm | Calm | +8 | Popular with homebody customers. |
| focus | Focus | +10 | Popular with workers/students. |
| munch | Snacky | +6 | Comedy effect; common preference. |
| fog | Foggy | +7 | Risky but profitable for some customers. |
| glow | Glow | +12 | Visually obvious; may increase police suspicion if consumed nearby. |
| float | Floaty | +14 | High-value surreal effect. |
| tiny | Tiny | +14 | Comedy effect, rare. |
| spark | Electric | +12 | Movement/stat flavor. |
| mirror | Mirrorface | +16 | Late-game oddity. |
| slip | Slippery | +9 | Comic physical effect. |
| spice | Spicy | +11 | Midgame effect. |
| zen | Zen | +13 | High-demand calm variant. |
| eerie | Eerie | +15 | High value, higher risk. |
| bounce | Bouncy | +12 | Movement effect. |
| static | Static | +10 | Visual/audio effect. |

### 13.3 Fictional additive table

| Additive | Cost | Unlock | Base effect | Example transformations |
|---|---:|---|---|---|
| Zest Cola | 2 | Drifter II | Rush | Calm -> Slip; Fog -> Glow; Snacky -> Bounce. |
| Moon Banana | 2 | Drifter II | Mirrorface | Rush -> Focus; Fog -> Calm; Eerie -> Static. |
| Mint Tabs | 3 | Drifter III | Slip | Rush -> Eerie; Glow -> Fog; Snacky -> Floaty. |
| Star Donut | 3 | Drifter III | Snacky | Focus -> Zen; Floaty -> Slip; Tiny -> Rush. |
| Blue Rinse | 4 | Runner II | Static | Calm -> Glow; Focus -> Mirrorface; Spice -> Rush. |
| Cold Syrup | 5 | Runner III | Calm | Rush -> Snacky; Focus -> Zen; Tiny -> Eerie. |
| Grease Pop | 5 | Runner IV | Foggy | Rush -> Glow; Snacky -> Calm; Slip -> Static. |
| Bolt Drink | 6 | Mixer I | Bounce | Fog -> Rush; Zen -> Snacky; Glow -> Spark. |
| Motor Fizz | 6 | Mixer II | Slip | Rush -> Snacky; Eerie -> Floaty; Calm -> Static. |
| Mega Bean | 7 | Mixer III | Foggy | Focus -> Eerie; Calm -> Glow; Slip -> Static. |
| Chili Crisp | 7 | Mixer IV | Spicy | Bounce -> Rush; Snacky -> Eerie; Tiny -> Zen. |
| Copper Cell | 8 | Fixer I | Electric | Glow -> Mirrorface; Rush -> Static; Snacky -> Floaty. |
| Violet Drops | 8 | Fixer II | Mirrorface | Calm -> Eerie; Fog -> Zen; Glow -> Slip. |
| Thought Gum | 9 | Fixer III | Focus | Fog -> Rush; Static -> Zen; Eerie -> Glow. |
| Longface Taffy | 9 | Operator I | Eerie | Focus -> Electric; Mirrorface -> Zen; Tiny -> Rush. |
| Prism Salt | 10 | Captain I | Floaty | Spice -> Glow; Calm -> Tiny; Spark -> Mirrorface. |

### 13.4 Mixing algorithm

```csharp
ProductVariant ApplyAdditive(ProductVariant product, AdditiveDef additive)
{
    foreach (var rule in additive.ReplacementRules)
    {
        if (product.Effects.Contains(rule.From))
        {
            product.Effects.Remove(rule.From);
            product.Effects.Add(rule.To);
        }
    }

    if (!product.Effects.Contains(additive.BaseEffect)
        && product.Effects.Count < product.MaxEffects)
    {
        product.Effects.Add(additive.BaseEffect);
    }

    product.AdditiveHistory.Add(additive.Id);
    product.RecalculateValue();
    product.RecalculateRisk();
    return product;
}
```

### 13.5 Requirements

- Additive order must be preserved in product history.
- A product must support a configurable max effect count.
- Duplicate effects should be prevented unless a future rule explicitly permits stacking.
- Mixing must support manual player operation and employee automation.
- Mixed variants must be saved and displayed in the Product Manager.

---

## 14. Packaging system

| Package | Units contained | Unlock | Purpose |
|---|---:|---|---|
| Pouch | 1 | Drifter II | Precise direct sales and samples. |
| Jar | 5 | Drifter III | Efficient storage and mid-size orders. |
| Crate | 20 | Captain I | Bulk storage, broker restocking, net worth hoarding. |

Requirements:

- Packages stack up to a package-defined limit.
- Packages can be unpacked at the appropriate station.
- Brokers can internally split jars/crates for individual customer sales.
- Packaged item metadata must preserve product variant and quality.

---

## 15. Production stations

### 15.1 Core station types

| Station | Purpose | Operator |
|---|---|---|
| Grow Pod | Grows Bloom Goods. | Player/Grower. |
| Drying Rack | Improves Bloom/Velvet quality over time. | Player/Grower. |
| Mixing Bench MK1 | Applies one additive at a time. | Player/Technician. |
| Mixing Bench MK2 | Faster mixing; supports automation chains. | Player/Technician. |
| Packaging Bench | Creates pouches and jars. | Player/Handler. |
| Crate Press | Creates crates. | Player/Handler. |
| Spark Processor | Produces Spark Goods from fictional kits. | Player/Technician. |
| Spore Bed | Grows Spore Goods with temperature/humidity needs. | Player/Grower. |
| Velvet Kettle | Late-game fictional multi-stage processor. | Player/Technician. |
| Loading Bay | Transfer point for vehicles and handler routes. | Handler/Player. |

### 15.2 Station states

```text
Idle
  -> WaitingForInputs
  -> Ready
  -> Processing
  -> WaitingForOutputSpace
  -> Complete
  -> Blocked
```

### 15.3 Station acceptance criteria

- Stations expose input slots, output slots, duration, recipe ID, and operator role.
- Stations persist timers through save/load.
- Stations can be configured for output destination where applicable.
- Station UI shows missing inputs, remaining time, output, and automation status.

---

## 16. NPC system

### 16.1 NPC roles

| Role | Purpose |
|---|---|
| Customer | Buys products, generates orders, has preferences and risk behavior. |
| Broker | Sells supplied products to assigned customers for a cut. |
| Supplier | Provides production supplies through messages, drops, meetups, or delivery. |
| Shop owner | Sells legal or gray-market goods. |
| Employee | Automates property work. |
| Police officer | Patrols, searches, chases, arrests. |
| Rival goon | Applies territory pressure and event conflict. |
| Rival dealer | Competes for unclaimed customers. |
| Story contact | Gives tutorial, unlocks, and narrative events. |
| Ambient pedestrian | Background life, pickpocket target, witness behavior. |

### 16.2 NPC state machine

```text
Spawned
  -> Idle
  -> FollowingSchedule
  -> Interactable
  -> TransactionPending
  -> TransactionComplete
  -> Suspicious
  -> CallingPolice
  -> Fleeing
  -> Fighting
  -> UnavailableForDay
```

### 16.3 Customer data model

```json
{
  "id": "cust_rust_001",
  "displayName": "Mara Finch",
  "districtId": "rust_quay",
  "standard": "Low",
  "favoriteEffects": ["snacky", "calm", "glow"],
  "productAffinities": {
    "bloom": 0.8,
    "spark": -0.2,
    "spore": 0.4,
    "velvet": 0.1
  },
  "baseBudget": 220,
  "minOrdersPerWeek": 2,
  "maxOrdersPerWeek": 5,
  "orderTime": "19:30",
  "preferredDay": "Tuesday",
  "callPoliceChance": 0.25,
  "relationship": 0.0,
  "dependence": 0.0
}
```

### 16.4 Customer demand algorithm

```text
interest = max(customer.relationship, customer.dependence)
ordersPerWeek = lerp(minOrdersPerWeek, maxOrdersPerWeek, interest)
orderWindow = [orderTime, orderTime + 2 hours]
budget = baseBudget * playerRankBudgetMultiplier
```

An order can generate when the current time is inside the customer's order window, weekly order count is below the computed cap, the customer is unlocked, and no cooldown/blocked state exists.

### 16.5 Offer acceptance formula

```text
acceptanceScore = baseTrust
                + relationshipBonus
                + matchedFavoriteEffectBonus
                + qualityMeetsStandardBonus
                + productAffinityBonus
                - priceMarkupPenalty
                - currentRiskPenalty
```

Accepted sale results should update relationship, dependence, XP, cash, and product inventory. Rejected sales may reduce relationship and can create suspicion depending on context.

---

## 17. Initial customer roster

The first V1 roster should include at least 48 customers. The names below are placeholders and can be replaced, but each profile must keep stable IDs.

| ID | Name | District | Standard | Base budget | Favorite effects | Police chance |
|---|---|---|---|---:|---|---:|
| cust_rust_001 | Mara Finch | Rust Quay | Low | 220 | Snacky, Calm, Glow | 25% |
| cust_rust_002 | Dex Varo | Rust Quay | Very Low | 160 | Rush, Slip, Foggy | 38% |
| cust_rust_003 | Lila Moon | Rust Quay | Low | 240 | Focus, Zen, Snacky | 20% |
| cust_rust_004 | Oren Pike | Rust Quay | Very Low | 140 | Foggy, Eerie, Static | 45% |
| cust_rust_005 | Bea Kline | Rust Quay | Low | 260 | Glow, Rush, Bouncy | 30% |
| cust_rust_006 | Nico Slate | Rust Quay | Low | 200 | Calm, Snacky, Tiny | 15% |
| cust_rust_007 | Joss Marin | Rust Quay | Low | 280 | Focus, Rush, Electric | 22% |
| cust_rust_008 | Hal Rook | Rust Quay | Very Low | 130 | Foggy, Slip, Snacky | 50% |
| cust_lantern_001 | Inez Vale | Lantern Row | Low | 320 | Calm, Zen, Glow | 30% |
| cust_lantern_002 | Perry North | Lantern Row | Low | 300 | Rush, Electric, Focus | 34% |
| cust_lantern_003 | Mina Ford | Lantern Row | Low | 360 | Snacky, Tiny, Glow | 28% |
| cust_lantern_004 | Saul Vega | Lantern Row | Low | 390 | Focus, Static, Rush | 38% |
| cust_lantern_005 | Tasha Grove | Lantern Row | Moderate | 450 | Zen, Calm, Floaty | 25% |
| cust_lantern_006 | Remy Cross | Lantern Row | Low | 340 | Spicy, Rush, Bouncy | 42% |
| cust_lantern_007 | Mira Cobb | Lantern Row | Moderate | 470 | Glow, Mirrorface, Calm | 32% |
| cust_lantern_008 | Glen Wye | Lantern Row | Low | 310 | Foggy, Eerie, Snacky | 40% |
| cust_glass_001 | Aria Voss | Glass Market | Moderate | 680 | Focus, Zen, Mirrorface | 35% |
| cust_glass_002 | Nolan Quill | Glass Market | Moderate | 720 | Rush, Electric, Glow | 45% |
| cust_glass_003 | Tess Arden | Glass Market | Moderate | 650 | Calm, Floaty, Tiny | 32% |
| cust_glass_004 | Omar Lynx | Glass Market | Moderate | 790 | Spicy, Static, Rush | 50% |
| cust_glass_005 | Gwen Iris | Glass Market | Moderate | 700 | Glow, Zen, Focus | 30% |
| cust_glass_006 | Viktor Rue | Glass Market | Moderate | 840 | Eerie, Foggy, Mirrorface | 55% |
| cust_glass_007 | Penny Flux | Glass Market | Moderate | 620 | Snacky, Tiny, Bouncy | 28% |
| cust_glass_008 | Leo Wren | Glass Market | Moderate | 760 | Electric, Static, Focus | 40% |
| cust_tide_001 | Cass Harbor | Tideworks | Moderate | 900 | Rush, Spicy, Electric | 33% |
| cust_tide_002 | Bram Keel | Tideworks | Very Low | 620 | Foggy, Snacky, Slip | 50% |
| cust_tide_003 | Sera Holt | Tideworks | Moderate | 960 | Calm, Zen, Floaty | 22% |
| cust_tide_004 | Milo Crane | Tideworks | Moderate | 880 | Focus, Glow, Static | 35% |
| cust_tide_005 | Jana Reef | Tideworks | Moderate | 1040 | Eerie, Mirrorface, Tiny | 44% |
| cust_tide_006 | Cole Brant | Tideworks | Moderate | 930 | Rush, Bouncy, Spicy | 30% |
| cust_tide_007 | Vera Flint | Tideworks | High | 1180 | Zen, Focus, Glow | 42% |
| cust_tide_008 | Knox Lumen | Tideworks | Moderate | 870 | Foggy, Electric, Slip | 38% |
| cust_coral_001 | Celia Crest | Coral Heights | High | 1320 | Zen, Floaty, Mirrorface | 46% |
| cust_coral_002 | Dane Willow | Coral Heights | High | 1400 | Focus, Glow, Calm | 40% |
| cust_coral_003 | Isla Moreau | Coral Heights | High | 1260 | Tiny, Snacky, Glow | 52% |
| cust_coral_004 | Rafi Stone | Coral Heights | High | 1500 | Rush, Electric, Static | 48% |
| cust_coral_005 | Elowen Pratt | Coral Heights | High | 1380 | Eerie, Zen, Floaty | 36% |
| cust_coral_006 | Hugh Vale | Coral Heights | Very High | 1800 | Focus, Mirrorface, Glow | 44% |
| cust_coral_007 | Mina Lake | Coral Heights | High | 1420 | Calm, Tiny, Zen | 28% |
| cust_coral_008 | Otto Silver | Coral Heights | High | 1560 | Spicy, Rush, Electric | 50% |
| cust_sky_001 | Briar Sol | Skyline Pier | High | 1700 | Glow, Floaty, Zen | 40% |
| cust_sky_002 | Niles Arc | Skyline Pier | Very High | 2200 | Focus, Mirrorface, Static | 55% |
| cust_sky_003 | June Astra | Skyline Pier | High | 1800 | Calm, Tiny, Glow | 35% |
| cust_sky_004 | Calder Nine | Skyline Pier | Very High | 2400 | Eerie, Electric, Floaty | 60% |
| cust_sky_005 | Priya Lark | Skyline Pier | High | 1750 | Zen, Focus, Calm | 32% |
| cust_sky_006 | Sol Banks | Skyline Pier | Very High | 2600 | Mirrorface, Glow, Rush | 50% |
| cust_sky_007 | Elise Crow | Skyline Pier | High | 1900 | Tiny, Snacky, Floaty | 38% |
| cust_sky_008 | Rowan Knox | Skyline Pier | Very High | 2800 | Eerie, Static, Electric | 58% |

---

## 18. Brokers

Brokers are hireable NPCs who sell inventory supplied by the player. They are managed in the phone Broker app.

| Broker ID | Name | District | Hire cost | Cut | Customer cap | Inventory slots |
|---|---|---|---:|---:|---:|---:|
| broker_rust | Timo Lane | Rust Quay | 500 | 20% | 10 | 10 |
| broker_lantern | Nessa Park | Lantern Row | 1000 | 20% | 10 | 10 |
| broker_glass | Brigg Cole | Glass Market | 2000 | 20% | 10 | 10 |
| broker_tide | Jade Morrow | Tideworks | 3000 | 20% | 10 | 10 |
| broker_coral | Wei Arden | Coral Heights | 4000 | 20% | 10 | 10 |
| broker_sky | Leon Vale | Skyline Pier | 5000 | 20% | 10 | 10 |

Requirements:

- Brokers sell all supplied products, even if not listed for direct sale.
- Brokers can split jars/crates into smaller sale quantities internally.
- Brokers keep sale cash until collected.
- Brokers cannot be arrested in the baseline design, but rivals can attack them if hostility is high.
- Brokers can only sell to assigned and unlocked customers.
- Broker sales should simulate using customer demand, product affinity, quality, and price.

---

## 19. Suppliers and dead drops

Suppliers provide supply catalogs through messages. They unlock through contacts and relationship thresholds.

| Supplier ID | Name | Region | Catalog theme | Default drop area |
|---|---|---|---|---|
| sup_iris | Iris Dock | Rust Quay | Bloom starters and grow basics. | Behind Rust Hardware. |
| sup_marrow | Marrow Finch | Lantern Row | Spark kits and station inputs. | Warehouse side alley. |
| sup_spindle | Spindle Ray | Glass Market | Spore supplies and climate tools. | Under market overpass. |
| sup_orchid | Orchid Nine | Tideworks | Velvet starters and advanced materials. | Churchyard service gate. |

Dead-drop rules:

- Player orders through Messages.
- Default max order: 10 items.
- Prep time: 30 in-game minutes per item.
- Supplier sends a message and map marker when ready.
- Order generates supplier debt.
- Debt reduces order limit if unpaid.
- High supplier trust unlocks meetups.
- Maximum supplier trust unlocks delivery app access.

---

## 20. Employees and automation

Employees are hired from an employment contact and assigned to a property. Each needs a bed or locker and daily cash payment.

| Role | Hire cost | Daily cost | Assigned stations | Duties |
|---|---:|---:|---|---|
| Cleaner | 500-1000 | 100 | Trash can, cleanup zone | Collects trash, bags it, moves it to dumpster. |
| Grower | 1000-1500 | 200 | Grow pods, drying racks, spore beds, supply storage | Plants, waters, applies fictional additives, harvests, starts drying. |
| Handler | 1000 | 200 | Packaging bench, crate press, containers, loading bays | Moves items across up to five routes; handles packaging routes. |
| Technician | 2000 | 300 | Mixing benches, Spark Processor, Velvet Kettle | Runs station recipes with available inputs and output destinations. |

Employee requirements:

- Employees never create items from nothing.
- Employees need reachable input and output containers.
- Employees stop if unpaid, missing bed/locker, blocked, missing inputs, or output is full.
- Employee UI must show current task and error reason.
- Handler routes must have visible priority order.

---

## 21. Properties and businesses

### 21.1 Properties

| Property ID | Name | Price | District | Buildable size | Loading bays | Employee limit | Notes |
|---|---|---:|---|---:|---:|---:|---|
| prop_rv | Starter Van | Free | Outskirts | 32 tiles | 0 | 0 | Temporary tutorial base. |
| prop_drain | Drain Office | Free | Storm Drains | 179 tiles | 0 | 0 | Cool temp; useful for Spore Goods. |
| prop_motel | Tide Motel Room | 75 | Rust Quay | 94 tiles | 0 | 0 | First permanent room. |
| prop_shop | Old Print Shop | 800 | Rust Quay | 148 tiles | 0 | 1 | First employee-capable property. |
| prop_storage | Lockup Unit | 4000 | Rust Quay | 178 tiles | 1 | 3 | Early logistics base. |
| prop_bungalow | Lantern Bungalow | 6000 | Lantern Row | 398 tiles | 1 | 5 | Mid-size production base. |
| prop_barn | Rail Barn | 25000 | Old Rail | 1211 tiles | 2 | 10 | Large production property. |
| prop_warehouse | Tideworks Warehouse | 50000 | Tideworks | 1429 tiles | 2 | 12 | Industrial hub. |
| prop_manor | Coral Manor | 250000 | Coral Heights | 1753 tiles | 3 | 12 | Endgame property. |

### 21.2 Businesses / fronts

Front businesses launder cash into account balance. They do not generate passive income by default.

| Business ID | Name | Price | District | Buildable size | Max laundering | Time |
|---|---|---:|---|---:|---:|---:|
| biz_laundry | Neon Laundry | 4000 | Glass Market | 36 tiles | 2000 | 24 in-game hours |
| biz_mail | Harbor Mail | 10000 | Glass Market | 48 tiles | 4000 | 24 in-game hours |
| biz_wash | Prism Car Wash | 20000 | Glass Market | 47 tiles | 6000 | 24 in-game hours |
| biz_taco | Midnight Tacos | 50000 | Rust Quay | 78 tiles | 8000 | 24 in-game hours |

Requirements:

- Properties support build mode and furniture placement.
- Businesses support small buildable areas but no employee assignment by default.
- Some properties define temperature values that affect production speed/quality.
- Ownership, placed furniture, containers, station timers, employee assignments, and stored items must persist.

---

## 22. Money economy

### 22.1 Currency types

| Currency | Purpose |
|---|---|
| Cash | Earned from sales; used for suppliers, employees, gray-market vendors, fines, side activities. |
| Account balance | Used for legal vendors, vehicles, property purchases, furniture, clothing, and business purchases. |
| Net worth | Value of inventory, storage, cash, vehicles, businesses, and properties; used for achievements/progression. |

### 22.2 Deposit and laundering rules

- Cash sales produce physical cash/currency value.
- ATM deposits are capped at 10,000 per in-game week per player.
- Withdrawals do not reset or reduce the deposit cap.
- Businesses launder cash into account balance after 24 in-game hours.
- Cash being laundered is unavailable until complete.
- All purchased fronts together can process 20,000 per 24 in-game hours in baseline tuning.

---

## 23. Vehicles

Vehicles speed up movement and add cargo. They are purchased from **Harbor Auto** in Glass Market.

| Vehicle ID | Name | Price | Cargo slots | Speed rating | Top speed target |
|---|---|---:|---:|---:|---:|
| car_bucket | Rustbucket | 5000 | 5 | 1.5 | 53 km/h |
| car_van | Mule Van | 9000 | 16 | 2.2 | 86 km/h |
| car_bruiser | Breaker SUV | 12000 | 5 | 1.9 | 68 km/h |
| car_pickup | Dockhand Pickup | 15000 | 8 | 2.1 | 77 km/h |
| car_sedan | Night Hound | 25000 | 5 | 2.3 | 84 km/h |
| car_box | Hotbox Coupe | 30000 | 5 | 2.3 | 88 km/h |
| car_sprint | Cinder GT | 40000 | 4 | 2.5 | 93 km/h |

Required vehicle features:

- Ownership persistence.
- Enter/exit driver seat.
- Trunk/cargo inventory.
- Purchase UI.
- Spawn/parking rules.
- Checkpoint vehicle search integration.
- No fuel or collision damage in baseline.
- Future hooks for fuel, repairs, repainting, insurance, impound, and upgrades.

---

## 24. Police, checkpoints, and penalties

### 24.1 Police states

| State | Description |
|---|---|
| None | Normal patrol behavior. |
| Suspicious | Officer or witness is monitoring. |
| Investigating | Police have been alerted and move to last-known location. |
| Under Arrest | Police attempt to arrest without lethal force. |
| Wanted | Police chase and use non-lethal tools. |
| Dead or Alive | High-severity chase with armed response. |

### 24.2 Police triggers

- Dealing in public near witnesses or officers.
- Fleeing a search.
- Contraband found during body/vehicle search.
- Curfew violation.
- Pickpocket failure.
- Assault or weapon use.
- Rival/police event scripting.
- Vandalism of ATMs/vending machines.

### 24.3 Checkpoints

- Checkpoints appear at configured locations and times.
- Vehicle barriers require player to exit.
- Player receives body search.
- Vehicle cargo search follows.
- Player can hide one item during search.
- Found contraband triggers Under Arrest.

### 24.4 Evasion

- Outrun and break line of sight.
- Hide in dumpsters/shrubs/large cover when unseen.
- Reach owned property while out of sight.
- Use vehicle or skateboard.
- Wait out investigation timer.

### 24.5 Penalties

- Cash fines based on crimes committed.
- Confiscation of illegal items based on severity.
- Hospital bill if incapacitated.
- XP reward for escaping higher wanted states.

---

## 25. Rival faction: The Blacklight Syndicate

The Blacklight Syndicate is Neon Harbor's rival underground network. It has influence values by district, rival dealers, goons, ambush events, tribute demands, stolen drops, and a truce/hostility path.

### 25.1 Rival states

| State | Behavior |
|---|---|
| Dormant | Tutorial state; no attacks. |
| Watching | Rival dealer activity visible; no combat yet. |
| Offer Made | Player receives truce/tribute offer. |
| Truced | Rival stops attacks but limits territory and demands periodic product at a discount. |
| Hostile | Rival attacks brokers, ambushes player, steals drops, competes for customers. |
| Defeated | Endgame state; rival influence removed or greatly reduced. |

### 25.2 Rival influence

Influence rises when:

- Player ignores a district.
- Rival dealers serve unclaimed customers.
- Player misses tribute while truced.
- Player loses an ambush.

Influence falls when:

- Player unlocks customers in that district.
- Player tags graffiti/claims territory.
- Player defeats goons.
- Player disables rival dealer routes.
- Player completes story objectives.

---

## 26. Weather and world events

Weather types:

| Weather | Effects |
|---|---|
| Clear | Baseline. |
| Overcast | Darker clouds; slight mood shift. |
| Fog | Lower visibility; lower police sight distance. |
| Light rain | NPC umbrellas; wet surfaces; mild sales event. |
| Heavy rain | Strong rain visuals; wet areas; weather dialogue; sales bonus. |
| Lightning | Heavy rain plus thunder/lightning; rare event. |

Weather should be event-driven and persist for a duration. It may affect police visibility, customer generosity, footstep audio, NPC umbrellas, road handling, and ambience.

---

## 27. Side activities

Required side activities:

1. **Trash-for-cash:** Deposit trash bags at machines for small cash.
2. **Pickpocketing:** Crouch behind NPC, timing minigame, success gives item/cash, failure triggers reaction.
3. **Pawn shop:** Sell valuables.
4. **Casino/gambling:** Simple risk/reward minigame.
5. **Graffiti:** Claim territory, earn XP, reduce rival influence.
6. **Vending/ATM vandalism:** Can produce small reward but disables machine for a day and creates police risk.
7. **Collectibles/discoveries:** Map secrets, mix discoveries, district notes.

Pickpocket formula:

```text
greenZoneSize = baseGreenZone
              - itemValueDifficulty
              + playerSkillBonus
              + stealthBonus
```

---

## 28. Phone and UI apps

Required phone apps:

| App | Function |
|---|---|
| Messages | Customer orders, supplier ordering, story texts, broker notices. |
| Product Manager | Product variants, asking price, sale toggle, effects, quality, favorites. |
| Broker Board | Assign customers, view broker inventory/cash, collect broker earnings. |
| Map | Districts, markers, properties, dead drops, vehicles, vendors, checkpoints. |
| Property Manager | Ownership, furniture, employee assignment, station status. |
| Supplier App | Late unlock; direct deliveries and larger orders. |
| Business Ledger | Start/collect laundering queues. |
| Rank/Profile | XP, unlocks, net worth, achievements, stats. |
| Weather/News | Optional: current weather and local event hints. |

UI requirements:

- Keyboard/mouse first, controller-ready later.
- Clear error states and tooltips.
- No hidden automation failures.
- Phone should pause in single-player unless intentionally not paused.
- Co-op phone should not pause global time.

---

## 29. Co-op requirements

Design the code as host-authoritative from the start:

- Inventory transactions must be atomic.
- Station timers sync from host.
- Customer order generation must happen once per save/time window.
- Broker sales must be host-simulated.
- Vehicle ownership and cargo sync.
- Police state can be per-player, shared, or hybrid; define in settings.
- Save file stores all players, shared world, and property state.
- No duplicate item creation when two players interact with the same container.

MVP can be single-player, but system contracts should not assume a single player forever.

---

## 30. Data architecture

### 30.1 Registry-first content

All content should be loaded from data definitions with stable IDs:

```text
GameRegistry
  Effects
  Additives
  Products
  ProductFamilies
  Recipes
  Stations
  Packages
  Customers
  Brokers
  Suppliers
  Employees
  Vehicles
  Properties
  Businesses
  Districts
  PoliceRules
  WeatherEvents
  RivalEvents
```

### 30.2 Save rules

- Save IDs, not array indexes.
- Save schemaVersion on each major save section.
- Save unknown/missing content gracefully.
- Back up save before migrations.
- Transactional inventory operations.
- Deterministic random seeds for scheduled demand/events.

### 30.3 Example repository structure

```text
NeonHarbor/
  AGENTS.md
  README.md
  docs/
    PRD.md
    ARCHITECTURE.md
    DATA_SCHEMAS.md
    PROMPT_PACK.md
  src/
    NeonHarbor.Core/
    NeonHarbor.Gameplay/
    NeonHarbor.World/
    NeonHarbor.UI/
    NeonHarbor.Tests/
  data/
    effects.json
    additives.json
    products.json
    customers.json
    brokers.json
    suppliers.json
    employees.json
    vehicles.json
    properties.json
    businesses.json
    districts.json
    police.json
    weather.json
    rival.json
  unity/
    Assets/
```

---

## 31. Technical acceptance criteria

A feature is complete only when:

1. It has data definitions or strongly justified code definitions.
2. It persists through save/load if it affects game state.
3. It has at least one automated test, debug command, or deterministic test harness.
4. It exposes errors to the player or developer logs.
5. It does not require real-world recipe or chemistry knowledge.
6. It uses original names, assets, and UI copy.
7. It has minimal integration documentation.

---

## 32. Debug commands

Required debug commands:

- `nh_help`
- `nh_save`
- `nh_load <slot>`
- `nh_give_item <itemId> <quantity>`
- `nh_spawn_product <productId> <quality> <quantity>`
- `nh_apply_effect <effectId>`
- `nh_set_rank <rankId>`
- `nh_set_cash <amount>`
- `nh_set_account <amount>`
- `nh_unlock_customer <customerId>`
- `nh_set_relationship <customerId> <value>`
- `nh_generate_order <customerId>`
- `nh_set_wanted <level>`
- `nh_weather <weatherId>`
- `nh_buy_property <propertyId>`
- `nh_buy_vehicle <vehicleId>`
- `nh_reload_data`

---

## 33. Testing plan

### 33.1 Unit tests

- Registry load and validation.
- Stable ID lookup.
- Inventory add/remove/stack/split/merge.
- Product value calculation.
- Quality tier mapping.
- Mixing replacement order.
- Package/unpackage preservation.
- Customer demand generation.
- Sale acceptance formula.
- Broker sale simulation.
- Supplier dead-drop timing and debt.
- Employee task selection.
- Money deposit/laundering caps.
- Wanted level transitions.
- Save/load round trip.

### 33.2 Integration tests

- Complete tutorial loop.
- Produce -> mix -> package -> sell -> deposit -> save -> load.
- Broker assigned customer sale.
- Supplier order to ready drop.
- Employee route from storage to station to output.
- Police checkpoint with clean/contraband inventory.
- Rival influence increase/decrease.

### 33.3 Playtest metrics

- Time to first sale.
- Time to first property purchase.
- Time to first automation.
- Average cash bottleneck.
- Average order acceptance rate.
- Common failed employee tasks.
- Police encounter frequency.
- Rival event frequency.
- Inventory friction complaints.

---

## 34. Codex multi-agent build strategy

Use separate agents for isolated subsystems. Each agent should read `AGENTS.md`, the PRD, architecture docs, and any existing tests before editing. To reduce merge conflicts, each prompt below assigns primary paths and integration contracts.

Recommended workflow:

1. Agent 00 creates repo skeleton, shared contracts, docs, and test harness.
2. Agents 01-06 build foundation systems.
3. Agents 07-15 build economy, products, NPC demand, and production.
4. Agents 16-24 build automation, world pressure, vehicles, UI, and side systems.
5. Agents 25-30 build co-op readiness, content pack, QA, polish, and integration.

Each agent should submit a concise changelog, tests run, and unresolved questions.

---

# 35. Universal AGENTS.md generator prompt

Use this prompt in any new Codex/project chat when you want it to create a simple, universal `AGENTS.md` file:

> Create a concise, universal `AGENTS.md` for this repository. It should guide AI coding agents across chats without assuming a specific project. Include: mission, how to inspect the repo before editing, branch/change discipline, coding standards, test expectations, documentation expectations, safety/security rules, dependency rules, file ownership/merge rules for multi-agent work, commit summary format, and a short checklist agents must follow before handing off. Keep it practical, under 1200 words, and avoid project-specific claims unless they are clearly marked as placeholders. Output only the final `AGENTS.md` content.

---

# 36. Ready-to-use universal AGENTS.md template

```markdown
# AGENTS.md

## Mission
Build and maintain this repository with small, reviewable, well-tested changes. Preserve user intent, project architecture, and existing behavior unless the task explicitly asks for a change.

## First steps for every agent
1. Read this file.
2. Inspect the repository structure.
3. Read README, docs, package/build files, and relevant tests.
4. Identify the smallest safe change that satisfies the task.
5. Avoid touching unrelated files.

## Multi-agent file ownership
- Prefer isolated changes in the paths assigned by the task.
- Do not rewrite files likely owned by another active agent unless required.
- Shared contracts must be changed carefully and documented.
- If a change affects other agents, add a short note in `docs/integration-notes.md` or the task handoff.

## Coding standards
- Keep code simple, typed where possible, and readable.
- Prefer explicit names over clever abstractions.
- Validate inputs at boundaries.
- Keep side effects localized.
- Add comments only where they clarify non-obvious behavior.

## Testing
- Run the most relevant tests before handoff.
- Add or update tests for new behavior.
- If tests cannot run, explain why and provide the command that should be run.
- Do not claim success without evidence.

## Documentation
- Update docs when behavior, public APIs, data schemas, commands, or setup steps change.
- Keep examples current.
- Include migration notes for schema or save-file changes.

## Dependencies
- Do not add dependencies unless necessary.
- Prefer standard library or existing project dependencies.
- Document new dependencies, why they are needed, and any setup changes.

## Security and safety
- Do not commit secrets, tokens, credentials, private keys, or personal data.
- Do not disable security checks to make tests pass.
- Do not implement harmful real-world instructions when fictional/game-safe abstractions are sufficient.

## Handoff format
At the end of every task, provide:
- Summary of changes.
- Files changed.
- Tests run and results.
- Known issues or follow-up work.
```

---

# 37. Agent prompts

## Agent 00 - Repository skeleton and shared contracts

**Prompt:** You are Agent 00 for Neon Harbor. Create the initial repository skeleton for a Unity/C# game with separate core, gameplay, world, UI, data, docs, and tests folders. Add `AGENTS.md`, `README.md`, `docs/ARCHITECTURE.md`, `docs/DATA_SCHEMAS.md`, and a minimal test project. Define shared contracts for stable IDs, registry loading, save snapshots, inventories, interactables, clock/time, debug commands, and data validation. Do not implement full gameplay. Your deliverable is a clean skeleton that future agents can build on without merge conflicts. Include stub JSON files in `data/` for effects, additives, products, customers, brokers, suppliers, employees, vehicles, properties, businesses, districts, police, weather, and rival events. Add tests proving the registry can load a tiny fixture and reject duplicate IDs.

## Agent 01 - Registry and data validation

**Prompt:** You are Agent 01 for Neon Harbor. Implement the content registry and JSON schema validation layer. Primary paths: `src/NeonHarbor.Core/Registry`, `src/NeonHarbor.Core/Data`, `data/`, and tests. Create typed definitions for EffectDef, AdditiveDef, ProductDef, PackageDef, CustomerDef, BrokerDef, SupplierDef, EmployeeRoleDef, VehicleDef, PropertyDef, BusinessDef, DistrictDef, PoliceRuleDef, WeatherDef, and RivalEventDef. Implement stable string ID lookup, duplicate detection, required-field validation, reference validation, and readable error logs. Add a `nh_reload_data` debug command stub/hook. Do not build UI or gameplay behaviors. Add tests for valid load, duplicate ID, missing reference, and schema version mismatch.

## Agent 02 - Save/load and world state snapshots

**Prompt:** You are Agent 02 for Neon Harbor. Implement save/load architecture. Primary paths: `src/NeonHarbor.Core/Save`, `src/NeonHarbor.Gameplay/State`, and tests. Create a versioned SaveGame model with sections for player, inventory, money, rank, known products, customers, brokers, suppliers, properties, businesses, vehicles, police, weather, rival faction, and world time. Saves must store stable IDs, not array indexes. Include migration hooks, backup-before-migration behavior, missing-content handling, and round-trip serialization tests. Add debug commands `nh_save` and `nh_load <slot>` as callable hooks. Do not implement feature-specific behavior beyond serializable state containers.

## Agent 03 - Player controller and interaction framework

**Prompt:** You are Agent 03 for Neon Harbor. Implement the first-person player controller and interaction framework. Primary paths: `src/NeonHarbor.Gameplay/Player`, `src/NeonHarbor.Gameplay/Interaction`, and Unity prefabs if available. Add walk, sprint, crouch, jump, camera look, interaction raycast, hold-to-interact, and prompt text plumbing. Implement `IInteractable`, `IInspectable`, and `IHoldInteractable` interfaces. Add placeholder interactables for pickup item, container, station, NPC, door, vehicle, and hiding spot. Do not implement inventory details beyond calling interfaces. Add tests or a simulation harness for interaction priority and range checks.

## Agent 04 - Inventory, items, containers, and hotbar

**Prompt:** You are Agent 04 for Neon Harbor. Implement inventory and container systems. Primary paths: `src/NeonHarbor.Core/Inventory`, `src/NeonHarbor.Gameplay/Inventory`, and tests. Support item stacks, slot limits, stack limits, filters, add/remove/split/merge, transfer between containers, hotbar assignment, item metadata, and transactional operations to prevent duplication. Product items must support metadata for product ID, variant name, quality, effects, additive history, value, risk, package type, and unit count. Add tests for stacking, transfer failure rollback, metadata preservation, and concurrent transaction safety.

## Agent 05 - Time, calendar, schedules, and weather event clock

**Prompt:** You are Agent 05 for Neon Harbor. Implement game time, calendar, scheduled events, and basic weather scheduler. Primary paths: `src/NeonHarbor.Core/Time`, `src/NeonHarbor.Gameplay/Time`, `src/NeonHarbor.Gameplay/Weather`, and tests. Add accelerated in-game time, day/week tracking, order windows, curfew windows, 24-hour timers, weekly reset events, and weather duration events. Weather should expose current weather, intensity, visibility modifier, sales bonus, wetness flag, and NPC umbrella flag. Add tests for time advancement, order-window detection, weekly ATM reset event, laundering timer continuation, and weather transition.

## Agent 06 - World/district scaffolding and map markers

**Prompt:** You are Agent 06 for Neon Harbor. Build world/district scaffolding and map marker logic. Primary paths: `src/NeonHarbor.World/Districts`, `src/NeonHarbor.World/Markers`, `src/NeonHarbor.UI/Map`, and data. Implement district definitions, unlock state, district-level police pressure, rival influence, customer lists, supplier access, dead-drop candidate locations, checkpoint locations, vendor locations, and property locations. Add a marker manager with markers for objectives, dead drops, properties, vehicles, vendors, and police checkpoints. Do not create final art/map. Use placeholder transforms and data-driven coordinates. Add tests for district unlocks and marker filtering.

## Agent 07 - Money, cash, account balance, ATM, laundering

**Prompt:** You are Agent 07 for Neon Harbor. Implement the money economy. Primary paths: `src/NeonHarbor.Gameplay/Economy`, `src/NeonHarbor.Gameplay/Businesses`, and tests. Add cash, account balance, physical cash stacks if inventory supports them, weekly ATM deposit cap of 10,000 per player, withdrawals that do not affect cap, business laundering queues, 24-hour processing, unavailable-in-process funds, and net worth calculation hooks. Implement debug commands `nh_set_cash` and `nh_set_account`. Add tests for deposits, cap reset, laundering start/complete, insufficient cash, and net worth from inventory/property/business values.

## Agent 08 - Product core, quality, value, and package system

**Prompt:** You are Agent 08 for Neon Harbor. Implement product definitions, product instances, quality tiers, value calculation, and packaging/unpackaging. Primary paths: `src/NeonHarbor.Gameplay/Products`, `src/NeonHarbor.Gameplay/Packaging`, and tests. Quality tiers are Trash, Poor, Standard, Premium, Pristine. Packages are Pouch=1, Jar=5, Crate=20 with data-driven unlocks and stack limits. Implement value from base product value, effects, quality bonus, and configurable multipliers. Package metadata must preserve variant/effects/quality/history. Add debug command `nh_spawn_product <productId> <quality> <quantity>`. Add tests for quality mapping, value calculation, package/unpackage, and metadata preservation.

## Agent 09 - Mixing and additive transformation engine

**Prompt:** You are Agent 09 for Neon Harbor. Implement the mixing/effect system. Primary paths: `src/NeonHarbor.Gameplay/Mixing`, `data/effects.json`, `data/additives.json`, and tests. A product has a list of effects. An additive has a base effect and replacement rules. Applying an additive first transforms existing effects according to rules, then adds the additive base effect if not already present and max effects allows. Preserve additive application order in history and recalculate value/risk. Add deterministic tests for replacement order, duplicate effects, max effect cap, and value/risk recalculation. Do not implement station UI; expose service methods usable by stations and tests.

## Agent 10 - Production recipes and station state machines

**Prompt:** You are Agent 10 for Neon Harbor. Implement recipe execution and production station state machines. Primary paths: `src/NeonHarbor.Gameplay/Stations`, `src/NeonHarbor.Gameplay/Recipes`, and tests. Support station states Idle, WaitingForInputs, Ready, Processing, WaitingForOutputSpace, Complete, Blocked. Stations have input slots, output slots, duration, recipe ID, operator role, and optional output destination. Implement Grow Pod, Drying Rack, Mixing Bench, Packaging Bench, Crate Press, Spark Processor, Spore Bed, and Velvet Kettle as data-driven station types. Persist timers through save/load. Add tests for missing input, timer completion, blocked output, save/load during processing, and recipe output.

## Agent 11 - Property ownership, build mode, furniture placement

**Prompt:** You are Agent 11 for Neon Harbor. Implement properties, ownership, build mode, and furniture placement. Primary paths: `src/NeonHarbor.Gameplay/Properties`, `src/NeonHarbor.Gameplay/BuildMode`, `src/NeonHarbor.World/Properties`, and tests. Properties have price, district, buildable size, loading bays, employee cap, base temperature, water/power flags, and supported features. Implement purchase, placed object persistence, placement validation, rotation, move, remove, and container/station registration. Businesses can have small buildable areas but no employees by default. Add tests for purchase requirements, placement validation, persistence, employee cap lookup, and business restrictions.

## Agent 12 - Supplier messaging, dead drops, debt, and delivery unlocks

**Prompt:** You are Agent 12 for Neon Harbor. Implement suppliers and dead drops. Primary paths: `src/NeonHarbor.Gameplay/Suppliers`, `src/NeonHarbor.Gameplay/Messages`, `src/NeonHarbor.World/DeadDrops`, and tests. Suppliers unlock via relationship/contact conditions, expose catalogs, accept orders through Messages, enforce default max 10 items per dead-drop order, use 30 in-game minutes per item, select a dead-drop candidate, create a map marker when ready, and track supplier debt. Debt reduces order limits and can block future orders beyond thresholds. Add relationship unlocks for meetups and delivery app access. Add tests for ordering, timer, marker creation, debt limits, and unlock thresholds.

## Agent 13 - Customer unlocks, demand, orders, and direct sales

**Prompt:** You are Agent 13 for Neon Harbor. Implement customer systems. Primary paths: `src/NeonHarbor.Gameplay/Customers`, `src/NeonHarbor.Gameplay/Sales`, and tests. Customers unlock through contact plus free sample. Each customer has district, standard, favorite effects, product affinities, base budget, min/max orders per week, order time, preferred day, call-police chance, relationship, and dependence. Implement demand generation using max(relationship, dependence), two-hour order windows, budget scaling by rank up to a cap, direct sale offer acceptance, sale rejection, relationship/dependence updates, and order messages. Add tests for unlock, order frequency interpolation, order window, budget scaling, acceptance formula, and police-call risk.

## Agent 14 - Broker automation and broker management

**Prompt:** You are Agent 14 for Neon Harbor. Implement brokers. Primary paths: `src/NeonHarbor.Gameplay/Brokers`, `src/NeonHarbor.UI/BrokerBoard`, and tests. Brokers have hire cost, district, revenue cut, inventory slots, assigned customers, stored cash, and customer cap. Brokers sell supplied inventory to assigned unlocked customers according to customer demand and product matching. They split jars/crates internally into individual sale units. They keep player earnings until collected. Add management methods for hire, assign/unassign customer, stock inventory, collect cash, and simulate sales ticks. Add tests for cut calculation, customer cap, inventory splitting, unlisted product selling, and stored cash collection.

## Agent 15 - Employee automation and task routing

**Prompt:** You are Agent 15 for Neon Harbor. Implement employee automation. Primary paths: `src/NeonHarbor.Gameplay/Employees`, `src/NeonHarbor.Gameplay/Routing`, and tests. Roles: Cleaner, Grower, Handler, Technician. Employees require same-property bed or locker and daily cash payment. They select tasks based on assigned stations/routes. Handlers support up to five prioritized routes between containers/stations/loading bays. Growers operate grow pods, drying racks, and spore beds using supplied inputs. Technicians operate mixing and processor stations. Cleaners collect trash to dumpsters. Add visible error reasons: unpaid, no bed/locker, missing input, full output, blocked route, no task. Add tests for task selection, payment, route priority, blocked route, and no-resource behavior.

## Agent 16 - Vehicles, trunks, purchases, and driving hooks

**Prompt:** You are Agent 16 for Neon Harbor. Implement vehicle ownership and trunk/cargo systems. Primary paths: `src/NeonHarbor.Gameplay/Vehicles`, `src/NeonHarbor.World/Vehicles`, and tests. Vehicles have price, cargo slots, speed rating, top speed, acceleration stats, ownership state, spawn/parking location, and trunk inventory. Implement purchase from Harbor Auto, enter/exit hooks, trunk open/close, save/load vehicle state, and checkpoint search integration hooks. Baseline has no fuel and no collision damage. Add tests for purchase, trunk inventory persistence, cargo transfer, marker registration, and vehicle search exposing trunk contents.

## Agent 17 - Police AI, suspicion, searches, checkpoints, wanted levels

**Prompt:** You are Agent 17 for Neon Harbor. Implement police systems. Primary paths: `src/NeonHarbor.Gameplay/Police`, `src/NeonHarbor.World/Checkpoints`, and tests. Implement police states None, Suspicious, Investigating, UnderArrest, Wanted, DeadOrAlive. Add triggers for public dealing, failed pickpocket, contraband search, curfew violation, fleeing search, assault, and vandalism. Implement body search with one hidden item, vehicle search hook, checkpoint schedules/barriers, line-of-sight suspicion, chase/evasion timers, confiscation, and fines. Add `nh_set_wanted <level>`. Add tests for state transitions, search outcomes, hidden item behavior, checkpoint active windows, and evasion completion.

## Agent 18 - Rival faction and territory influence

**Prompt:** You are Agent 18 for Neon Harbor. Implement the Blacklight Syndicate rival system. Primary paths: `src/NeonHarbor.Gameplay/Rivals`, `src/NeonHarbor.World/Rivals`, and tests. Rival states: Dormant, Watching, OfferMade, Truced, Hostile, Defeated. Influence is tracked by district. Add rival dealers competing for unclaimed customers, goon ambush event generation, broker attack events, stolen dead-drop events, truce/tribute offers, tribute deadlines, and influence reduction through customer unlocks/graffiti/goon defeat. Do not implement final combat art. Provide event data models and debug hooks. Add tests for influence changes, truce restrictions, hostile events, tribute deadlines, and defeated state.

## Agent 19 - Phone UI shell and core apps

**Prompt:** You are Agent 19 for Neon Harbor. Implement the phone UI shell and core app navigation. Primary paths: `src/NeonHarbor.UI/Phone`, `src/NeonHarbor.UI/Apps`, and UI prefabs if available. Add app launcher, Messages, Product Manager, Broker Board, Map, Property Manager, Supplier App, Business Ledger, Rank/Profile, and settings placeholders. Integrate with service interfaces from other agents but provide mock data fallbacks. Single-player phone can pause time; co-op mode must not. Add UI tests or view-model tests for app navigation, product price editing, broker assignment call, message list updates, and business ledger status display.

## Agent 20 - Product Manager and sales pricing UI

**Prompt:** You are Agent 20 for Neon Harbor. Build Product Manager and pricing workflows. Primary paths: `src/NeonHarbor.UI/ProductManager`, `src/NeonHarbor.Gameplay/Products`, and tests. Display discovered product variants, family, quality, effects, addictiveness/risk, suggested price, asking price, listed/unlisted toggle, favorite/pinned state, inventory count by location, and additive history. Allow editing asking price and listing status. Provide sorting by favorite, value, family, quality, and recently created. Integrate with direct sales and broker systems through interfaces. Add tests for price persistence, listing toggle, favorite sorting, and inventory aggregation.

## Agent 21 - Businesses/fronts and Business Ledger UI

**Prompt:** You are Agent 21 for Neon Harbor. Implement businesses/fronts and Business Ledger UI. Primary paths: `src/NeonHarbor.Gameplay/Businesses`, `src/NeonHarbor.UI/BusinessLedger`, and tests. Businesses have price, district, buildable size, max laundering amount, 24-hour processing timer, and queue state. Implement purchase, start laundering, collect laundering, show status, and support buildable storage areas without employees. Integrate with money economy and save/load. Add tests for start/complete laundering, max limits, unavailable processing funds, all-business total capacity, and UI view-model statuses.

## Agent 22 - Side activities: pickpocket, pawn, trash, gambling, graffiti, vandalism

**Prompt:** You are Agent 22 for Neon Harbor. Implement side activities. Primary paths: `src/NeonHarbor.Gameplay/SideActivities`, `src/NeonHarbor.UI/Minigames`, and tests. Add trash-for-cash machines, pawn shop selling, pickpocket timing minigame, simple casino game, graffiti territory actions, and ATM/vending vandalism. Pickpocket success depends on green-zone size calculated from base size, item value difficulty, player skill, and stealth bonus. Failure triggers NPC reaction and possible police call. Graffiti reduces rival influence and gives XP. Vandalism disables machines for a day and creates police risk. Add tests for minigame outcomes, pawn valuation, trash deposits, graffiti influence, and machine disabled timers.

## Agent 23 - Rank progression, unlocks, XP, achievements

**Prompt:** You are Agent 23 for Neon Harbor. Implement rank progression and unlock management. Primary paths: `src/NeonHarbor.Gameplay/Progression`, `data/ranks.json`, and tests. Rank bands: Drifter, Runner, Mixer, Fixer, Operator, Captain, Architect, Mogul, Baron, Harbor King. Five tiers per band except repeatable endgame. Implement XP sources, rank thresholds, unlock grants, customer budget multiplier scaling up to 10x, and achievement hooks for net worth milestones and story milestones. Add tests for XP gain, tier progression, unlock availability, budget scaling cap, and repeatable endgame rank.

## Agent 24 - Combat, health, non-lethal tools, hospital/arrest outcomes

**Prompt:** You are Agent 24 for Neon Harbor. Implement basic health/combat/outcome systems suitable for a mature fictional game. Primary paths: `src/NeonHarbor.Gameplay/Combat`, `src/NeonHarbor.Gameplay/Outcomes`, and tests. Add player health, NPC health, knockout state, unavailable-for-day behavior, non-lethal police tools, simple melee/ranged placeholder interfaces, arrest outcome, hospital outcome, fines, confiscation hooks, and respawn points. Do not implement realistic weapon details beyond generic placeholders. Add tests for damage, knockout, arrest penalties, hospital bill, confiscation hook, and NPC unavailable-for-day reset.

## Agent 25 - Co-op readiness and network state contracts

**Prompt:** You are Agent 25 for Neon Harbor. Prepare co-op architecture without requiring full multiplayer polish. Primary paths: `src/NeonHarbor.Core/Networking`, `src/NeonHarbor.Gameplay/NetState`, and docs. Define host-authoritative state contracts for inventory transactions, station timers, customer order generation, broker sales, vehicle ownership/cargo, police states, properties, and saves. Add network event models and deterministic ownership rules. If Unity Netcode or another dependency is not already present, do not add it without documenting tradeoffs; create an abstraction layer first. Add simulation tests for duplicate-prevention in inventory/stations and single-order generation under two-player requests.

## Agent 26 - Content data pack for V1 baseline

**Prompt:** You are Agent 26 for Neon Harbor. Author the baseline V1 content data pack. Primary paths: `data/` and `docs/content-notes.md`. Add definitions for six districts plus Storm Drains, 16 effects, 16 additives with replacement rules, 8 base products, 3 package types, 48 customers, 6 brokers, 4 suppliers, 4 employee roles, 7 vehicles, 9 properties, 4 businesses, police rules, weather events, and rival events. All names must be original and fictional. Do not use real-world drug names or recipes. Validate the data with the registry tests. Add content notes explaining balancing assumptions.

## Agent 27 - Tutorial and onboarding quest chain

**Prompt:** You are Agent 27 for Neon Harbor. Implement the tutorial/onboarding quest chain. Primary paths: `src/NeonHarbor.Gameplay/Quests`, `src/NeonHarbor.UI/Tutorial`, and tests. The tutorial should teach movement, phone, collecting starting cash, buying supplies, producing first Bloom Goods, packaging, unlocking a customer with a free sample, completing first sale, depositing cash, and buying the Tide Motel Room. Use original story framing and placeholder dialogue. Quests should be data-driven where possible and persist through save/load. Add tests for quest step progression, persistence, reward grants, and blocked-step hints.

## Agent 28 - Audio, VFX, and feedback hooks

**Prompt:** You are Agent 28 for Neon Harbor. Implement audio/VFX feedback hooks and placeholder feedback assets. Primary paths: `src/NeonHarbor.Gameplay/Feedback`, `src/NeonHarbor.UI/Feedback`, and docs. Add event hooks for item pickup, sale success/failure, rank up, order received, station complete, police suspicion, wanted level change, weather transition, vehicle enter/exit, broker sale, supplier drop ready, and rival event. Provide placeholder sound/VFX interfaces, not final assets. Add tests or harness logs proving events fire once and in correct order.

## Agent 29 - QA harness, debug console, telemetry, and balancing tools

**Prompt:** You are Agent 29 for Neon Harbor. Build the QA/debug layer. Primary paths: `src/NeonHarbor.Gameplay/Debug`, `src/NeonHarbor.Tests`, and docs. Implement an in-game debug console or command router with the required `nh_*` commands from the PRD. Add telemetry counters for sales, failed sales, order generation, police encounters, rival events, employee blocked reasons, station throughput, and cash bottlenecks. Create deterministic test scenarios: first sale, broker sale, supplier drop, employee route, police search, laundering, and rival influence. Document how to run tests and scenarios.

## Agent 30 - Integration pass and vertical-slice assembly

**Prompt:** You are Agent 30 for Neon Harbor. Perform the first integration pass across all subsystems. Primary paths: docs, tests, and minimal glue code only unless fixes are required. Assemble a vertical slice: new game -> tutorial -> first product -> mix -> package -> direct sale -> cash -> ATM deposit -> buy motel -> supplier order -> broker hire -> broker sale -> save/load. Resolve interface mismatches, update docs, and add an integration test or scripted scenario. Do not rewrite subsystems unless necessary. Deliver a clear integration changelog, tests run, remaining blockers, and next build priorities.

---

## 38. Research basis and source mapping

This PRD intentionally uses original Neon Harbor names and fictional systems. The feature categories were mapped from public information about the reference game's open-world management, co-op, production, properties, businesses, suppliers, employees, dealers, vehicles, police, products, packaging, mixing, customer demand, weather, money, and rival faction systems. Use these sources only as feature-category research, not as copy instructions.

Key public references consulted:

- Official Steam store page for Schedule I: https://store.steampowered.com/app/3164500/Schedule_I/
- Schedule 1 Wiki home: https://schedule-1.fandom.com/wiki/Schedule_1_Wiki
- Products: https://schedule-1.fandom.com/wiki/Products
- Mixing: https://schedule-1.fandom.com/wiki/Mixing
- Ingredients: https://schedule-1.fandom.com/wiki/Ingredients
- Customers: https://schedule-1.fandom.com/wiki/Customers
- NPCs: https://schedule-1.fandom.com/wiki/NPCs
- Dealers: https://schedule-1.fandom.com/wiki/Dealers
- Suppliers: https://schedule-1.fandom.com/wiki/Suppliers
- Employees: https://schedule-1.fandom.com/wiki/Employees
- Vehicles: https://schedule-1.fandom.com/wiki/Vehicles
- Properties: https://schedule-1.fandom.com/wiki/Properties
- Businesses: https://schedule-1.fandom.com/wiki/Businesses
- Money: https://schedule-1.fandom.com/wiki/Money
- Police: https://schedule-1.fandom.com/wiki/Police
- Weather: https://schedule-1.fandom.com/wiki/Weather
- Ranks: https://schedule-1.fandom.com/wiki/Ranks
- The Benzies Family: https://schedule-1.fandom.com/wiki/The_Benzies_Family

---

## 39. Final build principle

Neon Harbor should feel like a living system rather than a checklist. The game succeeds when the player can physically understand every process, automate it when it becomes repetitive, and then face new strategic pressure from scale, demand, enforcement, logistics, and rivals.
