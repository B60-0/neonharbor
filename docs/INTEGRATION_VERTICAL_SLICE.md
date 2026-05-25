# Integration Vertical Slice

Agent 30 assembled the first deterministic MVP slice across existing systems:

```text
new game
-> tutorial customer unlock
-> first order
-> first product station
-> fictional mix
-> package
-> direct sale
-> cash
-> ATM deposit
-> buy motel
-> supplier order
-> broker hire
-> broker sale
-> save/load
```

## Scripted Scenario

The scenario lives in `src/NeonHarbor.Tests/Integration/VerticalSliceScenario.cs` and is registered in the `src/NeonHarbor.Tests` console harness as `MVP vertical slice integration`.

It exercises these existing subsystems:

- Customer contact, free sample unlock, order generation, and direct sale acceptance.
- Production station state machines for first product output and packaging.
- Fictional additive/effect mixing through `MixingService`.
- Wallet cash, ATM deposit cap state, and account balance.
- Property purchase through the new wallet-backed purchase context.
- Save-backed supplier order state.
- Broker hire, customer assignment, inventory stocking, sales tick, cash collection.
- Save/load round trip with stable IDs and product metadata.

## Glue Added

`MoneyWalletPropertyPurchaseContext` adapts `MoneyWallet` to `IPropertyPurchaseContext`, allowing ATM-deposited account funds to buy properties without duplicating balance state.

## Current Integration Limits

- Supplier ordering is still represented directly in `SupplierSaveState`; there is no gameplay supplier/dead-drop service yet.
- Direct sales and broker hire return results but do not mutate wallet or inventory themselves; callers must apply cash and stock changes.
- The slice uses deterministic in-memory definitions rather than loading the full mixed-format content set.
- Broker runtime inventory is mirrored into save inventory containers by the scenario because `BrokerSaveState` currently stores only broker identity, assigned customers, stored cash, and container ID.

## Next Build Priorities

1. Add a real supplier order service with cash/debt handling, dead-drop selection, ready timers, and map marker output.
2. Add a sale transaction coordinator that atomically removes package inventory and applies direct-sale cash.
3. Add broker save/load adapters for runtime inventory stacks instead of scenario-side mirroring.
4. Normalize data files around one registry shape for products, packages, customers, brokers, suppliers, and properties.
5. Add Unity-facing tutorial objective hooks that call the same deterministic services used by the harness.
