using System.Linq;
using NeonHarbor.Core.Data;
using NeonHarbor.Core.Save;
using NeonHarbor.Gameplay.Economy;
using NeonHarbor.Gameplay.Player;
using NeonHarbor.Gameplay.Police;
using NeonHarbor.Gameplay.Vehicles;
using NeonHarbor.World.Districts;
using NeonHarbor.World.Markers;
using NeonHarbor.World.Vehicles;

namespace NeonHarbor.Tests.Vehicles;

internal static class VehicleSystemTests
{
    public static void PurchaseCreatesOwnedTrunkAndEnterExitHooks()
    {
        VehicleOwnershipService vehicles = CreateVehicleService();
        var wallet = new MoneyWallet(new MoneySnapshot { AccountBalance = 5000 });

        VehicleActionResult purchased = vehicles.PurchaseFromHarborAuto("rustline_compact", wallet);

        TestAssert.True(purchased.Success, "Harbor Auto purchase should succeed.");
        TestAssert.Equal(2800, wallet.AccountBalance, "Vehicle price should be deducted from account balance.");
        TestAssert.Equal(6, purchased.Vehicle!.Definition.CargoSlots, "Cargo slots should come from authored data.");
        TestAssert.Equal("vehicle_instance_rustline_compact_trunk", purchased.Vehicle.TrunkInventory.ContainerId, "Trunk container ID should be stable.");

        var player = new PlayerContext("player_primary");
        TestAssert.True(vehicles.EnterVehicle(player, purchased.Vehicle.VehicleInstanceId).Success, "Enter hook should succeed.");
        TestAssert.Equal(purchased.Vehicle.VehicleInstanceId, player.ActiveVehicleId, "Player active vehicle should update.");
        TestAssert.True(vehicles.ExitVehicle(player).Success, "Exit hook should succeed.");
        TestAssert.True(vehicles.OpenTrunk(purchased.Vehicle.VehicleInstanceId).Success, "Open trunk hook should succeed.");
        TestAssert.True(purchased.Vehicle.IsTrunkOpen, "Trunk should be open.");
        TestAssert.True(vehicles.CloseTrunk(purchased.Vehicle.VehicleInstanceId).Success, "Close trunk hook should succeed.");
    }

    public static void TrunkInventoryPersistsThroughSaveGame()
    {
        VehicleOwnershipService vehicles = CreateVehicleService();
        var wallet = new MoneyWallet(new MoneySnapshot { AccountBalance = 5000 });
        OwnedVehicleState vehicle = vehicles.PurchaseFromHarborAuto("rustline_compact", wallet).Vehicle!;
        TestAssert.True(vehicle.TrunkInventory.Add("item.neon_pouch", 3).Success, "Cargo add should succeed.");

        var saveGame = new SaveGame();
        vehicles.WriteToSaveGame(saveGame);

        VehicleOwnershipService loaded = CreateVehicleService();
        loaded.LoadFromSaveGame(saveGame);

        TestAssert.Equal(1, saveGame.Vehicles.Entries.Count, "Vehicle save section should contain owned vehicle.");
        TestAssert.Equal(vehicle.TrunkInventory.ContainerId, saveGame.Inventory.Containers.Single().ContainerId, "Trunk should be saved as an inventory container.");
        TestAssert.True(loaded.TryGetOwnedVehicle(vehicle.VehicleInstanceId, out OwnedVehicleState loadedVehicle), "Vehicle should load from save.");
        TestAssert.Equal(3, loadedVehicle.TrunkInventory.Stacks.Single().Quantity, "Trunk quantity should round trip.");
    }

    public static void CargoTransferMovesStacks()
    {
        VehicleTrunkInventory source = new VehicleTrunkInventory("container.source", 2);
        VehicleTrunkInventory destination = new VehicleTrunkInventory("container.destination", 1);
        TestAssert.True(source.Add("item.neon_pouch", 5).Success, "Source cargo add should succeed.");

        VehicleCargoResult transferred = source.TransferTo(destination, "item.neon_pouch", 2);

        TestAssert.True(transferred.Success, "Cargo transfer should succeed.");
        TestAssert.Equal(3, source.Stacks[0].Quantity, "Source quantity should decrease.");
        TestAssert.Equal(2, destination.Stacks[0].Quantity, "Destination quantity should increase.");
    }

    public static void MarkerRegistrationAddsVehicleMarker()
    {
        var markers = new MapMarkerManager();
        var registrar = new VehicleMarkerRegistrar();

        int registered = registrar.RegisterOwnedVehicles(new[]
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
        }, markers);

        MapMarker marker = markers.Markers.Single(marker => marker.Id == "marker.vehicle.vehicle_instance_rustline_compact");
        TestAssert.Equal(1, registered, "One vehicle marker should register.");
        TestAssert.Equal(MapMarkerKind.Vehicle, marker.Kind, "Marker kind should be vehicle.");
        TestAssert.Equal("vehicle_instance_rustline_compact", marker.SourceId, "Marker should target vehicle instance.");
    }

    public static void CheckpointSearchExposesTrunkContents()
    {
        VehicleOwnershipService vehicles = CreateVehicleService();
        var wallet = new MoneyWallet(new MoneySnapshot { AccountBalance = 5000 });
        OwnedVehicleState vehicle = vehicles.PurchaseFromHarborAuto("rustline_compact", wallet).Vehicle!;
        TestAssert.True(vehicle.TrunkInventory.Add("item.neon_pouch", 2).Success, "Trunk cargo add should succeed.");

        var hook = new VehicleCheckpointSearchHook(vehicles);
        TestAssert.True(hook.TrySearchVehicle(vehicle.VehicleInstanceId, out VehicleSearchReport report), "Checkpoint hook should find owned vehicle.");
        TestAssert.Equal("item.neon_pouch", report.TrunkContents.Single().ItemId, "Search report should expose trunk item.");
        TestAssert.True(VehiclePoliceSearchProvider.TryCreate(hook, vehicle.VehicleInstanceId, out VehiclePoliceSearchProvider provider), "Police adapter should create.");

        PoliceSearchItem item = provider.GetSearchableCargo().Single();
        TestAssert.Equal("item.neon_pouch", item.ItemId, "Police search item should expose trunk item.");
        TestAssert.Equal(vehicle.TrunkInventory.ContainerId, item.ContainerId, "Police search item should retain trunk container.");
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
}
