using System.Collections.Generic;
using NeonHarbor.Gameplay.Police;

namespace NeonHarbor.Gameplay.Vehicles
{
    public sealed class VehicleSearchReport
    {
        public string VehicleInstanceId { get; set; } = string.Empty;
        public string VehicleId { get; set; } = string.Empty;
        public string TrunkContainerId { get; set; } = string.Empty;
        public List<VehicleCargoStackSnapshot> TrunkContents { get; set; } = new List<VehicleCargoStackSnapshot>();
    }

    public sealed class VehicleCheckpointSearchHook
    {
        private readonly VehicleOwnershipService _vehicles;

        public VehicleCheckpointSearchHook(VehicleOwnershipService vehicles)
        {
            _vehicles = vehicles ?? throw new System.ArgumentNullException(nameof(vehicles));
        }

        public bool TrySearchVehicle(string vehicleInstanceId, out VehicleSearchReport report)
        {
            if (!_vehicles.TryGetOwnedVehicle(vehicleInstanceId, out OwnedVehicleState vehicle))
            {
                report = null!;
                return false;
            }

            report = new VehicleSearchReport
            {
                VehicleInstanceId = vehicle.VehicleInstanceId,
                VehicleId = vehicle.Definition.VehicleId,
                TrunkContainerId = vehicle.TrunkInventory.ContainerId
            };

            VehicleTrunkInventorySnapshot trunk = vehicle.TrunkInventory.ToSnapshot();
            foreach (VehicleCargoStackSnapshot stack in trunk.Stacks)
            {
                report.TrunkContents.Add(stack);
            }

            return true;
        }
    }

    public sealed class VehiclePoliceSearchProvider : IVehicleSearchProvider
    {
        private readonly VehicleSearchReport _report;

        public VehiclePoliceSearchProvider(VehicleSearchReport report)
        {
            _report = report ?? throw new System.ArgumentNullException(nameof(report));
        }

        public IEnumerable<PoliceSearchItem> GetSearchableCargo()
        {
            foreach (VehicleCargoStackSnapshot stack in _report.TrunkContents)
            {
                if (stack.Quantity > 0 && !string.IsNullOrWhiteSpace(stack.ItemId))
                {
                    yield return new PoliceSearchItem(stack.ItemId, stack.Quantity, _report.TrunkContainerId);
                }
            }
        }

        public static bool TryCreate(VehicleCheckpointSearchHook hook, string vehicleInstanceId, out VehiclePoliceSearchProvider provider)
        {
            if (hook == null)
            {
                throw new System.ArgumentNullException(nameof(hook));
            }

            if (!hook.TrySearchVehicle(vehicleInstanceId, out VehicleSearchReport report))
            {
                provider = null!;
                return false;
            }

            provider = new VehiclePoliceSearchProvider(report);
            return true;
        }
    }
}
