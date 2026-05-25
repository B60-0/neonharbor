# Economy Design Helpers

This module provides dependency-free browser helpers for fictional Neon Goods only. It does not model real-world substances, recipes, sourcing, or logistics.

## Exports

- `NEON_GOODS_FAMILIES`: allowed fictional product families: Bloom, Spark, Spore, and Velvet.
- `QUALITY_MULTIPLIERS`: value multipliers for `flawed`, `standard`, `premium`, and `pristine` quality tiers.
- `ECONOMY_LIMITS`: shared tuning constants for minimum values, broker cuts, laundering fees, and sale risk bounds.
- `calculateUnitValue(product, quality, effects)`: returns a rounded unit value from a product base value, quality tier, and fictional effect value modifiers.
- `saleOutcome(order, inventory, riskSeed)`: returns a deterministic sale projection with fulfilled quantity, remaining inventory, subtotal, risk score, seeded roll, flagged state, and fill status.
- `launderingPreview(cash)`: returns an abstract clean-cash preview with fee, batch count, and ready time.
- `brokerPayout(gross, cutRate)`: returns gross value, cut rate, broker cut, and player payout.

## Data Shapes

Products are plain objects. `calculateUnitValue` reads the first available value from `baseValue`, `basePrice`, or `value`.

Effects are plain objects with optional `valueModifier` and `riskModifier` numbers. These names match the existing Neon Harbor content data.

Orders and inventory are plain objects. `saleOutcome` reads:

- `order.quantity` or `order.units`
- `inventory.quantity` or `inventory.units`
- `order.unitValue` or `order.pricePerUnit`
- optional `product`, `quality`, and `effects` from either object
- optional `order.risk` or `order.riskModifier`

## Determinism

`saleOutcome` hashes `riskSeed` into a stable roll between `0` and `1`. The same order, inventory, and seed always produce the same result, which keeps previews and tests reproducible.
