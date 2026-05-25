using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using NeonHarbor.Core.Contracts;
using NeonHarbor.Core.Data;
using NeonHarbor.Core.Debug;
using NeonHarbor.Core.Registry;
using NeonHarbor.Core.Save;
using NeonHarbor.Gameplay.Brokers;
using NeonHarbor.Gameplay.BuildMode;
using NeonHarbor.Gameplay.Customers;
using NeonHarbor.Gameplay.Economy;
using NeonHarbor.Gameplay.Player;
using NeonHarbor.Gameplay.Police;
using NeonHarbor.Gameplay.Properties;
using NeonHarbor.Gameplay.Recipes;
using NeonHarbor.Gameplay.Rivals;
using NeonHarbor.Gameplay.Sales;
using NeonHarbor.Gameplay.Stations;
using NeonHarbor.Gameplay.Vehicles;
using NeonHarbor.Tests.Phone;
using NeonHarbor.World.Districts;
using NeonHarbor.World.Markers;
using NeonHarbor.World.Properties;
using NeonHarbor.World.Rivals;
using NeonHarbor.World.Vehicles;

namespace NeonHarbor.Tests;

public static class Program
{
    private static readonly List<(string Name, Action Body)> Tests = new()
    {
        ("registry loads tiny fixture", RegistryLoadsTinyFixture),
        ("registry rejects duplicate IDs", RegistryRejectsDuplicateIds),
        ("rival event registry maps authored fields", RivalEventRegistryMapsAuthoredFields),
        ("business purchase creates storage without employees", BusinessFrontTests.PurchaseCreatesStorageAreaWithoutEmployees),
        ("business start and complete laundering", BusinessFrontTests.StartAndCompleteLaundering),
        ("business max laundering limit blocks overflow", BusinessFrontTests.MaxLaunderingLimitBlocksOverflow),
        ("business unavailable processing funds drop when ready", BusinessFrontTests.UnavailableProcessingFundsDropWhenReady),
        ("business total capacity sums all fronts", BusinessFrontTests.AllBusinessTotalCapacitySumsDefinitions),
        ("business save/load preserves queue", BusinessFrontTests.SaveLoadPreservesLaunderingQueue),
        ("business legacy save hydrates pending batch", BusinessFrontTests.LegacySaveHydratesPendingBatch),
        ("business registry record creates definition", BusinessFrontTests.RegistryRecordCreatesBusinessDefinition),
        ("business typed content creates definition", BusinessFrontTests.TypedContentCreatesBusinessDefinition),
        ("business ledger view model statuses", BusinessFrontTests.BusinessLedgerViewModelStatuses),
        ("broker registry record maps authored fields", BrokerRegistryRecordMapsAuthoredFields),
        ("broker cut calculation stores player earnings", BrokerCutCalculationStoresPlayerEarnings),
        ("broker enforces customer cap", BrokerEnforcesCustomerCap),
        ("broker splits packaged inventory into sale units", BrokerSplitsPackagedInventoryIntoSaleUnits),
        ("broker sells unlisted supplied product", BrokerSellsUnlistedSuppliedProduct),
        ("broker stored cash collection empties balance", BrokerStoredCashCollectionEmptiesBalance),
        ("product manager price persistence", ProductManagerWorkflowTests.PricePersistsThroughSaveRoundTrip),
        ("product manager listing toggle", ProductManagerWorkflowTests.ListingTogglePersists),
        ("product manager favorite sorting", ProductManagerWorkflowTests.FavoriteSortingPinsFavoritesFirst),
        ("product manager inventory aggregation", ProductManagerWorkflowTests.InventoryAggregationCountsUnitsByLocation),
        ("content registry loads valid pack", ContentRegistryLoadsValidPack),
        ("content registry rejects duplicate IDs", ContentRegistryRejectsDuplicateIds),
        ("content registry rejects missing references", ContentRegistryRejectsMissingReferences),
        ("content registry rejects schema mismatch", ContentRegistryRejectsSchemaMismatch),
        ("content registry exposes reload debug hook", ContentRegistryExposesReloadDebugHook),
        ("content registry loads baseline V1 data pack", ContentRegistryLoadsBaselineV1DataPack),
        ("station waits for missing input", StationWaitsForMissingInput),
        ("station timer completes output", StationTimerCompletesOutput),
        ("station waits when output is blocked", StationWaitsWhenOutputBlocked),
        ("station save load preserves processing timer", StationSaveLoadPreservesProcessingTimer),
        ("station produces recipe output", StationProducesRecipeOutput),
        ("default station types include production set", DefaultStationTypesIncludeProductionSet),
        ("customer registry record maps authored fields", CustomerRegistryRecordMapsAuthoredFields),
        ("customer content def maps legacy fields", CustomerContentDefMapsLegacyFields),
        ("customer unlock requires contact and sample", CustomerUnlockRequiresContactAndSample),
        ("customer order frequency interpolates from interest", CustomerOrderFrequencyInterpolatesFromInterest),
        ("customer orders generate only inside two-hour window", CustomerOrdersGenerateOnlyInsideWindow),
        ("customer budget scales by rank up to cap", CustomerBudgetScalesByRankUpToCap),
        ("direct sale acceptance formula is deterministic", DirectSaleAcceptanceFormulaIsDeterministic),
        ("direct sale rejection can trigger police risk", DirectSaleRejectionCanTriggerPoliceRisk),
        ("progression XP gain uses source amount", ProgressionTests.XpGainUsesSourceAmount),
        ("progression tier grants unlocks", ProgressionTests.TierProgressionGrantsUnlocks),
        ("progression unlock availability updates", ProgressionTests.UnlockAvailabilityReconcilesStartingAndFutureUnlocks),
        ("progression budget scaling caps at ten", ProgressionTests.BudgetScalingCapsAtTen),
        ("progression repeatable endgame advances", ProgressionTests.RepeatableEndgameRankAdvancesByRepeatXp),
        ("progression achievement hooks fire once", ProgressionTests.AchievementHooksFireOnceForNetWorthAndStoryMilestones),
        ("quality score maps to product tier", ProductSystemTests.QualityMappingMapsNearestTier),
        ("product value uses effects quality and multipliers", ProductSystemTests.ValueCalculationUsesBaseEffectsQualityAndMultipliers),
        ("package and unpackage preserve quantities", ProductSystemTests.PackageAndUnpackagePreserveQuantities),
        ("package metadata preserves product details", ProductSystemTests.PackageMetadataPreservesVariantEffectsQualityAndHistory),
        ("spawn product debug command creates product instance", ProductSystemTests.SpawnProductDebugCommandCreatesExpectedInstance),
        ("money deposits respect weekly cap and withdrawals do not reduce cap", MoneyEconomyTests.DepositsRespectWeeklyCapAndWithdrawalsDoNotReduceCap),
        ("money ATM cap resets on new week", MoneyEconomyTests.CapResetsOnNewWeek),
        ("business laundering starts and completes", MoneyEconomyTests.LaunderingStartAndComplete),
        ("money rejects insufficient cash", MoneyEconomyTests.InsufficientCashCannotDepositOrLaunder),
        ("business laundering capacity is enforced across queue", MoneyEconomyTests.LaunderingCapacityIsEnforcedAcrossQueue),
        ("net worth includes inventory property and business values", MoneyEconomyTests.NetWorthIncludesInventoryPropertyBusinessValues),
        ("money debug commands set cash and account", MoneyEconomyTests.DebugCommandsSetCashAndAccount),
        ("employee grower selects assigned station task", EmployeeAutomationTests.GrowerSelectsAssignedStationTask),
        ("employee technician selects processor task", EmployeeAutomationTests.TechnicianSelectsProcessorTask),
        ("employee payment controls availability", EmployeeAutomationTests.PaymentControlsEmployeeAvailability),
        ("handler uses highest priority route", EmployeeAutomationTests.HandlerUsesHighestPriorityAvailableRoute),
        ("handler reports blocked route", EmployeeAutomationTests.HandlerReportsBlockedRoute),
        ("grower reports missing input", EmployeeAutomationTests.GrowerReportsMissingInputWhenSuppliesAreAbsent),
        ("employee reports no bed locker", EmployeeAutomationTests.NoAccommodationReportsBedLockerReason),
        ("employee reports full output", EmployeeAutomationTests.StationReportsFullOutputReason),
        ("employee reports no task", EmployeeAutomationTests.CleanerReportsNoTaskWhenPropertyIsClean),
        ("phone navigation pauses only single-player", PhoneUiTests.AppNavigationPausesOnlySinglePlayer),
        ("product price editing updates listing", PhoneUiTests.ProductPriceEditingUpdatesListing),
        ("broker assignment calls service", PhoneUiTests.BrokerAssignmentCallsService),
        ("message list updates when service changes", PhoneUiTests.MessageListUpdatesWhenServiceChanges),
        ("business ledger shows status display", PhoneUiTests.BusinessLedgerShowsStatusDisplay),
        ("tutorial quest progression", TutorialQuestTests.ProgressesThroughOnboardingSteps),
        ("tutorial quest persistence", TutorialQuestTests.PersistsQuestProgressThroughSaveRoundTrip),
        ("tutorial reward grants", TutorialQuestTests.GrantsTutorialRewardsOnce),
        ("tutorial blocked hints", TutorialQuestTests.ReturnsBlockedStepHintsAndTutorialCard),
        ("property purchase checks requirements", PropertyPurchaseChecksRequirements),
        ("property catalog loads top-level arrays", PropertyCatalogLoadsTopLevelArrays),
        ("build mode validates placement and registrations", BuildModeValidatesPlacementAndRegistrations),
        ("property placed object persistence round trips", PropertyPlacedObjectPersistenceRoundTrips),
        ("property employee cap lookup uses definitions", PropertyEmployeeCapLookupUsesDefinitions),
        ("business build areas reject employee support by default", BusinessBuildAreasRejectEmployeeSupportByDefault),
        ("property world catalog rejects unknown markers", PropertyWorldCatalogRejectsUnknownMarkers),
        ("save serialization round trips stable state", SaveRoundTripTests.SerializationRoundTripPreservesAllSectionsAndStableIds),
        ("save serialization uses stable IDs", SaveRoundTripTests.SerializedSaveUsesStableIdFieldsInsteadOfIndexFields),
        ("save load backs up before migration", SaveMigrationTests.LoadCreatesBackupBeforeApplyingMigration),
        ("save load marks missing content", SaveMigrationTests.LoadMarksMissingContentAndKeepsOriginalStableId),
        ("save debug registers hooks", SaveDebugCommandTests.RegistersNhSaveAndNhLoadHooks),
        ("save debug hooks round trip", SaveDebugCommandTests.NhSaveAndNhLoadRoundTripThroughCallableHooks),
        ("rival influence changes from territory actions", RivalInfluenceChangesFromTerritoryActions),
        ("rival truce restricts competition and hostile events", RivalTruceRestrictsCompetitionAndHostileEvents),
        ("rival hostile state generates pressure events", RivalHostileStateGeneratesPressureEvents),
        ("rival tribute deadlines escalate hostility", RivalTributeDeadlinesEscalateHostility),
        ("rival defeated state blocks future pressure", RivalDefeatedStateBlocksFuturePressure),
        ("rival save snapshot round trips influence and deadline", RivalSaveSnapshotRoundTripsInfluenceAndDeadline),
        ("rival world planner creates deterministic marker", RivalWorldPlannerCreatesDeterministicMarker),
        ("police state transitions cover triggers", PoliceSystemTests.StateTransitionsCoverPoliceTriggers),
        ("police search confiscates contraband and fines", PoliceSystemTests.BodyAndVehicleSearchConfiscatesContrabandAndFines),
        ("police body search allows one hidden item", PoliceSystemTests.BodySearchAllowsOneHiddenItem),
        ("police line of sight and debug wanted command work", PoliceSystemTests.LineOfSightSuspicionAndDebugWantedCommandWork),
        ("police evasion completion clears wanted state", PoliceSystemTests.EvasionCompletionClearsWantedState),
        ("checkpoint active windows drive barriers", CheckpointTests.CheckpointActiveWindowsDriveBarriers),
        ("vehicle purchase from Harbor Auto creates owned trunk", VehiclePurchaseFromHarborAutoCreatesOwnedTrunk),
        ("vehicle trunk inventory persists through snapshot", VehicleTrunkInventoryPersistsThroughSnapshot),
        ("vehicle cargo transfer moves stacks", VehicleCargoTransferMovesStacks),
        ("vehicle marker registration maps owned vehicles", VehicleMarkerRegistrationMapsOwnedVehicles),
        ("vehicle checkpoint search exposes trunk contents", VehicleCheckpointSearchExposesTrunkContents),
        ("pickpocket timing outcomes drive NPC and police", SideActivityTests.PickpocketTimingOutcomesDriveNpcAndPolice),
        ("UI timing minigame evaluates green-zone", SideActivityTests.UiTimingMinigameEvaluatesGreenZone),
        ("casino high-card handles win push and loss", SideActivityTests.CasinoHighCardHandlesWinPushAndLoss),
        ("pawn valuation pays condition-adjusted cash", SideActivityTests.PawnValuationPaysConditionAdjustedCash),
        ("trash deposits pay accepted items", SideActivityTests.TrashDepositsPayAcceptedItems),
        ("graffiti reduces influence and awards XP", SideActivityTests.GraffitiReducesInfluenceAndAwardsXp),
        ("vandalism disables machine for a day and creates police risk", SideActivityTests.VandalismDisablesMachineForADayAndCreatesPoliceRisk),
        ("supplier unlock thresholds expose meetup and app access", SupplierDeadDropTests.UnlockThresholdsExposeMeetupsAndDeliveryApp),
        ("supplier message orders enforce default dead-drop limit", SupplierDeadDropTests.MessageOrdersEnforceDefaultDeadDropLimit),
        ("supplier order timer uses thirty minutes per item", SupplierDeadDropTests.OrderTimerUsesThirtyMinutesPerItem),
        ("supplier ready order creates map marker", SupplierDeadDropTests.ReadyOrderCreatesMapMarker),
        ("supplier debt reduces limits and blocks orders", SupplierDeadDropTests.DebtReducesLimitsAndBlocksOrders),
        ("supplier order snapshot preserves drop timer and stable IDs", SupplierDeadDropTests.OrderSnapshotPreservesDropTimerAndStableIds),
        ("supplier loader reads content pack shape", SupplierDeadDropTests.SupplierLoaderReadsContentPackShape)
    };

    public static int Main()
    {
        int failures = 0;

        foreach ((string name, Action body) in Tests)
        {
            try
            {
                body();
                Console.WriteLine($"PASS {name}");
            }
            catch (Exception ex)
            {
                failures++;
                Console.WriteLine($"FAIL {name}: {ex.Message}");
            }
        }

        return failures == 0 ? 0 : 1;
    }

    private static void RegistryLoadsTinyFixture()
    {
        string json = ReadFixture("effects.valid.json");
        var loader = new JsonRegistryLoader();

        RegistryLoadResult result = loader.LoadCategory(json, "effects.valid.json");

        Assert(result.Success, "Expected fixture to load successfully.");
        Assert(result.Category is not null, "Expected category.");
        Assert(result.Category!.Kind == "effects", "Expected effects category.");
        Assert(result.Category.Records.Count == 2, "Expected two records.");
    }

    private static void RegistryRejectsDuplicateIds()
    {
        string json = ReadFixture("effects.duplicate.json");
        var loader = new JsonRegistryLoader();

        RegistryLoadResult result = loader.LoadCategory(json, "effects.duplicate.json");

        Assert(!result.Success, "Expected duplicate IDs to fail loading.");
        Assert(result.Validation.Issues.Any(issue => issue.Code == "registry.duplicate_id"), "Expected duplicate ID validation issue.");
    }

    private static void RivalEventRegistryMapsAuthoredFields()
    {
        string json = """
            {
              "schemaVersion": 1,
              "kind": "rival_events",
              "items": [
                {
                  "id": "rival_event.blacklight_goon_ambush",
                  "displayName": "Blacklight Goon Ambush",
                  "summary": "Placeholder ambush pressure.",
                  "eventKind": "GoonAmbush",
                  "districtId": "district.rainmarket",
                  "minRivalState": "Hostile",
                  "minInfluence": 50,
                  "weight": 2
                }
              ]
            }
            """;
        var loader = new JsonRegistryLoader();

        RegistryLoadResult result = loader.LoadCategory(json, "rival_events.inline.json");
        RivalEventDefinition definition = RivalEventDefinitionRegistry.FromRecord(result.Category!.Records.First().Value);

        Assert(result.Success, "Expected rival event fixture to load.");
        Assert(definition.EventId == "rival_event.blacklight_goon_ambush", "Expected rival event ID to map.");
        Assert(definition.Kind == RivalEventKind.GoonAmbush, "Expected rival event kind to map.");
        Assert(definition.DistrictId == "district.rainmarket", "Expected rival district to map.");
        Assert(definition.MinRivalState == RivalState.Hostile, "Expected min state to map.");
        Assert(definition.MinInfluence == 50, "Expected min influence to map.");
        Assert(definition.Weight == 2, "Expected weight to map.");
    }

    private static void BrokerRegistryRecordMapsAuthoredFields()
    {
        string json = """
            {
              "schemaVersion": 1,
              "kind": "brokers",
              "items": [
                {
                  "id": "broker.joss_signal",
                  "displayName": "Joss Signal",
                  "districtId": "lantern_row",
                  "hireCost": 500,
                  "revenueCut": 0.2,
                  "inventorySlots": 4,
                  "customerCap": 3
                }
              ]
            }
            """;
        var loader = new JsonRegistryLoader();

        RegistryLoadResult result = loader.LoadCategory(json, "brokers.inline.json");
        BrokerDefinition definition = BrokerDefinitionRegistry.FromRecord(result.Category!.Records.First().Value);

        Assert(result.Success, "Expected broker fixture to load.");
        Assert(definition.BrokerId == "broker.joss_signal", "Expected broker ID to map.");
        Assert(definition.DistrictId == "lantern_row", "Expected district ID to map.");
        Assert(definition.HireCost == 500, "Expected hire cost to map.");
        Assert(definition.RevenueCutRate == 0.2m, "Expected revenue cut to map.");
        Assert(definition.InventorySlots == 4, "Expected inventory slot count to map.");
        Assert(definition.CustomerCap == 3, "Expected customer cap to map.");
    }

    private static void BrokerCutCalculationStoresPlayerEarnings()
    {
        BrokerDefinition definition = CreateBroker(revenueCutRate: 0.25m);
        BrokerState state = CreateHiredState(definition);
        var service = new BrokerService();

        service.AssignCustomer(definition, state, "customer.mira_quay");
        service.StockInventory(definition, state, CreateStock(unitPrice: 100));

        BrokerSalesTickResult tick = service.SimulateSalesTick(
            definition,
            state,
            new[] { new BrokerCustomerDemand("customer.mira_quay", isUnlocked: true, unitsRequested: 1).AcceptsProduct("product.neon_wafer") });

        Assert(tick.GrossRevenue == 100, "Expected one sale at full unit price.");
        Assert(tick.BrokerCut == 25, "Expected broker to keep 25 cash.");
        Assert(tick.PlayerEarnings == 75, "Expected player earnings after cut.");
        Assert(state.StoredCash == 75, "Expected broker to store only player earnings.");
    }

    private static void BrokerEnforcesCustomerCap()
    {
        BrokerDefinition definition = CreateBroker(customerCap: 1);
        BrokerState state = CreateHiredState(definition);
        var service = new BrokerService();

        BrokerActionResult first = service.AssignCustomer(definition, state, "customer.mira_quay");
        BrokerActionResult second = service.AssignCustomer(definition, state, "customer.tavi_lamp");

        Assert(first.Success, "Expected first assignment to succeed.");
        Assert(!second.Success, "Expected second assignment to fail at cap.");
        Assert(second.Reason == "customer_cap_reached", "Expected cap failure reason.");
        Assert(state.AssignedCustomerIds.Count == 1, "Expected only one assigned customer.");
    }

    private static void BrokerSplitsPackagedInventoryIntoSaleUnits()
    {
        BrokerDefinition definition = CreateBroker();
        BrokerState state = CreateHiredState(definition);
        var service = new BrokerService();

        service.AssignCustomer(definition, state, "customer.mira_quay");
        service.StockInventory(definition, state, CreateStock(packageCount: 1, unitsPerPackage: 5));

        BrokerSalesTickResult tick = service.SimulateSalesTick(
            definition,
            state,
            new[] { new BrokerCustomerDemand("customer.mira_quay", isUnlocked: true, unitsRequested: 3).AcceptsProduct("product.neon_wafer") });

        Assert(tick.UnitsSold == 3, "Expected jar to split into individual sale units.");
        Assert(state.Inventory.Single().SaleUnitCount == 2, "Expected two internal sale units remaining.");
    }

    private static void BrokerSellsUnlistedSuppliedProduct()
    {
        BrokerDefinition definition = CreateBroker();
        BrokerState state = CreateHiredState(definition);
        var service = new BrokerService();

        service.AssignCustomer(definition, state, "customer.mira_quay");
        service.StockInventory(definition, state, CreateStock(isListed: false));

        BrokerSalesTickResult tick = service.SimulateSalesTick(
            definition,
            state,
            new[] { new BrokerCustomerDemand("customer.mira_quay", isUnlocked: true, unitsRequested: 1).AcceptsProduct("product.neon_wafer") });

        Assert(tick.UnitsSold == 1, "Expected broker to sell supplied inventory even when product manager listing is off.");
    }

    private static void BrokerStoredCashCollectionEmptiesBalance()
    {
        BrokerDefinition definition = CreateBroker();
        BrokerState state = CreateHiredState(definition);
        state.StoredCash = 312;
        var service = new BrokerService();

        BrokerActionResult collected = service.CollectCash(definition, state);

        Assert(collected.Success, "Expected cash collection to succeed.");
        Assert(collected.Amount == 312, "Expected collected amount to be returned.");
        Assert(state.StoredCash == 0, "Expected stored cash to clear after collection.");
    }

    private static void ContentRegistryLoadsValidPack()
    {
        ContentRegistryBuildResult result = BuildContentRegistry(ValidContentPackJson);

        Assert(result.IsValid, result.Log.Format());
        Assert(result.Registry is not null, "Expected content registry.");
        Assert(result.Registry!.Effects.TryGet("rush", out EffectDef effect), "Expected rush effect lookup.");
        Assert(effect.DisplayName == "Rush", "Expected stable ID lookup to return Rush.");
        Assert(result.Registry.Districts.Get("rust_quay").DisplayName == "Rust Quay", "Expected district lookup.");
    }

    private static void ContentRegistryRejectsDuplicateIds()
    {
        string json = ValidContentPackJson.Replace("\"id\": \"calm\", \"displayName\": \"Calm\"", "\"id\": \"rush\", \"displayName\": \"Calm\"");

        ContentRegistryBuildResult result = BuildContentRegistry(json);

        Assert(!result.IsValid, "Expected duplicate IDs to fail content registry build.");
        Assert(
            result.Log.Messages.Any(message =>
                message.Code == "NHREG005" &&
                message.Path == "effects[1].id" &&
                message.Message.Contains("Duplicate EffectDef id 'rush'")),
            "Expected readable duplicate ID validation message.");
    }

    private static void ContentRegistryRejectsMissingReferences()
    {
        string json = ValidContentPackJson.Replace("\"baseEffectId\": \"rush\"", "\"baseEffectId\": \"missing_effect\"");

        ContentRegistryBuildResult result = BuildContentRegistry(json);

        Assert(!result.IsValid, "Expected missing reference to fail content registry build.");
        Assert(
            result.Log.Messages.Any(message =>
                message.Code == "NHREG007" &&
                message.Path == "additives[0].baseEffectId" &&
                message.Message.Contains("Unknown effect id 'missing_effect'")),
            "Expected readable missing reference validation message.");
    }

    private static void ContentRegistryRejectsSchemaMismatch()
    {
        string json = ValidContentPackJson.Replace("\"schemaVersion\": 1", "\"schemaVersion\": 999");

        ContentRegistryBuildResult result = BuildContentRegistry(json);

        Assert(!result.IsValid, "Expected schema mismatch to fail content registry build.");
        Assert(
            result.Log.Messages.Any(message =>
                message.Code == "NHREG001" &&
                message.Path == "schemaVersion" &&
                message.Message.Contains("Expected 1")),
            "Expected readable schema mismatch validation message.");
    }

    private static void ContentRegistryExposesReloadDebugHook()
    {
        var router = new DebugCommandRouter();
        int reloadCount = 0;
        ContentRegistryDebugHooks.RegisterReloadDataCommand(router, () =>
        {
            reloadCount++;
            return BuildContentRegistry(ValidContentPackJson);
        });

        bool handled = router.TryExecute("nh_reload_data", out string output);

        Assert(handled, "Expected nh_reload_data to be handled.");
        Assert(reloadCount == 1, "Expected reload hook to run once.");
        Assert(output.Contains("reloaded successfully"), "Expected readable reload result.");
    }

    private static void ContentRegistryLoadsBaselineV1DataPack()
    {
        ContentRegistryBuildResult result = BuildContentRegistryDirectory(FindDataDirectory());

        Assert(result.IsValid, result.Log.Format());
        Assert(result.Registry is not null, "Expected baseline V1 registry.");
        ContentRegistry registry = result.Registry!;

        Assert(registry.Effects.All.Count == 16, "Expected 16 effects.");
        Assert(registry.Additives.All.Count == 16, "Expected 16 additives.");
        Assert(registry.Products.All.Count == 8, "Expected 8 base products.");
        Assert(registry.Packages.All.Count == 3, "Expected 3 package types.");
        Assert(registry.Customers.All.Count == 48, "Expected 48 customers.");
        Assert(registry.Brokers.All.Count == 6, "Expected 6 brokers.");
        Assert(registry.Suppliers.All.Count == 4, "Expected 4 suppliers.");
        Assert(registry.EmployeeRoles.All.Count == 4, "Expected 4 employee roles.");
        Assert(registry.Vehicles.All.Count == 7, "Expected 7 vehicles.");
        Assert(registry.Properties.All.Count == 9, "Expected 9 properties.");
        Assert(registry.Businesses.All.Count == 4, "Expected 4 businesses.");
        Assert(registry.Districts.All.Count == 7, "Expected six districts plus Storm Drains.");
        Assert(registry.PoliceRules.All.Count == 7, "Expected one police rule per district.");
        Assert(registry.Weather.All.Count == 6, "Expected 6 weather events.");
        Assert(registry.RivalEvents.All.Count == 9, "Expected 9 rival events.");
        Assert(registry.Districts.Contains("storm_drains"), "Expected Storm Drains special district.");
        Assert(registry.Additives.All.Values.All(additive => additive.ReplacementRules.Count > 0), "Expected every additive to have replacement rules.");
    }

    private static ContentRegistryBuildResult BuildContentRegistry(string json)
    {
        var loader = new JsonContentPackLoader();
        return new ContentRegistryBuilder().Build(loader.LoadJson(json));
    }

    private static ContentRegistryBuildResult BuildContentRegistryDirectory(string directory)
    {
        var loader = new JsonContentPackLoader();
        return new ContentRegistryBuilder().Build(loader.LoadDirectory(directory));
    }

    private static string FindDataDirectory()
    {
        DirectoryInfo? current = new(AppContext.BaseDirectory);
        while (current != null)
        {
            string candidate = Path.Combine(current.FullName, "data");
            if (File.Exists(Path.Combine(candidate, "effects.json")))
            {
                return candidate;
            }

            current = current.Parent;
        }

        throw new DirectoryNotFoundException("Could not locate the repository data directory.");
    }

    private static void StationWaitsForMissingInput()
    {
        ProductionStation station = CreateStation("station.packaging_bench", "recipe.pouch_neon");

        Assert(station.State == ProductionStationState.WaitingForInputs, "Expected station to wait for missing inputs.");
        StationStepResult result = station.StartProcessing();

        Assert(!result.Success, "Expected start to fail without inputs.");
        Assert(result.State == ProductionStationState.WaitingForInputs, "Expected missing input state.");
    }

    private static void StationTimerCompletesOutput()
    {
        ProductionStation station = CreateStation("station.grow_pod", "recipe.bloom_start");
        station.AddInput("input.tray", "item.bloom_starter", 2);

        Assert(station.State == ProductionStationState.Ready, "Expected station to become ready.");
        Assert(station.StartProcessing().Success, "Expected station to start.");
        Assert(station.State == ProductionStationState.Processing, "Expected station to process.");

        station.Tick(4);
        Assert(station.State == ProductionStationState.Processing, "Expected station to keep processing before timer completion.");
        station.Tick(6);

        Assert(station.State == ProductionStationState.Complete, "Expected station to complete after timer.");
        Assert(OutputQuantity(station, "item.bloom_fresh") == 3, "Expected recipe output quantity.");
    }

    private static void StationWaitsWhenOutputBlocked()
    {
        ProductionStation station = CreateStation("station.packaging_bench", "recipe.pouch_neon");
        station.AddInput("input.surface", "item.neon_loose", 2);

        Assert(station.StartProcessing().Success, "Expected station to start.");
        Assert(station.AddOutput("output.packages", "item.placeholder", 24), "Expected output slot to be fillable during processing.");

        StationStepResult result = station.Tick(5);

        Assert(!result.Success, "Expected completion to wait for output space.");
        Assert(station.State == ProductionStationState.WaitingForOutputSpace, "Expected blocked output state.");
        Assert(station.PendingOutputs.Count == 1, "Expected output to remain pending.");

        Assert(station.RemoveOutput("output.packages", "item.placeholder", 24), "Expected output slot cleanup.");
        station.Tick(0);

        Assert(station.State == ProductionStationState.Complete, "Expected station to complete once output space exists.");
        Assert(OutputQuantity(station, "item.neon_pouch") == 2, "Expected pending output to be placed.");
    }

    private static void StationSaveLoadPreservesProcessingTimer()
    {
        StationTypeCatalog stationTypes = StationTypeCatalog.CreateDefault();
        RecipeCatalog recipes = CreateRecipeCatalog();
        ProductionStation station = CreateStation("station.spark_processor", "recipe.spark_batch", stationTypes, recipes);
        station.AddInput("input.processor", "item.spark_kit", 1);
        station.AddInput("input.processor", "item.lumen_salt", 1);

        Assert(station.StartProcessing().Success, "Expected station to start.");
        station.Tick(7);

        ProductionStationSnapshot snapshot = station.CreateSnapshot();
        ProductionStation loaded = ProductionStation.FromSnapshot(snapshot, stationTypes, recipes);

        Assert(loaded.State == ProductionStationState.Processing, "Expected loaded station to remain processing.");
        Assert(loaded.RemainingSeconds == 5, "Expected remaining timer to persist.");

        loaded.Tick(5);

        Assert(loaded.State == ProductionStationState.Complete, "Expected loaded station to finish.");
        Assert(OutputQuantity(loaded, "item.spark_crystal") == 2, "Expected loaded station output.");
    }

    private static void StationProducesRecipeOutput()
    {
        ProductionStation station = CreateStation("station.velvet_kettle", "recipe.velvet_brew");
        station.AddInput("input.kettle", "item.velvet_petal", 2);
        station.AddInput("input.kettle", "item.echo_syrup", 1);

        Assert(station.StartProcessing().Success, "Expected station to start.");
        station.Tick(15);

        Assert(station.State == ProductionStationState.Complete, "Expected station to complete.");
        Assert(OutputQuantity(station, "item.velvet_goods") == 1, "Expected exact recipe output.");
        Assert(InputQuantity(station, "item.velvet_petal") == 0, "Expected consumed inputs.");
    }

    private static void DefaultStationTypesIncludeProductionSet()
    {
        StationTypeCatalog stationTypes = StationTypeCatalog.CreateDefault();
        string[] expected =
        {
            "station.grow_pod",
            "station.drying_rack",
            "station.mixing_bench",
            "station.packaging_bench",
            "station.crate_press",
            "station.spark_processor",
            "station.spore_bed",
            "station.velvet_kettle"
        };

        foreach (string id in expected)
        {
            Assert(stationTypes.TryGet(new StableId(id), out StationDefinition? stationType) && stationType is not null, $"Expected station type '{id}'.");
            Assert(stationType.InputSlots.Count > 0, $"Expected station type '{id}' input slots.");
            Assert(stationType.OutputSlots.Count > 0, $"Expected station type '{id}' output slots.");
        }
    }

    private static void CustomerUnlockRequiresContactAndSample()
    {
        CustomerDefinition customer = CreateCustomer();
        CustomerState state = customer.CreateInitialState();
        var unlocks = new CustomerUnlockService();

        bool unlockedByContact = unlocks.RecordContact(state);
        Assert(!unlockedByContact, "Contact alone should not unlock a customer.");
        Assert(!state.IsUnlocked, "Customer should remain locked until a free sample is given.");

        bool unlockedBySample = unlocks.GiveFreeSample(state, "product.neon_wafer");
        Assert(unlockedBySample, "Sample after contact should unlock the customer.");
        Assert(state.IsUnlocked, "Customer should be unlocked after contact and sample.");
    }

    private static void CustomerRegistryRecordMapsAuthoredFields()
    {
        const string json = @"{
          ""schemaVersion"": 1,
          ""kind"": ""customers"",
          ""items"": [
            {
              ""id"": ""customer.mira_quay"",
              ""displayName"": ""Mira Quay"",
              ""districtId"": ""rust_quay"",
              ""standard"": ""Low"",
              ""favoriteEffects"": [""calm"", ""glow""],
              ""productAffinities"": { ""product.neon_wafer"": 0.7 },
              ""baseBudget"": 120,
              ""minOrdersPerWeek"": 1,
              ""maxOrdersPerWeek"": 3,
              ""orderTime"": ""19:30"",
              ""preferredDay"": ""Tuesday"",
              ""callPoliceChance"": 0.1,
              ""relationship"": 0,
              ""dependence"": 0
            }
          ]
        }";

        RegistryLoadResult result = new JsonRegistryLoader().LoadCategory(json, "customers.inline.json");
        Assert(result.Success, "Expected customer registry fixture to load.");
        CustomerDefinition customer = CustomerDefinitionRegistry.FromRecord(result.Category!.Records.Values.Single());

        Assert(customer.Id == "customer.mira_quay", "Expected stable customer ID.");
        Assert(customer.DistrictId == "rust_quay", "Expected district field.");
        Assert(customer.Standard == CustomerStandard.Low, "Expected parsed standard.");
        Assert(customer.OrderTimeMinute == 19 * 60 + 30, "Expected parsed HH:mm order time.");
        Assert(customer.PreferredDay == GameWeekDay.Tuesday, "Expected parsed preferred day.");
        AssertApproximately(0.7, customer.ProductAffinities["product.neon_wafer"], 0.0001, "Expected product affinity.");
    }

    private static void CustomerContentDefMapsLegacyFields()
    {
        var content = new CustomerDef
        {
            Id = "cust_nia_voss",
            DisplayName = "Nia Voss",
            DistrictId = "rust_quay",
            MinQuality = "Premium",
            FavoriteEffectIds = new List<string> { "calm" },
            ProductAffinityIds = new List<string> { "bloom_seafoam" },
            BaseBudget = 110,
            MinOrdersPerWeek = 1,
            MaxOrdersPerWeek = 2,
            PoliceCallChance = 0.01
        };

        CustomerDefinition customer = CustomerDefinitionRegistry.FromContentDef(content);

        Assert(customer.Standard == CustomerStandard.High, "Expected legacy premium quality to map to high customer standard.");
        Assert(customer.PreferredDay == GameWeekDay.Any, "Expected missing preferred day to default to any day.");
        Assert(customer.OrderTimeMinute == 19 * 60, "Expected missing order time to default to evening demand.");
        Assert(customer.FavoriteEffectIds.Single() == "calm", "Expected legacy favorite effects.");
        AssertApproximately(1.0, customer.ProductAffinities["bloom_seafoam"], 0.0001, "Expected legacy affinity IDs to become full affinities.");
        AssertApproximately(0.01, customer.CallPoliceChance, 0.0001, "Expected legacy police call chance.");
    }

    private static void CustomerOrderFrequencyInterpolatesFromInterest()
    {
        CustomerDefinition customer = CreateCustomer(minOrdersPerWeek: 2.0, maxOrdersPerWeek: 6.0);
        CustomerState state = customer.CreateInitialState();
        state.Relationship = 0.25;
        state.Dependence = 0.75;
        var demand = new CustomerDemandService();

        double ordersPerWeek = demand.CalculateOrdersPerWeek(customer, state);

        AssertApproximately(5.0, ordersPerWeek, 0.0001, "Expected demand to use max(relationship, dependence).");
    }

    private static void CustomerOrdersGenerateOnlyInsideWindow()
    {
        CustomerDefinition customer = CreateCustomer(orderTimeMinute: 19 * 60 + 30, preferredDay: GameWeekDay.Tuesday);
        CustomerState state = customer.CreateInitialState();
        state.IsUnlocked = true;
        var demand = new CustomerDemandService();
        long tuesdayStart = CustomerDemandService.MinutesPerDay;
        long windowStart = tuesdayStart + 19 * 60 + 30;

        Assert(!demand.TryGenerateOrder(customer, state, windowStart - 1, 1.0).Generated, "Order should not generate before the window.");

        CustomerOrderGenerationResult result = demand.TryGenerateOrder(customer, state, windowStart, 1.0);
        Assert(result.Generated, "Order should generate at the start of the preferred two-hour window.");
        Assert(result.Order is not null, "Generated order should be present.");
        Assert(result.Order!.ExpiresWorldMinute == windowStart + CustomerDemandService.OrderWindowMinutes, "Order expiry should be two hours after window start.");
        Assert(result.Order.MessageBody.Contains("Mira Quay"), "Order message should name the customer.");

        Assert(!demand.TryGenerateOrder(customer, state, windowStart + 60, 1.0).Generated, "A second order should not generate in the same window.");

        CustomerState lateState = customer.CreateInitialState();
        lateState.IsUnlocked = true;
        Assert(!demand.TryGenerateOrder(customer, lateState, windowStart + CustomerDemandService.OrderWindowMinutes + 1, 1.0).Generated, "Order should not generate after the two-hour window.");
    }

    private static void CustomerBudgetScalesByRankUpToCap()
    {
        CustomerDefinition customer = CreateCustomer(baseBudget: 100);
        var demand = new CustomerDemandService();

        Assert(demand.CalculateBudget(customer, 2.5) == 250, "Budget should scale by rank multiplier.");
        Assert(demand.CalculateBudget(customer, 12.0) == 1000, "Budget should cap at the default 10x multiplier.");
    }

    private static void DirectSaleAcceptanceFormulaIsDeterministic()
    {
        CustomerDefinition customer = CreateCustomer(
            standard: CustomerStandard.Medium,
            favoriteEffectIds: new[] { "calm", "glow" },
            productAffinities: new Dictionary<string, double> { { "product.neon_wafer", 0.5 } });
        CustomerState state = customer.CreateInitialState();
        state.Relationship = 0.5;
        var sale = new DirectSaleService();
        var offer = new DirectSaleOffer(
            "product.neon_wafer",
            new[] { "calm" },
            CustomerStandard.High,
            100,
            125,
            0.25,
            0.5);

        double score = sale.CalculateAcceptanceScore(customer, state, offer);
        AssertApproximately(0.6375, score, 0.0001, "Acceptance formula should match the authored component weights.");

        DirectSaleResult result = sale.ResolveOffer(customer, state, offer, acceptanceRoll: 0.1, policeRoll: 0.99);
        Assert(result.Accepted, "Offer should be accepted when roll is below score and score reaches threshold.");
        Assert(result.CashDelta == 125, "Accepted sale should grant asking price cash.");
        Assert(state.Relationship > 0.5, "Accepted sale should increase relationship.");
        Assert(state.Dependence > 0.0, "Accepted sale should increase dependence from fictional dependence potential.");
    }

    private static void DirectSaleRejectionCanTriggerPoliceRisk()
    {
        CustomerDefinition customer = CreateCustomer(callPoliceChance: 0.25);
        CustomerState state = customer.CreateInitialState();
        state.Relationship = 0.2;
        var sale = new DirectSaleService();

        DirectSaleResult rejectedWithCall = sale.RejectSale(customer, state, "manual_reject", 0.2, policeRoll: 0.1);
        Assert(!rejectedWithCall.Accepted, "Rejected sale should not be accepted.");
        Assert(rejectedWithCall.PoliceCalled, "Police call should trigger when roll is below chance.");
        AssertApproximately(0.17, state.Relationship, 0.0001, "Rejected sale should reduce relationship.");

        DirectSaleResult rejectedWithoutCall = sale.RejectSale(customer, state, "manual_reject", 0.2, policeRoll: 0.3);
        Assert(!rejectedWithoutCall.PoliceCalled, "Police call should not trigger when roll is above chance.");
    }

    private static void PropertyPurchaseChecksRequirements()
    {
        PropertyCatalog catalog = CreatePropertyCatalog();
        var service = new PropertyPurchaseService(catalog);
        var portfolio = new PropertyPortfolio();

        var lockedWallet = new PropertyWallet(1_000, Array.Empty<string>());
        PropertyPurchaseResult locked = service.TryPurchase(portfolio, new StableId("property.tidewalk_room"), lockedWallet);
        Assert(!locked.Success && locked.Reason == "district_locked", "Expected locked district to block purchase.");

        var poorWallet = new PropertyWallet(200, new[] { "district.rainmarket" });
        PropertyPurchaseResult insufficient = service.TryPurchase(portfolio, new StableId("property.tidewalk_room"), poorWallet);
        Assert(!insufficient.Success && insufficient.Reason == "insufficient_account_balance", "Expected insufficient account balance to block purchase.");

        var wallet = new PropertyWallet(1_000, new[] { "district.rainmarket" });
        PropertyPurchaseResult purchased = service.TryPurchase(portfolio, new StableId("property.tidewalk_room"), wallet);
        Assert(purchased.Success, "Expected purchase to succeed.");
        Assert(portfolio.IsOwned("property.tidewalk_room"), "Expected property to be owned.");
        Assert(wallet.AccountBalance == 250, "Expected purchase price to be spent.");

        PropertyPurchaseResult duplicate = service.TryPurchase(portfolio, new StableId("property.tidewalk_room"), wallet);
        Assert(!duplicate.Success && duplicate.Reason == "already_owned", "Expected duplicate purchase to fail.");
    }

    private static void PropertyCatalogLoadsTopLevelArrays()
    {
        string propertiesJson = """
        {
          "schemaVersion": 1,
          "properties": [
            { "id": "tide_motel_room", "displayName": "Tide Motel Room", "districtId": "rust_quay", "price": 750, "buildableWidth": 4, "buildableDepth": 5, "loadingBays": 0, "employeeCap": 1, "baseTemperature": 20, "hasWater": true, "hasPower": true, "supportedFeatures": [ "storage" ] }
          ]
        }
        """;
        string businessesJson = """
        {
          "schemaVersion": 1,
          "businesses": [
            { "id": "saltlamp_laundry", "displayName": "Saltlamp Laundry", "districtId": "rust_quay", "price": 6000, "buildableWidth": 3, "buildableDepth": 3, "maxLaunderingAmount": 10000 }
          ]
        }
        """;

        PropertyCatalog catalog = PropertyCatalog.FromJsonDocuments(propertiesJson, businessesJson);

        Assert(catalog.TryGet("tide_motel_room", out PropertyDefinition? property) && property is not null, "Expected property data to load.");
        Assert(property!.BuildableSize == new BuildableSize(4, 5), "Expected property buildable width/depth.");
        Assert(property.EmployeeCap == 1, "Expected property employee cap.");
        Assert(catalog.TryGet("saltlamp_laundry", out PropertyDefinition? business) && business is not null, "Expected business data to load.");
        Assert(business!.Kind == PropertyKind.Business, "Expected business kind.");
        Assert(business.EmployeeCap == 0, "Expected business employee cap to default to zero.");
    }

    private static void BuildModeValidatesPlacementAndRegistrations()
    {
        PropertyCatalog catalog = CreatePropertyCatalog();
        var portfolio = new PropertyPortfolio();
        portfolio.AddOwned("property.tidewalk_room");
        BuildModeService buildMode = CreateBuildMode(catalog, portfolio);
        var propertyId = new StableId("property.tidewalk_room");

        PlacementResult container = buildMode.Place(propertyId, new StableId("build.locker"), new GridPosition(0, 0), BuildRotation.North, "locker-1");
        Assert(container.Success, "Expected locker placement to succeed.");

        PlacementResult overlap = buildMode.Place(propertyId, new StableId("build.mixing_bench"), new GridPosition(0, 0), BuildRotation.North, "bench-1");
        Assert(!overlap.Success && overlap.Reason == "overlaps_existing_object", "Expected overlap to be rejected.");

        PlacementResult outside = buildMode.Place(propertyId, new StableId("build.mixing_bench"), new GridPosition(3, 3), BuildRotation.East, "bench-2");
        Assert(!outside.Success && outside.Reason == "outside_buildable_area", "Expected rotated footprint to respect bounds.");

        PlacementResult station = buildMode.Place(propertyId, new StableId("build.mixing_bench"), new GridPosition(2, 0), BuildRotation.North, "bench-3");
        Assert(station.Success, "Expected station placement to succeed.");

        Assert(buildMode.Rotate(propertyId, "bench-3", BuildRotation.East).Success, "Expected rotation to succeed.");
        Assert(buildMode.Move(propertyId, "bench-3", new GridPosition(1, 1)).Success, "Expected move to succeed.");

        Assert(buildMode.GetContainerRegistrations(propertyId).Count == 1, "Expected one container registration.");
        PlacedObjectRegistration stationRegistration = buildMode.GetStationRegistrations(propertyId).Single();
        Assert(stationRegistration.Position == new GridPosition(1, 1), "Expected moved station registration position.");
        Assert(stationRegistration.RotationDegrees == BuildRotation.East, "Expected rotated station registration.");

        Assert(buildMode.Remove(propertyId, "locker-1").Success, "Expected remove to succeed.");
        Assert(buildMode.GetContainerRegistrations(propertyId).Count == 0, "Expected removed container to unregister.");
    }

    private static void PropertyPlacedObjectPersistenceRoundTrips()
    {
        PropertyCatalog catalog = CreatePropertyCatalog();
        var portfolio = new PropertyPortfolio();
        portfolio.AddOwned("property.tidewalk_room");
        BuildModeService buildMode = CreateBuildMode(catalog, portfolio);

        PlacementResult placed = buildMode.Place(
            new StableId("property.tidewalk_room"),
            new StableId("build.mixing_bench"),
            new GridPosition(1, 2),
            BuildRotation.East,
            "bench-save");

        Assert(placed.Success, "Expected object placement before save.");

        string json = JsonSerializer.Serialize(portfolio.ToSnapshot());
        PropertyPortfolioSnapshot? snapshot = JsonSerializer.Deserialize<PropertyPortfolioSnapshot>(json);
        Assert(snapshot is not null, "Expected snapshot to deserialize.");

        PropertyPortfolio loaded = PropertyPortfolio.FromSnapshot(snapshot!);
        BuildModeService loadedBuildMode = CreateBuildMode(catalog, loaded);
        PlacedObjectRegistration station = loadedBuildMode.GetStationRegistrations(new StableId("property.tidewalk_room")).Single();

        Assert(station.PlacedObjectId == "bench-save", "Expected placed object ID to persist.");
        Assert(station.Position == new GridPosition(1, 2), "Expected placed position to persist.");
        Assert(station.RotationDegrees == BuildRotation.East, "Expected rotation to persist.");
    }

    private static void PropertyEmployeeCapLookupUsesDefinitions()
    {
        PropertyCatalog catalog = CreatePropertyCatalog();

        Assert(catalog.GetEmployeeCap("property.tidewalk_room") == 2, "Expected property employee cap.");
        Assert(catalog.GetEmployeeCap("business.lantern_laundry") == 0, "Expected business employee cap to default to zero.");
        Assert(catalog.GetEmployeeCap("property.unknown") == 0, "Expected unknown employee cap to be zero.");
    }

    private static void BusinessBuildAreasRejectEmployeeSupportByDefault()
    {
        PropertyCatalog catalog = CreatePropertyCatalog();
        var portfolio = new PropertyPortfolio();
        portfolio.AddOwned("business.lantern_laundry");
        BuildModeService buildMode = CreateBuildMode(catalog, portfolio);
        var businessId = new StableId("business.lantern_laundry");

        PlacementResult storage = buildMode.Place(businessId, new StableId("build.locker"), new GridPosition(0, 0), BuildRotation.North, "business-locker");
        Assert(storage.Success, "Expected business storage placement to succeed.");

        PlacementResult employeeSupport = buildMode.Place(businessId, new StableId("build.worker_locker"), new GridPosition(1, 0), BuildRotation.North, "worker-locker");
        Assert(!employeeSupport.Success && employeeSupport.Reason == "feature_not_supported", "Expected business to reject employee support by default.");
    }

    private static void PropertyWorldCatalogRejectsUnknownMarkers()
    {
        PropertyCatalog catalog = CreatePropertyCatalog();
        var worldCatalog = new PropertyWorldCatalog(
            catalog.Definitions.Keys,
            new[] { new PropertyWorldEntry("property.tidewalk_room", new WorldPoint(1m, 0m, 2m)) });

        Assert(worldCatalog.TryGet("property.tidewalk_room", out PropertyWorldEntry? entry), "Expected world marker lookup.");
        Assert(entry!.Entrance == new WorldPoint(1m, 0m, 2m), "Expected marker position to persist.");

        bool threw = false;
        try
        {
            _ = new PropertyWorldCatalog(
                catalog.Definitions.Keys,
                new[] { new PropertyWorldEntry("property.missing", new WorldPoint(0m, 0m, 0m)) });
        }
        catch (InvalidOperationException)
        {
            threw = true;
        }

        Assert(threw, "Expected unknown property marker to be rejected.");
    }

    private static void VehiclePurchaseFromHarborAutoCreatesOwnedTrunk()
    {
        VehicleOwnershipService vehicles = CreateVehicleService();
        var wallet = new MoneyWallet(new MoneySnapshot { AccountBalance = 5000 });

        VehicleActionResult purchased = vehicles.PurchaseFromHarborAuto("rustline_compact", wallet);

        Assert(purchased.Success, "Expected Harbor Auto purchase to succeed.");
        Assert(wallet.AccountBalance == 2800, "Expected vehicle price to be deducted from account balance.");
        Assert(purchased.Vehicle is not null, "Expected purchased vehicle state.");
        Assert(purchased.Vehicle!.Definition.CargoSlots == 6, "Expected authored cargo slot count.");
        Assert(purchased.Vehicle.TrunkInventory.ContainerId == "vehicle_instance_rustline_compact_trunk", "Expected stable trunk container ID.");

        var player = new PlayerContext("player_primary");
        Assert(vehicles.EnterVehicle(player, purchased.Vehicle.VehicleInstanceId).Success, "Expected enter vehicle hook to succeed.");
        Assert(player.ActiveVehicleId == purchased.Vehicle.VehicleInstanceId, "Expected player active vehicle ID to be set.");
        Assert(purchased.Vehicle.IsOccupied, "Expected owned vehicle to be occupied.");
        Assert(vehicles.ExitVehicle(player).Success, "Expected exit vehicle hook to succeed.");
        Assert(!purchased.Vehicle.IsOccupied, "Expected owned vehicle to be unoccupied after exit.");
        Assert(vehicles.OpenTrunk(purchased.Vehicle.VehicleInstanceId).Success, "Expected trunk open hook to succeed.");
        Assert(purchased.Vehicle.IsTrunkOpen, "Expected trunk to be open.");
        Assert(vehicles.CloseTrunk(purchased.Vehicle.VehicleInstanceId).Success, "Expected trunk close hook to succeed.");
        Assert(!purchased.Vehicle.IsTrunkOpen, "Expected trunk to be closed.");
    }

    private static void VehicleTrunkInventoryPersistsThroughSnapshot()
    {
        VehicleOwnershipService vehicles = CreateVehicleService();
        var wallet = new MoneyWallet(new MoneySnapshot { AccountBalance = 5000 });
        OwnedVehicleState vehicle = vehicles.PurchaseFromHarborAuto("rustline_compact", wallet).Vehicle!;

        Assert(vehicle.TrunkInventory.Add("item.neon_pouch", 3).Success, "Expected cargo add to succeed.");

        VehicleOwnershipSnapshot snapshot = vehicles.ToSnapshot();
        VehicleOwnershipService loaded = CreateVehicleService();
        loaded.Load(snapshot);

        Assert(loaded.TryGetOwnedVehicle(vehicle.VehicleInstanceId, out OwnedVehicleState loadedVehicle), "Expected loaded vehicle.");
        Assert(loadedVehicle.TrunkInventory.Stacks.Count == 1, "Expected one persisted trunk stack.");
        Assert(loadedVehicle.TrunkInventory.Stacks[0].ItemId == "item.neon_pouch", "Expected item ID to persist.");
        Assert(loadedVehicle.TrunkInventory.Stacks[0].Quantity == 3, "Expected quantity to persist.");
        Assert(loadedVehicle.ParkingLocationId == "parking_harbor_auto", "Expected parking location to persist.");

        var saveGame = new SaveGame();
        vehicles.WriteToSaveGame(saveGame);
        VehicleOwnershipService loadedFromSave = CreateVehicleService();
        loadedFromSave.LoadFromSaveGame(saveGame);

        Assert(saveGame.Vehicles.Entries.Count == 1, "Expected vehicle save section.");
        Assert(saveGame.Inventory.Containers.Single().ContainerId == vehicle.TrunkInventory.ContainerId, "Expected trunk inventory container in save.");
        Assert(loadedFromSave.TryGetOwnedVehicle(vehicle.VehicleInstanceId, out OwnedVehicleState saveVehicle), "Expected vehicle from save game.");
        Assert(saveVehicle.TrunkInventory.Stacks.Single().Quantity == 3, "Expected trunk quantity from save game.");
    }

    private static void VehicleCargoTransferMovesStacks()
    {
        VehicleTrunkInventory source = new VehicleTrunkInventory("container.source", 2);
        VehicleTrunkInventory destination = new VehicleTrunkInventory("container.destination", 1);
        Assert(source.Add("item.neon_pouch", 5).Success, "Expected source cargo add.");

        VehicleCargoResult transferred = source.TransferTo(destination, "item.neon_pouch", 2);

        Assert(transferred.Success, "Expected cargo transfer to succeed.");
        Assert(source.Stacks[0].Quantity == 3, "Expected source quantity to decrease.");
        Assert(destination.Stacks.Count == 1, "Expected destination stack.");
        Assert(destination.Stacks[0].Quantity == 2, "Expected destination quantity to increase.");
    }

    private static void VehicleMarkerRegistrationMapsOwnedVehicles()
    {
        var markers = new MapMarkerManager();
        var registrar = new VehicleMarkerRegistrar();
        var sources = new[]
        {
            new VehicleMarkerSource
            {
                VehicleInstanceId = "vehicle_instance_rustline_compact",
                VehicleId = "rustline_compact",
                DisplayName = "Rustline Compact",
                IsOwned = true,
                ParkingLocationId = "parking_harbor_auto",
                Coordinate = new MapCoordinate(4, 0, 9)
            }
        };

        int registered = registrar.RegisterOwnedVehicles(sources, markers);

        Assert(registered == 1, "Expected one owned vehicle marker.");
        MapMarker marker = markers.Markers.Single(marker => marker.Id == "marker.vehicle.vehicle_instance_rustline_compact");
        Assert(marker.Kind == MapMarkerKind.Vehicle, "Expected vehicle marker category.");
        Assert(marker.SourceId == "vehicle_instance_rustline_compact", "Expected marker to target vehicle instance.");
        Assert(marker.LocationId == "parking_harbor_auto", "Expected parking marker location.");
    }

    private static void VehicleCheckpointSearchExposesTrunkContents()
    {
        VehicleOwnershipService vehicles = CreateVehicleService();
        var wallet = new MoneyWallet(new MoneySnapshot { AccountBalance = 5000 });
        OwnedVehicleState vehicle = vehicles.PurchaseFromHarborAuto("rustline_compact", wallet).Vehicle!;
        Assert(vehicle.TrunkInventory.Add("item.neon_pouch", 2).Success, "Expected trunk cargo.");
        var search = new VehicleCheckpointSearchHook(vehicles);

        bool found = search.TrySearchVehicle(vehicle.VehicleInstanceId, out VehicleSearchReport report);

        Assert(found, "Expected checkpoint search hook to find owned vehicle.");
        Assert(report.VehicleId == "rustline_compact", "Expected searched vehicle ID.");
        Assert(report.TrunkContainerId == vehicle.TrunkInventory.ContainerId, "Expected trunk container ID.");
        Assert(report.TrunkContents.Count == 1, "Expected one exposed trunk stack.");
        Assert(report.TrunkContents[0].ItemId == "item.neon_pouch", "Expected search to expose trunk item ID.");
        Assert(report.TrunkContents[0].Quantity == 2, "Expected search to expose trunk quantity.");
        Assert(VehiclePoliceSearchProvider.TryCreate(search, vehicle.VehicleInstanceId, out VehiclePoliceSearchProvider provider), "Expected police search adapter.");
        PoliceSearchItem exposed = provider.GetSearchableCargo().Single();
        Assert(exposed.ItemId == "item.neon_pouch", "Expected police search item ID.");
        Assert(exposed.ContainerId == vehicle.TrunkInventory.ContainerId, "Expected police search container ID.");
    }

    private static void RivalInfluenceChangesFromTerritoryActions()
    {
        var service = new RivalFactionService();
        service.EnsureDistrict("district.rainmarket", 40);

        RivalActionResult customer = service.RecordCustomerUnlocked("district.rainmarket", "customer.mira_quay", 10);
        Assert(customer.Success, "Expected customer unlock to reduce influence.");
        Assert(service.GetInfluence("district.rainmarket") == 32, "Expected customer unlock reduction.");

        RivalActionResult graffiti = service.RecordGraffiti("district.rainmarket", "graffiti.rainmarket_wall", 20);
        Assert(graffiti.Success, "Expected graffiti to reduce influence.");
        Assert(service.GetInfluence("district.rainmarket") == 20, "Expected graffiti reduction.");

        RivalActionResult goon = service.RecordGoonDefeated("district.rainmarket", "encounter.blacklight_test", 30);
        Assert(goon.Success, "Expected goon defeat to reduce influence.");
        Assert(service.GetInfluence("district.rainmarket") == 5, "Expected goon defeat reduction.");
    }

    private static void RivalTruceRestrictsCompetitionAndHostileEvents()
    {
        var service = new RivalFactionService();
        service.EnsureDistrict("district.rainmarket", 70);

        RivalActionResult offer = service.TryCreateTruceOffer("district.rainmarket", 100, 300);
        Assert(offer.Success, "Expected truce offer.");
        RivalActionResult accepted = service.AcceptTruce(120, 300);
        Assert(accepted.Success, "Expected truce acceptance.");
        Assert(service.State == RivalState.Truced, "Expected truced state.");

        var opportunities = new[]
        {
            new RivalCustomerOpportunity("customer.mira_quay", "district.rainmarket", false, false)
        };
        Assert(service.SelectRivalDealerTargets(opportunities, 18).Count == 0, "Expected truce to block rival dealers.");
        Assert(!service.RecordRivalDealerSale("district.rainmarket", "customer.mira_quay", 130).Success, "Expected truce to block rival dealer influence gain.");
        Assert(service.GenerateHostileEvents(new RivalEventGenerationRequest("district.rainmarket", 130, 18, "broker.joss_signal", "deaddrop.rainmarket_locker")).Count == 0, "Expected truce to block hostile events.");
    }

    private static void RivalHostileStateGeneratesPressureEvents()
    {
        var service = new RivalFactionService();
        service.EnsureDistrict("district.rainmarket", 70);
        Assert(service.State == RivalState.Hostile, "Expected high influence to trigger hostile state.");

        IReadOnlyList<RivalEventInstance> events = service.GenerateHostileEvents(new RivalEventGenerationRequest(
            "district.rainmarket",
            200,
            18,
            "broker.joss_signal",
            "deaddrop.rainmarket_locker"));

        Assert(events.Any(e => e.Kind == RivalEventKind.GoonAmbush), "Expected goon ambush event.");
        Assert(events.Any(e => e.Kind == RivalEventKind.BrokerAttack), "Expected broker attack event.");
        Assert(events.Any(e => e.Kind == RivalEventKind.StolenDeadDrop), "Expected stolen dead-drop event.");
    }

    private static void RivalTributeDeadlinesEscalateHostility()
    {
        var service = new RivalFactionService();
        service.EnsureDistrict("district.rainmarket", 40);

        RivalActionResult offer = service.TryCreateTruceOffer("district.rainmarket", 100, 250);
        Assert(offer.Success, "Expected truce offer.");
        Assert(service.State == RivalState.OfferMade, "Expected offer-made state.");

        RivalActionResult elapsed = service.AdvanceTime(100 + new RivalTuning().TruceOfferWindowMinutes);
        Assert(elapsed.Success, "Expected deadline processing.");
        Assert(service.State == RivalState.Hostile, "Expected missed offer deadline to become hostile.");
        Assert(elapsed.Events.Any(e => e.Kind == RivalEventKind.TributeDeadlineMissed), "Expected missed deadline event.");

        var truced = new RivalFactionService();
        truced.EnsureDistrict("district.rainmarket", 40);
        Assert(truced.TryCreateTruceOffer("district.rainmarket", 100, 250).Success, "Expected second truce offer.");
        Assert(truced.AcceptTruce(110, 250).Success, "Expected second truce acceptance.");
        RivalActionResult missedTribute = truced.AdvanceTime(110 + new RivalTuning().TributePeriodMinutes);
        Assert(missedTribute.Success, "Expected tribute deadline processing.");
        Assert(truced.State == RivalState.Hostile, "Expected missed tribute to become hostile.");
    }

    private static void RivalDefeatedStateBlocksFuturePressure()
    {
        var service = new RivalFactionService();
        service.EnsureDistrict("district.rainmarket", 70);
        Assert(service.ReduceInfluence("district.rainmarket", 70, RivalInfluenceChangeReason.GoonDefeated, 300).Success, "Expected influence reduction.");

        RivalActionResult defeated = service.TryDeclareDefeated(310);
        Assert(defeated.Success, "Expected defeated declaration.");
        Assert(service.State == RivalState.Defeated, "Expected defeated state.");
        Assert(!service.IncreaseInfluence("district.rainmarket", 10, RivalInfluenceChangeReason.RivalDealerSale, 320).Success, "Expected defeated state to block influence gains.");
        Assert(service.GenerateHostileEvents(new RivalEventGenerationRequest("district.rainmarket", 330, 18, "broker.joss_signal", "deaddrop.rainmarket_locker")).Count == 0, "Expected defeated state to block events.");
    }

    private static void RivalSaveSnapshotRoundTripsInfluenceAndDeadline()
    {
        var service = new RivalFactionService();
        service.EnsureDistrict("district.rainmarket", 40);
        Assert(service.TryCreateTruceOffer("district.rainmarket", 100, 400).Success, "Expected truce offer before snapshot.");

        RivalFactionSnapshot snapshot = service.ToSnapshot();
        var loaded = new RivalFactionService(snapshot: snapshot);

        Assert(loaded.State == RivalState.OfferMade, "Expected state to round trip.");
        Assert(loaded.GetInfluence("district.rainmarket") == 40, "Expected influence to round trip.");
        Assert(loaded.ActiveTributeOffer != null, "Expected offer to round trip.");
        Assert(loaded.ActiveTributeOffer!.TributeAmount == 400, "Expected tribute amount to round trip.");
    }

    private static void RivalWorldPlannerCreatesDeterministicMarker()
    {
        var planner = new RivalWorldEventPlanner();
        var request = new RivalWorldEventRequest("rival_event.generated.blacklight_goonambush.district.rainmarket.245", "GoonAmbush", "district.rainmarket", null, 18);
        var anchors = new[]
        {
            new RivalSpawnAnchor("rival_anchor.rainmarket_east", "district.rainmarket", new[] { "GoonAmbush" }, 1.0f, 0.0f, 2.0f),
            new RivalSpawnAnchor("rival_anchor.rainmarket_west", "district.rainmarket", new[] { "GoonAmbush" }, -1.0f, 0.0f, 2.0f)
        };

        RivalWorldEventMarker? first = planner.TryCreateMarker(request, anchors);
        RivalWorldEventMarker? second = planner.TryCreateMarker(request, anchors);

        Assert(first != null, "Expected marker.");
        Assert(second != null, "Expected second marker.");
        Assert(first!.AnchorId == second!.AnchorId, "Expected deterministic anchor selection.");
    }

    private static void Assert(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidOperationException(message);
        }
    }

    private static void AssertApproximately(double expected, double actual, double tolerance, string message)
    {
        if (Math.Abs(expected - actual) > tolerance)
        {
            throw new InvalidOperationException($"{message} Expected {expected}, found {actual}.");
        }
    }

    private static string ReadFixture(string fileName)
    {
        return File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", fileName));
    }

    private static PropertyCatalog CreatePropertyCatalog()
    {
        return new PropertyCatalog(new[]
        {
            new PropertyDefinition(
                "property.tidewalk_room",
                "Tidewalk Room",
                750,
                "district.rainmarket",
                new BuildableSize(4, 4),
                loadingBays: 1,
                employeeCap: 2,
                baseTemperatureCelsius: 21m,
                hasWater: true,
                hasPower: true,
                supportedFeatures: new[] { PropertyFeatures.Storage, PropertyFeatures.Stations, PropertyFeatures.Furniture, PropertyFeatures.Employees }),
            new PropertyDefinition(
                "business.lantern_laundry",
                "Lantern Laundry",
                2_000,
                "district.rainmarket",
                new BuildableSize(2, 2),
                loadingBays: 0,
                employeeCap: 0,
                baseTemperatureCelsius: 20m,
                hasWater: true,
                hasPower: true,
                supportedFeatures: new[] { PropertyFeatures.Storage, PropertyFeatures.Furniture },
                kind: PropertyKind.Business)
        });
    }

    private static BuildModeService CreateBuildMode(PropertyCatalog catalog, PropertyPortfolio portfolio)
    {
        return new BuildModeService(catalog, portfolio, new[]
        {
            new BuildObjectDefinition(
                "build.locker",
                "Locker",
                new BuildableSize(1, 1),
                BuildObjectCategory.Container,
                requiredFeatures: new[] { PropertyFeatures.Storage }),
            new BuildObjectDefinition(
                "build.mixing_bench",
                "Mixing Bench",
                new BuildableSize(2, 1),
                BuildObjectCategory.Station,
                requiredFeatures: new[] { PropertyFeatures.Stations },
                requiresPower: true),
            new BuildObjectDefinition(
                "build.worker_locker",
                "Worker Locker",
                new BuildableSize(1, 1),
                BuildObjectCategory.EmployeeSupport,
                requiredFeatures: new[] { PropertyFeatures.Employees })
        });
    }

    private static CustomerDefinition CreateCustomer(
        CustomerStandard standard = CustomerStandard.Low,
        IEnumerable<string>? favoriteEffectIds = null,
        IDictionary<string, double>? productAffinities = null,
        int baseBudget = 120,
        double minOrdersPerWeek = 1.0,
        double maxOrdersPerWeek = 3.0,
        int orderTimeMinute = 19 * 60 + 30,
        GameWeekDay preferredDay = GameWeekDay.Tuesday,
        double callPoliceChance = 0.1)
    {
        return new CustomerDefinition(
            "customer.mira_quay",
            "Mira Quay",
            "rust_quay",
            standard,
            favoriteEffectIds ?? new[] { "calm", "glow" },
            productAffinities ?? new Dictionary<string, double> { { "product.neon_wafer", 0.7 } },
            baseBudget,
            minOrdersPerWeek,
            maxOrdersPerWeek,
            orderTimeMinute,
            preferredDay,
            callPoliceChance);
    }

    private static ProductionStation CreateStation(string stationTypeId, string recipeId)
    {
        StationTypeCatalog stationTypes = StationTypeCatalog.CreateDefault();
        RecipeCatalog recipes = CreateRecipeCatalog();
        return CreateStation(stationTypeId, recipeId, stationTypes, recipes);
    }

    private static ProductionStation CreateStation(
        string stationTypeId,
        string recipeId,
        StationTypeCatalog stationTypes,
        RecipeCatalog recipes)
    {
        Assert(stationTypes.TryGet(new StableId(stationTypeId), out StationDefinition? definition) && definition is not null, "Expected station definition.");

        var station = new ProductionStation("station.instance.test", definition, recipes);
        station.AssignRecipe(new StableId(recipeId));
        return station;
    }

    private static RecipeCatalog CreateRecipeCatalog()
    {
        return new RecipeCatalog(new[]
        {
            Recipe(
                "recipe.bloom_start",
                "Bloom Starter",
                "station.grow_pod",
                10,
                "Grower",
                new[] { Stack("item.bloom_starter", 2) },
                new[] { Stack("item.bloom_fresh", 3) }),
            Recipe(
                "recipe.pouch_neon",
                "Neon Pouch",
                "station.packaging_bench",
                5,
                "Handler",
                new[] { Stack("item.neon_loose", 2) },
                new[] { Stack("item.neon_pouch", 2) }),
            Recipe(
                "recipe.spark_batch",
                "Spark Batch",
                "station.spark_processor",
                12,
                "Technician",
                new[] { Stack("item.spark_kit", 1), Stack("item.lumen_salt", 1) },
                new[] { Stack("item.spark_crystal", 2) }),
            Recipe(
                "recipe.velvet_brew",
                "Velvet Brew",
                "station.velvet_kettle",
                15,
                "Technician",
                new[] { Stack("item.velvet_petal", 2), Stack("item.echo_syrup", 1) },
                new[] { Stack("item.velvet_goods", 1) })
        });
    }

    private static RecipeDefinition Recipe(
        string id,
        string displayName,
        string stationTypeId,
        int durationSeconds,
        string operatorRole,
        IEnumerable<RecipeItemStack> inputs,
        IEnumerable<RecipeItemStack> outputs)
    {
        return new RecipeDefinition
        {
            Id = id,
            DisplayName = displayName,
            StationTypeId = stationTypeId,
            DurationSeconds = durationSeconds,
            OperatorRole = operatorRole,
            Inputs = inputs.ToList(),
            Outputs = outputs.ToList()
        };
    }

    private static RecipeItemStack Stack(string itemId, int quantity)
    {
        return new RecipeItemStack(itemId, quantity);
    }

    private static int OutputQuantity(ProductionStation station, string itemId)
    {
        var id = new StableId(itemId);
        return station.OutputSlots
            .SelectMany(slot => slot.Stacks)
            .Where(stack => stack.ItemId == id)
            .Sum(stack => stack.Quantity);
    }

    private static int InputQuantity(ProductionStation station, string itemId)
    {
        var id = new StableId(itemId);
        return station.InputSlots
            .SelectMany(slot => slot.Stacks)
            .Where(stack => stack.ItemId == id)
            .Sum(stack => stack.Quantity);
    }

    private static BrokerDefinition CreateBroker(decimal revenueCutRate = 0.2m, int customerCap = 3)
    {
        return new BrokerDefinition(
            "broker.joss_signal",
            "Joss Signal",
            "lantern_row",
            hireCost: 500,
            revenueCutRate,
            inventorySlots: 4,
            customerCap);
    }

    private static BrokerState CreateHiredState(BrokerDefinition definition)
    {
        return new BrokerState(definition.BrokerId) { IsHired = true };
    }

    private static BrokerStockRequest CreateStock(
        int packageCount = 1,
        int unitsPerPackage = 1,
        int unitPrice = 40,
        bool isListed = true)
    {
        return new BrokerStockRequest(
            "stock.neon_wafer",
            "product.neon_wafer",
            "variant.neon_wafer.standard",
            packageCount,
            unitsPerPackage,
            unitPrice,
            isListed,
            new[] { "effect.focus_glow" });
    }

    private static VehicleOwnershipService CreateVehicleService()
    {
        return new VehicleOwnershipService(VehicleCatalog.FromContentDefs(new[]
        {
            new VehicleDef
            {
                Id = "rustline_compact",
                DisplayName = "Rustline Compact",
                Price = 2200,
                CargoSlots = 6,
                SpeedRating = 2,
                TopSpeed = 72.0,
                Acceleration = 5.2,
                SpawnLocationId = "vendor_harbor_auto",
                DefaultParkingLocationId = "parking_harbor_auto"
            }
        }, "vendor_harbor_auto", "parking_harbor_auto"));
    }

    private const string ValidContentPackJson = @"
    {
      ""schemaVersion"": 1,
      ""effects"": [
        { ""id"": ""rush"", ""displayName"": ""Rush"", ""valueModifier"": 8, ""riskModifier"": 1 },
        { ""id"": ""calm"", ""displayName"": ""Calm"", ""valueModifier"": 8, ""riskModifier"": 0 }
      ],
      ""additives"": [
        {
          ""id"": ""zest_cola"",
          ""displayName"": ""Zest Cola"",
          ""cost"": 2,
          ""unlockId"": ""drifter_ii"",
          ""baseEffectId"": ""rush"",
          ""replacementRules"": [
            { ""fromEffectId"": ""calm"", ""toEffectId"": ""rush"" }
          ]
        }
      ],
      ""products"": [
        {
          ""id"": ""bloom_seafoam"",
          ""displayName"": ""Seafoam Bloom"",
          ""family"": ""Bloom"",
          ""baseValue"": 35,
          ""defaultQuality"": ""Standard"",
          ""unlockId"": ""drifter_ii"",
          ""startingEffectIds"": [ ""calm"" ]
        }
      ],
      ""packages"": [
        { ""id"": ""pouch"", ""displayName"": ""Pouch"", ""unitCapacity"": 1, ""stackLimit"": 20, ""unlockId"": ""drifter_i"" }
      ],
      ""customers"": [
        {
          ""id"": ""mira_ash"",
          ""displayName"": ""Mira Ash"",
          ""districtId"": ""rust_quay"",
          ""minQuality"": ""Standard"",
          ""favoriteEffectIds"": [ ""calm"" ],
          ""productAffinityIds"": [ ""bloom_seafoam"" ],
          ""baseBudget"": 120,
          ""minOrdersPerWeek"": 1,
          ""maxOrdersPerWeek"": 3,
          ""policeCallChance"": 0.02
        }
      ],
      ""brokers"": [
        { ""id"": ""broker_rust_quay"", ""displayName"": ""Patch Vale"", ""districtId"": ""rust_quay"", ""hireCost"": 500, ""revenueCut"": 0.2, ""inventorySlots"": 8, ""customerCap"": 4 }
      ],
      ""suppliers"": [
        {
          ""id"": ""vendor_tide_kiosk"",
          ""displayName"": ""Tide Kiosk"",
          ""districtId"": ""rust_quay"",
          ""maxItemsPerOrder"": 10,
          ""catalog"": [
            { ""definitionType"": ""additive"", ""definitionId"": ""zest_cola"", ""price"": 2 },
            { ""definitionType"": ""package"", ""definitionId"": ""pouch"", ""price"": 1 }
          ]
        }
      ],
      ""employeeRoles"": [
        { ""id"": ""handler"", ""displayName"": ""Handler"", ""roleKey"": ""Handler"", ""baseDailyWage"": 80, ""supportedStationTags"": [ ""routing"" ] }
      ],
      ""vehicles"": [
        { ""id"": ""dockrunner_van"", ""displayName"": ""Dockrunner Van"", ""price"": 4000, ""cargoSlots"": 16, ""speedRating"": 2, ""topSpeed"": 82, ""acceleration"": 4.5, ""spawnLocationId"": ""vendor_harbor_auto"", ""defaultParkingLocationId"": ""parking_harbor_auto"" }
      ],
      ""properties"": [
        { ""id"": ""tide_motel_room"", ""displayName"": ""Tide Motel Room"", ""districtId"": ""rust_quay"", ""price"": 750, ""buildableWidth"": 4, ""buildableDepth"": 5, ""loadingBays"": 0, ""employeeCap"": 1, ""baseTemperature"": 20, ""hasWater"": true, ""hasPower"": true, ""supportedFeatures"": [ ""starter_production"" ] }
      ],
      ""businesses"": [
        { ""id"": ""saltlamp_laundry"", ""displayName"": ""Saltlamp Laundry"", ""districtId"": ""rust_quay"", ""price"": 6000, ""buildableWidth"": 3, ""buildableDepth"": 3, ""maxLaunderingAmount"": 10000 }
      ],
      ""districts"": [
        { ""id"": ""rust_quay"", ""displayName"": ""Rust Quay"", ""unlockId"": ""drifter_i"", ""policeRuleId"": ""rust_quay_low"", ""startingRivalInfluence"": 10, ""weatherProfileIds"": [ ""clear"" ] }
      ],
      ""policeRules"": [
        { ""id"": ""rust_quay_low"", ""displayName"": ""Rust Quay Low Patrol"", ""patrolDensity"": 0.2, ""curfewStartHour"": 2, ""curfewEndHour"": 5, ""checkpointScheduleIds"": [] }
      ],
      ""weather"": [
        { ""id"": ""clear"", ""displayName"": ""Clear"", ""visibilityMultiplier"": 1, ""salesModifier"": 1, ""policeVisibilityModifier"": 1 }
      ],
      ""rivalEvents"": [
        { ""id"": ""blacklight_watch"", ""displayName"": ""Blacklight Watch"", ""eventType"": ""watch"", ""districtId"": ""rust_quay"", ""minRivalState"": ""Watching"", ""weight"": 1 }
      ]
    }";
}
