using NeonHarbor.Core.Data;
using NeonHarbor.Core.Registry;
using NeonHarbor.Core.Save;
using NeonHarbor.Gameplay.Businesses;
using NeonHarbor.Gameplay.Economy;
using NeonHarbor.UI.BusinessLedger;

namespace NeonHarbor.Tests;

internal static class BusinessFrontTests
{
    public static void PurchaseCreatesStorageAreaWithoutEmployees()
    {
        BusinessDefinition definition = CreateDefinition(maxLaunderingAmount: 3000, purchasePrice: 2500, buildableSize: 4);
        BusinessState state = new(definition.Id);
        MoneyWallet wallet = new();
        wallet.AddAccountBalance(2500);
        BusinessFrontService service = new();

        EconomyResult result = service.Purchase(wallet, definition, state);
        BusinessStorageArea? storageArea = service.GetStorageArea(definition, state);

        Expect(result.Success, "Purchase should succeed with enough account balance.");
        Expect(state.IsPurchased, "Business should be marked purchased.");
        Expect(wallet.AccountBalance == 0, "Purchase should spend account balance.");
        Expect(storageArea is not null, "Purchased business should expose a storage area.");
        Expect(storageArea!.BuildableSize == 4, "Storage area should use definition buildable size.");
        Expect(!storageArea.SupportsEmployees, "Business storage areas should not support employees by default.");
    }

    public static void StartAndCompleteLaundering()
    {
        BusinessDefinition definition = CreateDefinition(maxLaunderingAmount: 3000);
        BusinessState state = PurchasedState(definition);
        MoneyWallet wallet = new();
        wallet.AddCash(5000);
        BusinessFrontService service = new();

        EconomyResult start = service.StartLaundering(wallet, definition, state, 2000, currentMinute: 10);
        EconomyResult earlyCollect = service.CollectLaundering(wallet, definition, state, currentMinute: 100);
        EconomyResult collect = service.CollectLaundering(wallet, definition, state, currentMinute: 1450);

        Expect(start.Success, "Starting laundering should succeed.");
        Expect(wallet.Cash == 3000, "Started laundering should remove cash from wallet.");
        Expect(state.LaunderingQueue.Count == 0, "Completed batch should be removed from queue.");
        Expect(!earlyCollect.Success && earlyCollect.Error == "no_laundering_batches_ready", "Early collection should fail.");
        Expect(collect.Success && collect.Amount == 2000, "Ready collection should return the laundered amount.");
        Expect(wallet.AccountBalance == 2000, "Collection should add to account balance.");
    }

    public static void MaxLaunderingLimitBlocksOverflow()
    {
        BusinessDefinition definition = CreateDefinition(maxLaunderingAmount: 2000);
        BusinessState state = PurchasedState(definition);
        MoneyWallet wallet = new();
        wallet.AddCash(5000);
        BusinessLaunderingService service = new();

        EconomyResult first = service.StartLaundering(wallet, definition, state, 1800, currentMinute: 1);
        EconomyResult overflow = service.StartLaundering(wallet, definition, state, 300, currentMinute: 2);

        Expect(first.Success, "First laundering batch should fit under max.");
        Expect(!overflow.Success && overflow.Error == "business_laundering_capacity_exceeded", "Overflow should be rejected.");
        Expect(wallet.Cash == 3200, "Overflow should not spend cash.");
        Expect(state.GetQueuedFunds() == 1800, "Overflow should not alter queue amount.");
    }

    public static void UnavailableProcessingFundsDropWhenReady()
    {
        BusinessDefinition definition = CreateDefinition(maxLaunderingAmount: 5000);
        BusinessState state = PurchasedState(definition);
        MoneyWallet wallet = new();
        wallet.AddCash(5000);
        BusinessLaunderingService service = new();

        service.StartLaundering(wallet, definition, state, 1250, currentMinute: 25);

        Expect(service.GetUnavailableInProcessFunds(new[] { state }, currentMinute: 26) == 1250, "Processing funds should be unavailable.");
        Expect(service.GetUnavailableInProcessFunds(new[] { state }, currentMinute: 1465) == 0, "Completed funds should no longer count as processing.");
    }

    public static void AllBusinessTotalCapacitySumsDefinitions()
    {
        BusinessDefinition a = CreateDefinition(id: "business.tideprint_kiosk", maxLaunderingAmount: 3000);
        BusinessDefinition b = CreateDefinition(id: "business.lantern_laundry", maxLaunderingAmount: 5000);
        BusinessDefinition c = CreateDefinition(id: "business.velvet_arcade", maxLaunderingAmount: 7000);
        BusinessDefinition d = CreateDefinition(id: "business.coral_courier_desk", maxLaunderingAmount: 5000);
        BusinessFrontService service = new();

        int totalCapacity = service.GetTotalDailyCapacity(new[] { a, b, c, d });
        int purchasedCapacity = service.GetPurchasedDailyCapacity(
            new[] { a, b, c, d },
            new[] { PurchasedState(a), new BusinessState(b.Id), PurchasedState(c), PurchasedState(d) });

        Expect(totalCapacity == 20000, "All-business total capacity should match baseline tuning.");
        Expect(purchasedCapacity == 15000, "Purchased capacity should include only owned fronts.");
    }

    public static void SaveLoadPreservesLaunderingQueue()
    {
        BusinessDefinition definition = CreateDefinition(maxLaunderingAmount: 5000);
        BusinessState state = PurchasedState(definition);
        MoneyWallet wallet = new();
        wallet.AddCash(5000);
        new BusinessLaunderingService().StartLaundering(wallet, definition, state, 1750, currentMinute: 99);

        SaveGame saveGame = new();
        BusinessSaveMapper.WriteToSaveGame(saveGame, new[] { state }, currentMinute: 100);
        SaveGameSerializer serializer = new();
        SaveGame restored = serializer.Deserialize(serializer.Serialize(saveGame));
        BusinessState restoredState = BusinessSaveMapper.FromSaveGame(restored).Single();

        Expect(restored.Money.LaunderingInProcess == 1750, "Money save should reflect unavailable processing funds.");
        Expect(restoredState.IsPurchased, "Owned state should survive round trip.");
        Expect(restoredState.StorageContainerId == state.StorageContainerId, "Storage container ID should survive round trip.");
        Expect(restoredState.LaunderingQueue.Count == 1, "Queue should survive round trip.");
        Expect(restoredState.LaunderingQueue[0].Amount == 1750, "Batch amount should survive round trip.");
        Expect(restoredState.LaunderingQueue[0].CompletesAtMinute == 1539, "Batch completion time should survive round trip.");
    }

    public static void LegacySaveHydratesPendingBatch()
    {
        BusinessState state = BusinessSaveMapper.FromSaveState(new BusinessSaveState
        {
            BusinessId = "business.legacy_front",
            IsOwned = true,
            PendingLaunderingAmount = 300,
            LaunderingReadyAtWorldMinute = 2000,
            StorageContainerId = "business.legacy_front:storage"
        });

        Expect(state.IsPurchased, "Legacy ownership flag should hydrate.");
        Expect(state.LaunderingQueue.Count == 1, "Legacy pending amount should hydrate into one batch.");
        Expect(state.LaunderingQueue[0].Amount == 300, "Legacy pending amount should be preserved.");
        Expect(state.LaunderingQueue[0].StartedAtMinute == 560, "Legacy start time should infer a 24-hour timer.");
        Expect(state.LaunderingQueue[0].CompletesAtMinute == 2000, "Legacy ready time should be preserved.");
    }

    public static void RegistryRecordCreatesBusinessDefinition()
    {
        string json = """
        {
          "schemaVersion": 1,
          "kind": "businesses",
          "items": [
            {
              "id": "business.lantern_laundry",
              "displayName": "Lantern Laundry",
              "districtId": "glass_market",
              "price": 4500,
              "buildableSize": 6,
              "maxLaunderingAmount": 5000,
              "processingMinutes": 1440,
              "employeeCapacity": 0
            }
          ]
        }
        """;

        RegistryLoadResult loadResult = new JsonRegistryLoader().LoadCategory(json, "businesses.inline.json");
        Expect(loadResult.Success, "Inline business registry should load.");

        BusinessDefinitionRegistry registry = BusinessDefinitionRegistry.FromCategory(loadResult.Category!);
        bool found = registry.TryGet("business.lantern_laundry", out BusinessDefinition? definition);

        Expect(found && definition is not null, "Registry should look up business by stable ID.");
        Expect(definition!.Id == "business.lantern_laundry", "Definition should keep stable ID.");
        Expect(definition.DistrictId == "glass_market", "Definition should read district ID.");
        Expect(definition.ProcessingMinutes == BusinessDefinition.DefaultProcessingMinutes, "Definition should keep 24-hour processing.");
    }

    public static void TypedContentCreatesBusinessDefinition()
    {
        BusinessDefinitionRegistry registry = BusinessDefinitionRegistry.FromContentDefinitions(new[]
        {
            new BusinessDef
            {
                Id = "saltlamp_laundry",
                DisplayName = "Saltlamp Laundry",
                DistrictId = "rust_quay",
                Price = 6000,
                BuildableWidth = 3,
                BuildableDepth = 3,
                MaxLaunderingAmount = 3000,
                ProcessingMinutes = 1440,
                EmployeeCap = 0
            }
        });

        bool found = registry.TryGet("saltlamp_laundry", out BusinessDefinition? definition);

        Expect(found && definition is not null, "Typed content registry should look up business by stable ID.");
        Expect(definition!.BuildableSize == 9, "Typed business dimensions should map to buildable area.");
        Expect(definition.MaxLaunderingAmount == 3000, "Typed business capacity should map.");
        Expect(definition.EmployeeCapacity == 0, "Typed business should default to no employees.");
    }

    public static void BusinessLedgerViewModelStatuses()
    {
        BusinessDefinition available = CreateDefinition("business.available");
        BusinessDefinition idle = CreateDefinition("business.idle");
        BusinessDefinition processing = CreateDefinition("business.processing");
        BusinessDefinition ready = CreateDefinition("business.ready");
        BusinessState idleState = PurchasedState(idle);
        BusinessState processingState = PurchasedState(processing);
        BusinessState readyState = PurchasedState(ready);
        processingState.LaunderingQueue.Add(new LaunderingBatch("batch.processing", 1000, 0, 1500));
        readyState.LaunderingQueue.Add(new LaunderingBatch("batch.ready", 1000, 0, 900));

        IReadOnlyList<BusinessLedgerEntrySource> sources = new BusinessLedgerProjection().CreateSources(
            new[] { available, idle, processing, ready },
            new[] { idleState, processingState, readyState },
            currentWorldMinute: 1000);

        BusinessLedgerViewModel model = new BusinessLedgerViewModelFactory().Create(
            sources,
            currentWorldMinute: 1000);

        Expect(model.Entries.Single(entry => entry.BusinessId == "business.available").Status == BusinessLedgerStatus.AvailableToPurchase, "Unowned business should be available.");
        Expect(model.Entries.Single(entry => entry.BusinessId == "business.idle").Status == BusinessLedgerStatus.Idle, "Owned empty business should be idle.");
        Expect(model.Entries.Single(entry => entry.BusinessId == "business.processing").Status == BusinessLedgerStatus.Processing, "Queued in-process business should be processing.");
        Expect(model.Entries.Single(entry => entry.BusinessId == "business.ready").Status == BusinessLedgerStatus.ReadyToCollect, "Ready amount should be collectable.");
        Expect(model.InProcessTotal == 1000, "Ledger should total in-process funds.");
        Expect(model.ReadyTotal == 1000, "Ledger should total ready funds.");
    }

    private static BusinessDefinition CreateDefinition(
        string id = "business.test_front",
        int maxLaunderingAmount = 5000,
        int purchasePrice = 1000,
        int buildableSize = 2)
    {
        return new BusinessDefinition(
            id,
            "Test Front",
            "rust_quay",
            purchasePrice,
            buildableSize,
            maxLaunderingAmount,
            BusinessDefinition.DefaultProcessingMinutes);
    }

    private static BusinessState PurchasedState(BusinessDefinition definition)
    {
        return new BusinessState(definition.Id)
        {
            IsPurchased = true,
            StorageContainerId = BusinessFrontService.CreateStorageContainerId(definition.Id)
        };
    }

    private static void Expect(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidOperationException(message);
        }
    }
}
