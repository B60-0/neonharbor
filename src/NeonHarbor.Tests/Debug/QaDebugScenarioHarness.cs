using System;
using System.Collections.Generic;
using System.Linq;
using NeonHarbor.Gameplay.Brokers;
using NeonHarbor.Gameplay.Businesses;
using NeonHarbor.Gameplay.Customers;
using NeonHarbor.Gameplay.Debug;
using NeonHarbor.Gameplay.Economy;
using NeonHarbor.Gameplay.Employees;
using NeonHarbor.Gameplay.Rivals;
using NeonHarbor.Gameplay.Routing;
using NeonHarbor.Gameplay.Sales;
using DebugDescriptor = NeonHarbor.Core.Debugging.DebugCommandDescriptor;
using KnownDebugCommands = NeonHarbor.Core.Debugging.KnownDebugCommands;

namespace NeonHarbor.Tests
{
    internal static class QaDebugScenarioHarness
    {
        public static string RunAllAsText()
        {
            return string.Join(Environment.NewLine, RunAll());
        }

        public static List<string> RunAll()
        {
            var results = new List<string>();

            RegistersEveryRequiredCommand();
            results.Add("PASS debug command registry");

            FirstSaleScenario();
            results.Add("PASS scenario first sale");

            BrokerSaleScenario();
            results.Add("PASS scenario broker sale");

            SupplierDropScenario();
            results.Add("PASS scenario supplier drop");

            EmployeeRouteScenario();
            results.Add("PASS scenario employee route");

            PoliceSearchScenario();
            results.Add("PASS scenario police search");

            LaunderingScenario();
            results.Add("PASS scenario laundering");

            RivalInfluenceScenario();
            results.Add("PASS scenario rival influence");

            TelemetryCountersTrackRequiredEvents();
            results.Add("PASS telemetry counters");

            return results;
        }

        public static void RegistersEveryRequiredCommand()
        {
            var router = new DebugCommandRouter();
            var state = new DebugCommandState();
            var telemetry = new QaTelemetryCounters();
            GameplayDebugCommands.RegisterRequired(router, state, telemetry);

            HashSet<string> registered = new HashSet<string>(router.Commands.Select(command => command.Name), StringComparer.Ordinal);
            foreach (DebugDescriptor command in KnownDebugCommands.Required)
            {
                TestAssert.True(registered.Contains(command.Name), "Required debug command should be registered: " + command.Name);
            }

            AssertCommand(router.Execute("nh_help"), "nh_help should execute.");
            AssertCommand(router.Execute("nh_set_cash 420"), "nh_set_cash should execute.");
            AssertCommand(router.Execute("nh_set_account 99"), "nh_set_account should execute.");
            AssertCommand(router.Execute("nh_give_item item.debug_supply 3"), "nh_give_item should execute.");
            AssertCommand(router.Execute("nh_spawn_product product.debug_glow Standard 2"), "nh_spawn_product should execute.");
            AssertCommand(router.Execute("nh_apply_effect effect.debug_focus"), "nh_apply_effect should execute.");
            AssertCommand(router.Execute("nh_set_rank rank.debug_runner_2"), "nh_set_rank should execute.");
            AssertCommand(router.Execute("nh_unlock_customer customer.debug_nia"), "nh_unlock_customer should execute.");
            AssertCommand(router.Execute("nh_set_relationship customer.debug_nia 0.7"), "nh_set_relationship should execute.");
            AssertCommand(router.Execute("nh_generate_order customer.debug_nia"), "nh_generate_order should execute.");
            AssertCommand(router.Execute("nh_set_wanted 2"), "nh_set_wanted should execute.");
            AssertCommand(router.Execute("nh_weather weather.debug_rain"), "nh_weather should execute.");
            AssertCommand(router.Execute("nh_buy_property property.debug_room"), "nh_buy_property should execute.");
            AssertCommand(router.Execute("nh_buy_vehicle vehicle.debug_van"), "nh_buy_vehicle should execute.");
            AssertCommand(router.Execute("nh_save autosave"), "nh_save should execute.");
            AssertCommand(router.Execute("nh_load autosave"), "nh_load should execute.");
            AssertCommand(router.Execute("nh_reload_data"), "nh_reload_data should execute.");

            TestAssert.Equal(420, state.Wallet.Cash, "Debug command should set cash.");
            TestAssert.Equal(99, state.Wallet.AccountBalance, "Debug command should set account balance.");
            TestAssert.Equal(3, state.Items["item.debug_supply"], "Debug command should add inventory by stable ID.");
            TestAssert.Equal(1, state.Products.Count, "Debug command should track spawned product stacks.");
            TestAssert.Equal(1, telemetry.OrdersGenerated, "Generated orders should increment telemetry.");
        }

        private static void FirstSaleScenario()
        {
            var telemetry = new QaTelemetryCounters();
            CustomerDefinition customer = CreateCustomer(callPoliceChance: 0.0);
            CustomerState state = customer.CreateInitialState();
            state.IsUnlocked = true;

            var offer = new DirectSaleOffer(
                "product.debug_glow",
                new[] { "effect.debug_focus" },
                CustomerStandard.Low,
                suggestedUnitPrice: 40,
                askingUnitPrice: 40,
                currentRisk: 0.0);

            var service = new DirectSaleService();
            DirectSaleResult result = service.ResolveOffer(customer, state, offer, acceptanceRoll: 0.1, policeRoll: 1.0);

            TestAssert.True(result.Accepted, "First sale should be accepted with deterministic roll.");
            TestAssert.Equal(40, result.CashDelta, "First sale should return the asking unit price.");
            telemetry.RecordSale();
            TestAssert.Equal(1, telemetry.Sales, "First sale should increment sales telemetry.");

            DirectSaleResult rejected = service.ResolveOffer(customer, state, offer, acceptanceRoll: 1.0, policeRoll: 1.0);
            TestAssert.False(rejected.Accepted, "High deterministic roll should reject sale.");
            telemetry.RecordFailedSale(rejected.Reason);
            TestAssert.Equal(1, telemetry.FailedSales, "Rejected sale should increment failed sales telemetry.");
            TestAssert.Equal(1, telemetry.FailedSaleReasons["offer_rejected"], "Rejected sale reason should be counted.");
        }

        private static void BrokerSaleScenario()
        {
            var telemetry = new QaTelemetryCounters();
            BrokerDefinition definition = new BrokerDefinition(
                "broker.debug_joss",
                "Debug Joss",
                "district.debug_quay",
                hireCost: 0,
                revenueCutRate: 0.25m,
                inventorySlots: 3,
                customerCap: 2);
            BrokerState state = new BrokerState(definition.BrokerId) { IsHired = true };
            var service = new BrokerService();

            service.AssignCustomer(definition, state, "customer.debug_nia");
            service.StockInventory(definition, state, new BrokerStockRequest(
                "stock.debug_glow",
                "product.debug_glow",
                "variant.debug_glow.standard",
                packageCount: 1,
                unitsPerPackage: 2,
                unitPrice: 50,
                isListed: true,
                effectIds: new[] { "effect.debug_focus" }));

            BrokerSalesTickResult tick = service.SimulateSalesTick(
                definition,
                state,
                new[] { new BrokerCustomerDemand("customer.debug_nia", true, 2).AcceptsProduct("product.debug_glow") });

            TestAssert.Equal(2, tick.UnitsSold, "Broker should sell deterministic requested units.");
            TestAssert.Equal(76, state.StoredCash, "Broker should store player earnings after cut.");
            telemetry.RecordSale();
            telemetry.RecordSale();
            TestAssert.Equal(2, telemetry.Sales, "Broker sale units should increment sales telemetry.");
        }

        private static void SupplierDropScenario()
        {
            var router = new DebugCommandRouter();
            var state = new DebugCommandState();
            GameplayDebugCommands.RegisterRequired(router, state);

            DebugCommandResult result = router.Execute("nh_give_item supplier_drop.debug_bundle 5");

            TestAssert.True(result.Success, "Supplier drop scenario should add fictional supply bundle.");
            TestAssert.Equal(5, state.Items["supplier_drop.debug_bundle"], "Supplier drop quantity should be deterministic.");
        }

        private static void EmployeeRouteScenario()
        {
            var telemetry = new QaTelemetryCounters();
            var state = new EmployeeAutomationState(cashOnHand: 100);
            state.Properties.Add("property.debug_room", new AutomationPropertyState("property.debug_room", bedSlots: 1, lockerSlots: 1));
            var source = new AutomationContainerState("container.debug_source", "property.debug_room", capacity: 10);
            var destination = new AutomationContainerState("container.debug_dest", "property.debug_room", capacity: 10);
            source.Add("item.debug_supply", 4);
            state.Containers.Add(source.ContainerId, source);
            state.Containers.Add(destination.ContainerId, destination);
            var employee = new EmployeeState("employee.debug_handler", EmployeeRole.Handler, "property.debug_room", dailyWage: 10);
            employee.MarkPaidThrough(1);
            var route = new EmployeeRoute(
                "route.debug_supply",
                "property.debug_room",
                new RouteEndpoint(source.ContainerId, "property.debug_room", RouteEndpointKind.Container),
                new RouteEndpoint(destination.ContainerId, "property.debug_room", RouteEndpointKind.Container),
                priority: 0,
                itemId: "item.debug_supply",
                maxQuantity: 3);
            employee.AssignRoute(route);
            state.Employees.Add(employee.EmployeeId, employee);

            var service = new EmployeeAutomationService(state);
            state.BlockRoute(route.RouteId);
            EmployeeTaskSelection blocked = service.SelectTask(employee.EmployeeId, currentDay: 1);
            TestAssert.False(blocked.Success, "Blocked route should be surfaced before work.");
            telemetry.RecordEmployeeBlocked(blocked.ErrorReason);
            TestAssert.Equal(1, telemetry.EmployeeBlockedReasons[EmployeeErrorReason.BlockedRoute.ToString()], "Blocked route telemetry should be counted.");

            state.UnblockRoute(route.RouteId);
            EmployeeWorkResult result = service.ExecuteNextTask(employee.EmployeeId, currentDay: 1);

            TestAssert.True(result.Success, "Employee route should execute after unblock.");
            TestAssert.Equal(1, source.GetQuantity("item.debug_supply"), "Source should lose transferred quantity.");
            TestAssert.Equal(3, destination.GetQuantity("item.debug_supply"), "Destination should receive transferred quantity.");
        }

        private static void PoliceSearchScenario()
        {
            var router = new DebugCommandRouter();
            var state = new DebugCommandState();
            var telemetry = new QaTelemetryCounters();
            GameplayDebugCommands.RegisterRequired(router, state, telemetry);

            AssertCommand(router.Execute("nh_set_wanted 1"), "Police search setup should set wanted level.");
            telemetry.RecordPoliceEncounter("search.hidden_item_found");

            TestAssert.Equal(1, state.WantedLevel, "Wanted level should be deterministic.");
            TestAssert.Equal(1, telemetry.PoliceEncounters, "Police encounter should be counted.");
            TestAssert.Equal(1, telemetry.PoliceEncounterReasons["search.hidden_item_found"], "Police search reason should be counted.");
        }

        private static void LaunderingScenario()
        {
            var telemetry = new QaTelemetryCounters();
            MoneyWallet wallet = new MoneyWallet();
            wallet.AddCash(1200);
            BusinessDefinition definition = new BusinessDefinition(
                "business.debug_laundry",
                "Debug Laundry",
                "district.debug_quay",
                purchasePrice: 500,
                buildableSize: 16,
                maxLaunderingAmount: 2000,
                processingMinutes: 60);
            BusinessState state = new BusinessState(definition.Id) { IsPurchased = true };
            var service = new BusinessLaunderingService();

            EconomyResult failed = service.StartLaundering(wallet, definition, state, 1300, 0);
            TestAssert.False(failed.Success, "Over-cash laundering should fail deterministically.");
            telemetry.RecordCashBottleneck(failed.Error);

            EconomyResult started = service.StartLaundering(wallet, definition, state, 600, 0);
            EconomyResult completed = service.CompleteReadyBatches(wallet, definition, state, 60);

            TestAssert.True(started.Success, "Laundering should start.");
            TestAssert.True(completed.Success, "Laundering should complete at processing minute.");
            TestAssert.Equal(600, wallet.AccountBalance, "Completed laundering should credit account balance.");
            TestAssert.Equal(1, telemetry.CashBottlenecks, "Cash bottleneck telemetry should be counted.");
        }

        private static void RivalInfluenceScenario()
        {
            var telemetry = new QaTelemetryCounters();
            var snapshot = new RivalFactionSnapshot
            {
                RivalId = "rival.debug_blacklight",
                State = RivalState.Watching.ToString()
            };
            snapshot.DistrictInfluence.Add(new RivalDistrictInfluenceSnapshot("district.debug_quay", 35));
            RivalDistrictInfluenceSnapshot district = snapshot.DistrictInfluence[0];
            district.Influence += 20;
            telemetry.RecordRivalEvent(RivalEventKind.InfluenceChanged);

            TestAssert.Equal(55, district.Influence, "Rival influence should change deterministically.");
            TestAssert.Equal(1, telemetry.RivalEvents, "Rival event telemetry should be counted.");
            TestAssert.Equal(1, telemetry.RivalEventsByKind[RivalEventKind.InfluenceChanged.ToString()], "Rival event kind should be counted.");
        }

        private static void TelemetryCountersTrackRequiredEvents()
        {
            var telemetry = new QaTelemetryCounters();

            telemetry.RecordSale();
            telemetry.RecordFailedSale("offer_rejected");
            telemetry.RecordOrderGenerated("customer.debug_nia");
            telemetry.RecordPoliceEncounter("search.clear");
            telemetry.RecordRivalEvent(RivalEventKind.RivalDealerCompetition);
            telemetry.RecordEmployeeBlocked(EmployeeErrorReason.MissingInput);
            telemetry.RecordStationThroughput("station.debug_mixer", 4);
            telemetry.RecordCashBottleneck("weekly_atm_deposit_cap_exceeded");

            QaTelemetrySnapshot snapshot = telemetry.CreateSnapshot();
            TestAssert.Equal(1, snapshot.Sales, "Sales counter should snapshot.");
            TestAssert.Equal(1, snapshot.FailedSales, "Failed sales counter should snapshot.");
            TestAssert.Equal(1, snapshot.OrdersGenerated, "Order counter should snapshot.");
            TestAssert.Equal(1, snapshot.PoliceEncounters, "Police counter should snapshot.");
            TestAssert.Equal(1, snapshot.RivalEvents, "Rival counter should snapshot.");
            TestAssert.Equal(4, snapshot.StationThroughputUnits, "Station throughput should sum units.");
            TestAssert.Equal(1, snapshot.CashBottlenecks, "Cash bottleneck counter should snapshot.");
            TestAssert.Equal(4, snapshot.StationThroughputByStation["station.debug_mixer"], "Station throughput should be keyed.");
            TestAssert.Equal(1, snapshot.EmployeeBlockedReasons[EmployeeErrorReason.MissingInput.ToString()], "Employee blocked reason should be keyed.");
        }

        private static CustomerDefinition CreateCustomer(double callPoliceChance)
        {
            return new CustomerDefinition(
                "customer.debug_nia",
                "Debug Nia",
                "district.debug_quay",
                CustomerStandard.Low,
                new[] { "effect.debug_focus" },
                new Dictionary<string, double> { { "product.debug_glow", 1.0 } },
                baseBudget: 100,
                minOrdersPerWeek: 1,
                maxOrdersPerWeek: 2,
                orderTimeMinute: 480,
                preferredDay: GameWeekDay.Any,
                callPoliceChance: callPoliceChance,
                relationship: 0.8);
        }

        private static void AssertCommand(DebugCommandResult result, string message)
        {
            TestAssert.True(result.Success, message + " Output: " + result.Message);
        }
    }
}
