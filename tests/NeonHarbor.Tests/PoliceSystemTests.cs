using System.Collections.Generic;
using System.Linq;
using NeonHarbor.Core.Debugging;
using NeonHarbor.Gameplay.Police;
using NeonHarbor.Gameplay.Vehicles;

namespace NeonHarbor.Tests
{
    internal static class PoliceSystemTests
    {
        public static void StateTransitionsCoverPoliceTriggers()
        {
            PoliceStateMachine police = new PoliceStateMachine();

            police.ApplyTrigger(new PoliceTrigger(PoliceTriggerKind.CurfewViolation));
            TestAssert.Equal(PoliceState.Suspicious, police.State, "Curfew should make police suspicious.");

            police.SetWantedLevel(0);
            police.ApplyTrigger(new PoliceTrigger(PoliceTriggerKind.Vandalism));
            TestAssert.Equal(PoliceState.Suspicious, police.State, "Vandalism should create police suspicion.");

            police.SetWantedLevel(0);
            police.ApplyTrigger(new PoliceTrigger(PoliceTriggerKind.PublicDealing));
            TestAssert.Equal(PoliceState.Suspicious, police.State, "Public dealing should create police suspicion.");

            police.ApplyTrigger(new PoliceTrigger(PoliceTriggerKind.FailedPickpocket));
            TestAssert.Equal(PoliceState.Investigating, police.State, "Failed pickpocket should escalate to investigation.");

            police.FleeSearch();
            TestAssert.Equal(PoliceState.Wanted, police.State, "Fleeing a search should create a wanted state.");

            police.SetWantedLevel(0);
            police.ApplyTrigger(new PoliceTrigger(PoliceTriggerKind.Assault, severity: 5));
            TestAssert.Equal(PoliceState.DeadOrAlive, police.State, "Severe assault should reach DeadOrAlive.");
        }

        public static void BodyAndVehicleSearchConfiscatesContrabandAndFines()
        {
            PoliceContrabandRegistry registry = new PoliceContrabandRegistry(new[] { "product_glimmer_pack", "additive_moon_salt" });
            PoliceSearchService search = new PoliceSearchService(registry);
            VehiclePoliceSearchProvider vehicle = new VehiclePoliceSearchProvider(new VehicleSearchReport
            {
                VehicleInstanceId = "vehicle.instance.test",
                VehicleId = "vehicle.dockrunner",
                TrunkContainerId = "vehicle_trunk",
                TrunkContents = new List<VehicleCargoStackSnapshot>
                {
                    new VehicleCargoStackSnapshot { ItemId = "additive_moon_salt", Quantity = 2 }
                }
            });
            PoliceSearchSubject subject = new PoliceSearchSubject(
                new[] { new PoliceSearchItem("product_glimmer_pack", 1, "player_bag") },
                vehicleSearchProvider: vehicle);

            PoliceSearchResult result = search.Search(subject, new PoliceSearchOptions { IncludeVehicle = true });

            TestAssert.True(result.HasContraband, "Search should find fictional contraband.");
            TestAssert.Equal(2, result.FoundContraband.Count, "Search should include body and vehicle findings.");
            TestAssert.True(result.FineAmount > 0, "Contraband findings should produce a fine.");

            PoliceStateMachine police = new PoliceStateMachine();
            police.BeginSearch();
            police.ApplySearchResult(result);

            TestAssert.Equal(PoliceState.UnderArrest, police.State, "Found contraband should move to UnderArrest.");
            TestAssert.Equal(result.FineAmount, police.OutstandingFines, "Search fine should be recorded.");
            TestAssert.Equal(2, police.ConfiscatedItems.Count, "Found contraband should be confiscated.");
        }

        public static void BodySearchAllowsOneHiddenItem()
        {
            PoliceContrabandRegistry registry = new PoliceContrabandRegistry(new[] { "product_glimmer_pack" });
            PoliceSearchService search = new PoliceSearchService(registry);
            PoliceSearchSubject subject = new PoliceSearchSubject(
                new[] { new PoliceSearchItem("product_glimmer_pack", 2, "player_bag") },
                hiddenItemId: "product_glimmer_pack");

            PoliceSearchResult result = search.Search(subject);

            TestAssert.True(result.HiddenItem != null, "One item should be hidden from the body search.");
            TestAssert.Equal(1, result.HiddenItem!.Quantity, "Only one hidden item is allowed.");
            TestAssert.Equal(1, result.FoundContraband.Count, "Remaining contraband should still be found.");
            TestAssert.Equal(1, result.FoundContraband[0].Quantity, "Only one unit should be protected by hiding.");
        }

        public static void LineOfSightSuspicionAndDebugWantedCommandWork()
        {
            PoliceStateMachine police = new PoliceStateMachine(new PoliceSystemConfig { LineOfSightSuspicionPerSecond = 100.0f });

            police.ProcessLineOfSight(new PoliceSightObservation(true, 2.0f, 10.0f), 1.0f);
            TestAssert.Equal(PoliceState.Investigating, police.State, "Strong line-of-sight observation should escalate suspicion.");

            PoliceDebugCommandRegistry commands = new PoliceDebugCommandRegistry(police);
            bool handled = commands.TryExecute("nh_set_wanted 3", out DebugCommandResult result);

            TestAssert.True(handled, "Police debug registry should handle nh_set_wanted.");
            TestAssert.True(result.Success, "nh_set_wanted should succeed for numeric levels.");
            TestAssert.Equal(PoliceState.Wanted, police.State, "Debug command should set wanted state.");
            TestAssert.Equal(3, police.WantedLevel, "Debug command should set wanted level.");
        }

        public static void EvasionCompletionClearsWantedState()
        {
            PoliceStateMachine police = new PoliceStateMachine(new PoliceSystemConfig { EvasionSeconds = 3.0f });
            police.SetWantedLevel(2);

            police.StepChase(1.0f, hasLineOfSight: false);
            TestAssert.Equal(PoliceState.Wanted, police.State, "Wanted should persist before evasion timer completes.");

            police.StepChase(2.0f, hasLineOfSight: false);
            TestAssert.Equal(0, police.WantedLevel, "Evasion should clear wanted level.");
            TestAssert.Equal(PoliceState.Suspicious, police.State, "Evasion should leave residual suspicion.");

            police.StepCooldown(10.0f);
            TestAssert.Equal(PoliceState.None, police.State, "Suspicion cooldown should eventually return to None.");
        }
    }
}
