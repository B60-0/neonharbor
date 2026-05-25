# Baseline V1 Content Notes

The V1 data pack is intentionally registry-first and fictional. Neon Goods, effects, additives, suppliers, customers, and rival events are authored as game balance definitions only; the pack does not describe real-world recipes, chemistry, or actionable contraband processes.

## Scope

- District coverage is six surface districts plus the special Storm Drains district.
- The customer roster has 48 customers, split evenly across the six surface districts. Storm Drains has no baseline customers so it can function as a hidden route, supplier access point, and cool-temperature property space.
- The product catalog has eight base Neon Goods across Bloom, Spark, Spore, and Velvet families.
- Packages are the intended V1 capacities: pouch 1 unit, jar 5 units, crate 20 units.

## Balance Assumptions

- Early districts favor lower budgets, lower police-call chances, and simpler preferences so direct sales are forgiving while players learn packaging, pricing, and quality.
- Midgame districts raise budgets and order frequency while introducing higher minimum quality and stronger rival influence.
- Late districts lean toward Premium and Pristine standards, higher budgets, higher police-call chances, and stronger preference matching.
- Additive costs start low and climb by unlock band. Every additive has replacement rules so the mixing system always has deterministic transformations to validate.
- Effect value and risk are intentionally not linear. Some lower-value effects have low risk and some high-value effects increase visibility or suspicion pressure.
- Brokers use a flat 20 percent cut in the baseline so early balancing can focus on demand, inventory throughput, and customer assignment before tuning broker personalities.
- Supplier catalogs sell abstract fictional definitions only. Their prices are below expected retail value so logistics and risk, not markup arithmetic, become the limiting factor.
- Property prices ramp from starter safehouse to endgame manor. Employee caps and loading bays are the main production scaling levers.
- Business laundering caps scale in larger jumps than property prices because businesses are meant to solve cash bottlenecks rather than generate passive income.
- Weather modifiers are modest. Rain and fog create planning texture without turning police avoidance or sales into binary outcomes.
- Rival events are weighted from soft pressure toward hostile incidents, giving the rival system data for escalation without forcing combat as the default response.

## Save Compatibility

- Existing starter IDs such as `rush`, `calm`, `bloom_seafoam`, `pouch`, `mira_ash`, `broker_rust_quay`, `vendor_tide_kiosk`, `dockrunner_van`, `rust_quay_low`, and `rust_quay` are preserved.
- New IDs use lowercase snake case and should be deprecated rather than renamed once consumed by saves.
- `data/neonharbor.content.json` is a pack metadata stub. Canonical definitions are split by category file so directory loading can merge the pack without duplicate IDs.
