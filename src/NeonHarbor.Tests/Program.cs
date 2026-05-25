using System;
using System.Collections.Generic;
using NeonHarbor.Tests.Combat;
using NeonHarbor.Tests.Feedback;
using NeonHarbor.Tests.Integration;
using NeonHarbor.Tests.Interaction;
using NeonHarbor.Tests.Inventory;
using NeonHarbor.Tests.Player;
using NeonHarbor.Tests.Progression;
using NeonHarbor.Tests.ProductManager;
using NeonHarbor.Tests.Vehicles;

namespace NeonHarbor.Tests
{
    internal static class Program
    {
        private static int Main()
        {
            var tests = new List<KeyValuePair<string, Action>>
            {
                Named("First-person controller", PlayerControllerSimulationHarness.RunAll),
                Named("Interaction resolver and holds", InteractionSimulationHarness.RunAll),
                Named("Time advancement", TimeSystemTests.AdvancesAcceleratedTime),
                Named("Order window detection", TimeSystemTests.DetectsCustomerOrderWindow),
                Named("Curfew window detection", TimeSystemTests.DetectsOvernightCurfewWindow),
                Named("Weekly ATM reset event", TimeSystemTests.RaisesWeeklyAtmResetEvent),
                Named("Laundering timer continuation", TimeSystemTests.ContinuesLaunderingTimerAfterSnapshot),
                Named("Weather transition", WeatherSystemTests.TransitionsWeatherAndExposesModifiers),
                Named("Feedback hook order", FeedbackSimulationHarness.EmitsEachFeedbackHookOnceInOrder),
                Named("Mixing replacement order", MixingSystemTests.ReplacementRulesApplyInOrder),
                Named("Mixing duplicate effects", MixingSystemTests.DuplicateEffectsArePrevented),
                Named("Mixing history order", MixingSystemTests.AdditiveHistoryPreservesApplicationOrder),
                Named("Mixing max effect cap", MixingSystemTests.MaxEffectCapPreventsBaseEffect),
                Named("Mixing value and risk recalculation", MixingSystemTests.ValueAndRiskRecalculate),
                Named("Inventory stacking", InventoryTests.StackingUsesItemAndContainerLimits),
                Named("Inventory transfer rollback", InventoryTests.TransferFailureRollsBackBothContainers),
                Named("Inventory product metadata preservation", InventoryTests.ProductMetadataSurvivesStackSplitAndTransfer),
                Named("Inventory concurrent transaction safety", InventoryTests.ConcurrentTransfersDoNotDuplicateItems),
                Named("Hotbar assignment", InventoryTests.HotbarStoresStableContainerSlotAssignment),
                Named("Progression XP gain", ProgressionTests.XpGainUsesSourceAmount),
                Named("Progression tier unlocks", ProgressionTests.TierProgressionGrantsUnlocks),
                Named("Progression unlock availability", ProgressionTests.UnlockAvailabilityReconcilesStartingAndFutureUnlocks),
                Named("Progression budget cap", ProgressionTests.BudgetScalingCapsAtTen),
                Named("Progression repeatable endgame", ProgressionTests.RepeatableEndgameRankAdvancesByRepeatXp),
                Named("Progression achievement hooks", ProgressionTests.AchievementHooksFireOnceForNetWorthAndStoryMilestones),
                Named("Product Manager price persistence", ProductManagerTests.PricePersistsThroughSaveRoundTrip),
                Named("Product Manager listing toggle", ProductManagerTests.ListingTogglePersistsAndNotifiesSalesSinks),
                Named("Product Manager favorite sorting", ProductManagerTests.FavoriteSortingPinsFavoritesFirst),
                Named("Product Manager inventory aggregation", ProductManagerTests.InventoryAggregationCountsUnitsByLocation),
                Named("Tutorial quest progression", TutorialQuestTests.ProgressesThroughOnboardingSteps),
                Named("Tutorial quest persistence", TutorialQuestTests.PersistsQuestProgressThroughSaveRoundTrip),
                Named("Tutorial reward grants", TutorialQuestTests.GrantsTutorialRewardsOnce),
                Named("Tutorial blocked hints", TutorialQuestTests.ReturnsBlockedStepHintsAndTutorialCard),
                Named("District unlocks", DistrictUnlockTests.UnlocksRespectProgression),
                Named("District pressure and influence clamp", DistrictUnlockTests.PressureAndInfluenceClamp),
                Named("Map marker filtering", MarkerFilteringTests.FiltersMarkers),
                Named("Checkpoint marker activity", MarkerFilteringTests.RefreshesCheckpointActivity),
                Named("Vehicle purchase and hooks", VehicleSystemTests.PurchaseCreatesOwnedTrunkAndEnterExitHooks),
                Named("Vehicle trunk save round trip", VehicleSystemTests.TrunkInventoryPersistsThroughSaveGame),
                Named("Vehicle cargo transfer", VehicleSystemTests.CargoTransferMovesStacks),
                Named("Vehicle marker registration", VehicleSystemTests.MarkerRegistrationAddsVehicleMarker),
                Named("Vehicle checkpoint search", VehicleSystemTests.CheckpointSearchExposesTrunkContents),
                Named("QA debug commands", QaDebugScenarioHarness.RegistersEveryRequiredCommand),
                Named("QA deterministic scenarios", delegate { QaDebugScenarioHarness.RunAll(); }),
                Named("World data loading", WorldDataLoaderTests.LoadsDataFiles),
                Named("World data duplicate IDs", WorldDataLoaderTests.RejectsDuplicateIds),
                Named("Co-op inventory duplicate prevention", NetStateCoopTests.DuplicateInventoryTransferCommandAppliesOnce),
                Named("Co-op station duplicate prevention", NetStateCoopTests.StationStartRequestsConsumeInputsAndProduceOutputsOnce),
                Named("Co-op single customer order generation", NetStateCoopTests.TwoPlayerOrderRequestsGenerateSingleCustomerOrder),
                Named("MVP vertical slice integration", VerticalSliceScenario.RunsNewGameToBrokerSaleSaveLoad),
                Named("Combat damage", CombatOutcomeTests.DamageReducesPlayerHealth),
                Named("Combat knockout", CombatOutcomeTests.KnockoutMarksNpcUnavailableForDay),
                Named("Non-lethal police tool", CombatOutcomeTests.NonLethalPoliceToolCanKnockOutPlayer),
                Named("Arrest penalties", CombatOutcomeTests.ArrestAppliesFineAndRespawn),
                Named("Hospital bill", CombatOutcomeTests.HospitalOutcomeAppliesBillAndRestoresPlayer),
                Named("Confiscation hook", CombatOutcomeTests.ArrestInvokesConfiscationHook),
                Named("NPC unavailable reset", CombatOutcomeTests.NpcUnavailableForDayResetsOnNextDay)
            };

            int failed = 0;
            foreach (KeyValuePair<string, Action> test in tests)
            {
                try
                {
                    test.Value();
                    Console.WriteLine("[PASS] " + test.Key);
                }
                catch (Exception ex)
                {
                    failed++;
                    Console.WriteLine("[FAIL] " + test.Key);
                    Console.WriteLine(ex);
                }
            }

            Console.WriteLine("Ran " + tests.Count + " tests. Failed: " + failed + ".");
            return failed == 0 ? 0 : 1;
        }

        private static KeyValuePair<string, Action> Named(string name, Action action)
        {
            return new KeyValuePair<string, Action>(name, action);
        }
    }
}
