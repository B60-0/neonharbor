using System;
using System.Collections.Generic;
using System.Linq;
using NeonHarbor.Core.Save;
using NeonHarbor.Gameplay.Economy;
using NeonHarbor.Gameplay.Player;
using NeonHarbor.Gameplay.Shared;

namespace NeonHarbor.Gameplay.Vehicles
{
    public sealed class VehicleActionResult
    {
        private VehicleActionResult(bool success, string error, OwnedVehicleState? vehicle)
        {
            Success = success;
            Error = error;
            Vehicle = vehicle;
        }

        public bool Success { get; }
        public string Error { get; }
        public OwnedVehicleState? Vehicle { get; }

        public static VehicleActionResult Ok(OwnedVehicleState vehicle)
        {
            return new VehicleActionResult(true, string.Empty, vehicle);
        }

        public static VehicleActionResult Fail(string error)
        {
            if (string.IsNullOrWhiteSpace(error))
            {
                throw new ArgumentException("Failure results require an error.", nameof(error));
            }

            return new VehicleActionResult(false, error, null);
        }
    }

    public sealed class VehicleOwnershipService
    {
        private readonly VehicleCatalog _catalog;
        private readonly Dictionary<string, OwnedVehicleState> _ownedByInstanceId = new Dictionary<string, OwnedVehicleState>(StringComparer.Ordinal);
        private readonly Dictionary<string, string> _instanceByVehicleId = new Dictionary<string, string>(StringComparer.Ordinal);

        public VehicleOwnershipService(VehicleCatalog catalog)
        {
            _catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
        }

        public IReadOnlyCollection<OwnedVehicleState> OwnedVehicles
        {
            get { return _ownedByInstanceId.Values; }
        }

        public VehicleActionResult PurchaseFromHarborAuto(string vehicleId, MoneyWallet wallet)
        {
            return PurchaseFromHarborAuto(vehicleId, wallet, null, Vector3f.Zero, Vector3f.Zero);
        }

        public VehicleActionResult PurchaseFromHarborAuto(
            string vehicleId,
            MoneyWallet wallet,
            string? parkingLocationId,
            Vector3f spawnPosition,
            Vector3f spawnRotationEuler)
        {
            if (wallet == null)
            {
                throw new ArgumentNullException(nameof(wallet));
            }

            if (!_catalog.TryGet(vehicleId, out VehicleDefinition definition))
            {
                return VehicleActionResult.Fail("unknown_vehicle");
            }

            if (_instanceByVehicleId.ContainsKey(definition.VehicleId))
            {
                return VehicleActionResult.Fail("vehicle_already_owned");
            }

            EconomyResult? spend = definition.Price > 0
                ? wallet.SpendAccountBalance(definition.Price)
                : null;
            if (spend != null && !spend.Success)
            {
                return VehicleActionResult.Fail(spend.Error);
            }

            string instanceId = CreateInstanceId(definition.VehicleId);
            var vehicle = new OwnedVehicleState(
                instanceId,
                definition,
                parkingLocationId ?? definition.DefaultParkingLocationId,
                spawnPosition,
                spawnRotationEuler);

            _ownedByInstanceId.Add(vehicle.VehicleInstanceId, vehicle);
            _instanceByVehicleId.Add(definition.VehicleId, vehicle.VehicleInstanceId);
            return VehicleActionResult.Ok(vehicle);
        }

        public VehicleActionResult EnterVehicle(PlayerContext player, string vehicleInstanceId)
        {
            if (player == null)
            {
                throw new ArgumentNullException(nameof(player));
            }

            if (!TryGetOwnedVehicle(vehicleInstanceId, out OwnedVehicleState vehicle))
            {
                return VehicleActionResult.Fail("vehicle_not_owned");
            }

            player.EnterVehicle(vehicle.VehicleInstanceId);
            vehicle.MarkEntered();
            return VehicleActionResult.Ok(vehicle);
        }

        public VehicleActionResult ExitVehicle(PlayerContext player)
        {
            if (player == null)
            {
                throw new ArgumentNullException(nameof(player));
            }

            string? activeVehicleId = player.ActiveVehicleId;
            if (activeVehicleId == null || !TryGetOwnedVehicle(activeVehicleId, out OwnedVehicleState vehicle))
            {
                return VehicleActionResult.Fail("no_owned_vehicle_active");
            }

            player.ExitVehicle();
            vehicle.MarkExited();
            return VehicleActionResult.Ok(vehicle);
        }

        public VehicleActionResult OpenTrunk(string vehicleInstanceId)
        {
            if (!TryGetOwnedVehicle(vehicleInstanceId, out OwnedVehicleState vehicle))
            {
                return VehicleActionResult.Fail("vehicle_not_owned");
            }

            vehicle.OpenTrunk();
            return VehicleActionResult.Ok(vehicle);
        }

        public VehicleActionResult CloseTrunk(string vehicleInstanceId)
        {
            if (!TryGetOwnedVehicle(vehicleInstanceId, out OwnedVehicleState vehicle))
            {
                return VehicleActionResult.Fail("vehicle_not_owned");
            }

            vehicle.CloseTrunk();
            return VehicleActionResult.Ok(vehicle);
        }

        public bool TryGetOwnedVehicle(string vehicleInstanceId, out OwnedVehicleState vehicle)
        {
            if (vehicleInstanceId == null)
            {
                vehicle = null!;
                return false;
            }

            return _ownedByInstanceId.TryGetValue(vehicleInstanceId, out vehicle!);
        }

        public VehicleOwnershipSnapshot ToSnapshot()
        {
            var snapshot = new VehicleOwnershipSnapshot();
            foreach (OwnedVehicleState vehicle in _ownedByInstanceId.Values)
            {
                snapshot.Entries.Add(vehicle.ToSnapshot());
            }

            return snapshot;
        }

        public void Load(VehicleOwnershipSnapshot snapshot)
        {
            if (snapshot == null)
            {
                throw new ArgumentNullException(nameof(snapshot));
            }

            _ownedByInstanceId.Clear();
            _instanceByVehicleId.Clear();

            foreach (VehicleStateSnapshot entry in snapshot.Entries)
            {
                if (!entry.IsOwned || !_catalog.TryGet(entry.VehicleId, out VehicleDefinition definition))
                {
                    continue;
                }

                if (entry.TrunkInventory != null && entry.TrunkInventory.SlotCount <= 0)
                {
                    entry.TrunkInventory.SlotCount = definition.CargoSlots;
                }

                VehicleTrunkInventory trunk = entry.TrunkInventory != null && !string.IsNullOrWhiteSpace(entry.TrunkInventory.ContainerId)
                    ? VehicleTrunkInventory.FromSnapshot(entry.TrunkInventory)
                    : new VehicleTrunkInventory(OwnedVehicleState.CreateTrunkContainerId(entry.VehicleInstanceId), definition.CargoSlots);

                var vehicle = new OwnedVehicleState(
                    entry.VehicleInstanceId,
                    definition,
                    string.IsNullOrWhiteSpace(entry.ParkingLocationId) ? definition.DefaultParkingLocationId : entry.ParkingLocationId,
                    entry.Position,
                    entry.RotationEuler,
                    trunk);

                _ownedByInstanceId[vehicle.VehicleInstanceId] = vehicle;
                _instanceByVehicleId[definition.VehicleId] = vehicle.VehicleInstanceId;
            }
        }

        public void WriteToSaveGame(SaveGame saveGame)
        {
            if (saveGame == null)
            {
                throw new ArgumentNullException(nameof(saveGame));
            }

            var trunkContainerIds = new HashSet<string>(
                saveGame.Vehicles.Entries
                    .Where(entry => !string.IsNullOrWhiteSpace(entry.TrunkContainerId))
                    .Select(entry => entry.TrunkContainerId),
                StringComparer.Ordinal);

            saveGame.Vehicles.Entries.Clear();

            foreach (OwnedVehicleState vehicle in _ownedByInstanceId.Values)
            {
                VehicleStateSnapshot snapshot = vehicle.ToSnapshot();
                saveGame.Vehicles.Entries.Add(new VehicleSaveState
                {
                    VehicleInstanceId = snapshot.VehicleInstanceId,
                    VehicleId = snapshot.VehicleId,
                    IsOwned = snapshot.IsOwned,
                    ParkingLocationId = snapshot.ParkingLocationId,
                    Position = ToSerializable(snapshot.Position),
                    RotationEuler = ToSerializable(snapshot.RotationEuler),
                    TrunkContainerId = snapshot.TrunkContainerId
                });

                trunkContainerIds.Add(snapshot.TrunkContainerId);
            }

            saveGame.Inventory.Containers.RemoveAll(container => trunkContainerIds.Contains(container.ContainerId));

            foreach (OwnedVehicleState vehicle in _ownedByInstanceId.Values)
            {
                VehicleTrunkInventorySnapshot trunk = vehicle.TrunkInventory.ToSnapshot();
                var container = new InventoryContainerSaveState
                {
                    ContainerId = trunk.ContainerId,
                    OwnerStableId = vehicle.Definition.VehicleId,
                    LocationStableId = vehicle.ParkingLocationId,
                    SlotCount = trunk.SlotCount
                };

                foreach (VehicleCargoStackSnapshot stack in trunk.Stacks)
                {
                    container.Stacks.Add(new ItemStackSaveState
                    {
                        StackId = stack.StackId,
                        SlotId = stack.SlotId,
                        ItemId = stack.ItemId,
                        Quantity = stack.Quantity
                    });
                }

                saveGame.Inventory.Containers.Add(container);
            }
        }

        public void LoadFromSaveGame(SaveGame saveGame)
        {
            if (saveGame == null)
            {
                throw new ArgumentNullException(nameof(saveGame));
            }

            var snapshot = new VehicleOwnershipSnapshot();
            foreach (VehicleSaveState entry in saveGame.Vehicles.Entries)
            {
                var vehicleSnapshot = new VehicleStateSnapshot
                {
                    VehicleInstanceId = entry.VehicleInstanceId,
                    VehicleId = entry.VehicleId,
                    IsOwned = entry.IsOwned,
                    ParkingLocationId = entry.ParkingLocationId,
                    Position = FromSerializable(entry.Position),
                    RotationEuler = FromSerializable(entry.RotationEuler),
                    TrunkContainerId = entry.TrunkContainerId
                };

                InventoryContainerSaveState? trunk = saveGame.Inventory.Containers.FirstOrDefault(container =>
                    string.Equals(container.ContainerId, entry.TrunkContainerId, StringComparison.Ordinal));

                if (trunk != null)
                {
                    vehicleSnapshot.TrunkInventory = new VehicleTrunkInventorySnapshot
                    {
                        ContainerId = trunk.ContainerId,
                        SlotCount = trunk.SlotCount
                    };

                    foreach (ItemStackSaveState stack in trunk.Stacks)
                    {
                        vehicleSnapshot.TrunkInventory.Stacks.Add(new VehicleCargoStackSnapshot
                        {
                            StackId = stack.StackId,
                            SlotId = stack.SlotId,
                            ItemId = stack.ItemId,
                            Quantity = stack.Quantity
                        });
                    }
                }

                snapshot.Entries.Add(vehicleSnapshot);
            }

            Load(snapshot);
        }

        private static string CreateInstanceId(string vehicleId)
        {
            return "vehicle_instance_" + vehicleId.Replace('.', '_');
        }

        private static SerializableVector3 ToSerializable(Vector3f value)
        {
            return new SerializableVector3
            {
                X = value.X,
                Y = value.Y,
                Z = value.Z
            };
        }

        private static Vector3f FromSerializable(SerializableVector3 value)
        {
            if (value == null)
            {
                return Vector3f.Zero;
            }

            return new Vector3f(value.X, value.Y, value.Z);
        }
    }
}
