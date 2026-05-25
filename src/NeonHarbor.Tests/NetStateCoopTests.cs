using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using NeonHarbor.Core.Contracts;
using NeonHarbor.Core.Inventory;
using NeonHarbor.Core.Networking;
using NeonHarbor.Gameplay.Customers;
using NeonHarbor.Gameplay.NetState;
using NeonHarbor.Gameplay.Recipes;
using NeonHarbor.Gameplay.Stations;

namespace NeonHarbor.Tests;

internal static class NetStateCoopTests
{
    public static void DuplicateInventoryTransferCommandAppliesOnce()
    {
        ItemDefinitionRegistry registry = CreateItemRegistry();
        InventoryContainer source = new("cache.source", 1);
        InventoryContainer target = new("cache.target", 2);
        source.TryAdd(new ItemStack("supply.test", 10), registry);

        HostInventoryNetState host = new("peer.host");

        NetworkCommandResult first = host.TransferSlot(
            "cmd.transfer.001",
            "peer.player.1",
            1,
            120,
            source,
            target,
            0,
            6,
            registry);

        NetworkCommandResult duplicate = host.TransferSlot(
            "cmd.transfer.001",
            "peer.player.1",
            1,
            120,
            source,
            target,
            0,
            6,
            registry);

        TestAssert.True(first.Accepted, "First host inventory command should be accepted.");
        TestAssert.False(first.Duplicate, "First host inventory command should not be marked duplicate.");
        TestAssert.True(duplicate.Accepted, "Duplicate inventory command should replay the accepted result.");
        TestAssert.True(duplicate.Duplicate, "Duplicate inventory command should be marked duplicate.");
        TestAssert.Equal(4, source.CountItem("supply.test"), "Source should only lose the transferred quantity once.");
        TestAssert.Equal(6, target.CountItem("supply.test"), "Target should only gain the transferred quantity once.");
        TestAssert.Equal(1, host.Events.Count, "Only one inventory net event should be committed.");
    }

    public static void StationStartRequestsConsumeInputsAndProduceOutputsOnce()
    {
        ProductionStation station = CreateStation();
        HostStationNetState host = new("peer.host");

        NetworkCommandResult first = host.StartProcessing(
            "cmd.station.start.001",
            "peer.player.1",
            1,
            240,
            station);

        NetworkCommandResult duplicate = host.StartProcessing(
            "cmd.station.start.001",
            "peer.player.1",
            1,
            240,
            station);

        NetworkCommandResult secondPlayer = host.StartProcessing(
            "cmd.station.start.002",
            "peer.player.2",
            1,
            240,
            station);

        TestAssert.True(first.Accepted, "First station start command should be accepted.");
        TestAssert.True(duplicate.Duplicate, "Duplicate station start command should be replayed.");
        TestAssert.False(secondPlayer.Accepted, "Second player should not start an already-processing station.");
        TestAssert.Equal(ProductionStationState.Processing, station.State, "Station should be processing after one accepted start.");
        TestAssert.Equal(0, CountStationItem(station.InputSlots, "supply.test"), "Inputs should be consumed once.");

        host.CommitTimerTick(station, 30);

        TestAssert.Equal(ProductionStationState.Complete, station.State, "Station should complete after the host timer tick.");
        TestAssert.Equal(1, CountStationItem(station.OutputSlots, "product.test"), "Station output should be created once.");
    }

    public static void TwoPlayerOrderRequestsGenerateSingleCustomerOrder()
    {
        CustomerDefinition definition = CreateCustomerDefinition();
        CustomerState state = definition.CreateInitialState();
        state.HasContact = true;
        state.HasReceivedFreeSample = true;
        state.IsUnlocked = true;
        HostCustomerOrderNetState host = new("peer.host");
        NetworkCommandResult[] results = new NetworkCommandResult[2];
        using ManualResetEventSlim startGate = new(false);

        Task first = Task.Run(() =>
        {
            startGate.Wait();
            results[0] = host.TryGenerateOrder(
                "cmd.order.player1",
                "peer.player.1",
                1,
                60,
                definition,
                state,
                1.0);
        });

        Task second = Task.Run(() =>
        {
            startGate.Wait();
            results[1] = host.TryGenerateOrder(
                "cmd.order.player2",
                "peer.player.2",
                1,
                60,
                definition,
                state,
                1.0);
        });

        startGate.Set();
        Task.WaitAll(first, second);

        int accepted = results.Count(result => result.Accepted);
        int rejected = results.Count(result => !result.Accepted);

        TestAssert.Equal(1, accepted, "Only one player request should generate the customer order.");
        TestAssert.Equal(1, rejected, "The second player request should be rejected for the used order window.");
        TestAssert.Equal(1, host.Events.Count, "Only one customer order net event should be committed.");
        TestAssert.Equal(1, state.OrdersGeneratedThisWeek, "Customer weekly order count should increment once.");
    }

    private static ItemDefinitionRegistry CreateItemRegistry()
    {
        return new ItemDefinitionRegistry(new[]
        {
            new ItemDefinition("supply.test", "Fictional Supply", ItemCategory.Supply, 99),
            new ItemDefinition("product.test", "Fictional Product", ItemCategory.Product, 99)
        });
    }

    private static ProductionStation CreateStation()
    {
        var definition = new StationDefinition
        {
            Id = "station.test",
            DisplayName = "Test Bench",
            OperatorRole = "Technician",
            InputSlots = { new StationSlotDefinition("input.main", 4) },
            OutputSlots = { new StationSlotDefinition("output.main", 4) }
        };

        var recipes = new RecipeCatalog(new[]
        {
            new RecipeDefinition
            {
                Id = "recipe.test",
                DisplayName = "Fictional Test Recipe",
                StationTypeId = "station.test",
                DurationSeconds = 30,
                OperatorRole = "Technician",
                Inputs = { new RecipeItemStack("supply.test", 2) },
                Outputs = { new RecipeItemStack("product.test", 1) }
            }
        });

        var station = new ProductionStation("station.instance.001", definition, recipes);
        station.AssignRecipe(new StableId("recipe.test"));
        station.AddInput("input.main", "supply.test", 2);
        return station;
    }

    private static CustomerDefinition CreateCustomerDefinition()
    {
        return new CustomerDefinition(
            "customer.test",
            "Mara Test",
            "district.test",
            CustomerStandard.Low,
            new[] { "effect.glow" },
            new Dictionary<string, double> { { "product.test", 1.0 } },
            100,
            1.0,
            2.0,
            60,
            GameWeekDay.Any,
            0.0,
            relationship: 0.0,
            dependence: 0.0);
    }

    private static int CountStationItem(IReadOnlyList<StationInventorySlot> slots, string itemId)
    {
        return slots.SelectMany(slot => slot.Stacks)
            .Where(stack => stack.ItemId.Value == itemId)
            .Sum(stack => stack.Quantity);
    }
}
