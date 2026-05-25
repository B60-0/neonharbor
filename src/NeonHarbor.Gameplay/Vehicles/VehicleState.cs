using System;
using System.Collections.Generic;
using NeonHarbor.Gameplay.Shared;

namespace NeonHarbor.Gameplay.Vehicles
{
    public sealed class OwnedVehicleState
    {
        public OwnedVehicleState(
            string vehicleInstanceId,
            VehicleDefinition definition,
            string parkingLocationId,
            Vector3f position,
            Vector3f rotationEuler,
            VehicleTrunkInventory? trunkInventory = null)
        {
            VehicleInstanceId = StableId.Require(vehicleInstanceId, nameof(vehicleInstanceId));
            Definition = definition ?? throw new ArgumentNullException(nameof(definition));
            ParkingLocationId = StableId.Require(parkingLocationId, nameof(parkingLocationId));
            Position = position;
            RotationEuler = rotationEuler;
            TrunkInventory = trunkInventory ?? new VehicleTrunkInventory(CreateTrunkContainerId(vehicleInstanceId), definition.CargoSlots);
        }

        public string VehicleInstanceId { get; }
        public VehicleDefinition Definition { get; }
        public string ParkingLocationId { get; private set; }
        public Vector3f Position { get; private set; }
        public Vector3f RotationEuler { get; private set; }
        public VehicleTrunkInventory TrunkInventory { get; }
        public bool IsTrunkOpen { get; private set; }
        public bool IsOccupied { get; private set; }

        public void ParkAt(string parkingLocationId, Vector3f position, Vector3f rotationEuler)
        {
            ParkingLocationId = StableId.Require(parkingLocationId, nameof(parkingLocationId));
            Position = position;
            RotationEuler = rotationEuler;
        }

        public void MarkEntered()
        {
            IsOccupied = true;
            IsTrunkOpen = false;
        }

        public void MarkExited()
        {
            IsOccupied = false;
        }

        public void OpenTrunk()
        {
            IsTrunkOpen = true;
        }

        public void CloseTrunk()
        {
            IsTrunkOpen = false;
        }

        public VehicleStateSnapshot ToSnapshot()
        {
            return new VehicleStateSnapshot
            {
                VehicleInstanceId = VehicleInstanceId,
                VehicleId = Definition.VehicleId,
                IsOwned = true,
                ParkingLocationId = ParkingLocationId,
                Position = Position,
                RotationEuler = RotationEuler,
                TrunkContainerId = TrunkInventory.ContainerId,
                TrunkInventory = TrunkInventory.ToSnapshot()
            };
        }

        public static string CreateTrunkContainerId(string vehicleInstanceId)
        {
            string normalized = StableId.Require(vehicleInstanceId, nameof(vehicleInstanceId));
            return normalized + "_trunk";
        }
    }

    public sealed class VehicleStateSnapshot
    {
        public string VehicleInstanceId { get; set; } = string.Empty;
        public string VehicleId { get; set; } = string.Empty;
        public bool IsOwned { get; set; }
        public string ParkingLocationId { get; set; } = string.Empty;
        public Vector3f Position { get; set; }
        public Vector3f RotationEuler { get; set; }
        public string TrunkContainerId { get; set; } = string.Empty;
        public VehicleTrunkInventorySnapshot TrunkInventory { get; set; } = new VehicleTrunkInventorySnapshot();
    }

    public sealed class VehicleOwnershipSnapshot
    {
        public int SchemaVersion { get; set; } = 1;
        public List<VehicleStateSnapshot> Entries { get; set; } = new List<VehicleStateSnapshot>();
    }
}
