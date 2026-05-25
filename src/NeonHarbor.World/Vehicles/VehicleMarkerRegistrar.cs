using System;
using System.Collections.Generic;
using NeonHarbor.World.Districts;
using NeonHarbor.World.Markers;

namespace NeonHarbor.World.Vehicles
{
    public sealed class VehicleMarkerSource
    {
        public string VehicleInstanceId { get; set; } = string.Empty;
        public string VehicleId { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public bool IsOwned { get; set; }
        public string ParkingLocationId { get; set; } = string.Empty;
        public MapCoordinate Coordinate { get; set; } = MapCoordinate.Origin;
    }

    public sealed class VehicleMarkerRegistrar
    {
        public const string VehicleMarkerCategory = "vehicle";

        public int RegisterOwnedVehicles(IEnumerable<VehicleMarkerSource> vehicles, MapMarkerManager markers)
        {
            if (vehicles == null)
            {
                throw new ArgumentNullException(nameof(vehicles));
            }

            if (markers == null)
            {
                throw new ArgumentNullException(nameof(markers));
            }

            int registered = 0;
            foreach (VehicleMarkerSource vehicle in vehicles)
            {
                if (vehicle == null || !vehicle.IsOwned || string.IsNullOrWhiteSpace(vehicle.VehicleInstanceId))
                {
                    continue;
                }

                string markerId = "marker.vehicle." + vehicle.VehicleInstanceId;
                markers.Register(new MapMarker
                {
                    Id = markerId,
                    Kind = MapMarkerKind.Vehicle,
                    DistrictId = vehicle.ParkingLocationId,
                    DisplayName = string.IsNullOrWhiteSpace(vehicle.DisplayName) ? vehicle.VehicleId : vehicle.DisplayName,
                    Coordinate = vehicle.Coordinate,
                    IsActive = true,
                    IsDiscovered = true,
                    RequiresUnlockedDistrict = false,
                    SourceId = vehicle.VehicleInstanceId,
                    LocationId = vehicle.ParkingLocationId,
                    Tags = new[] { VehicleMarkerCategory }
                });
                registered++;
            }

            return registered;
        }
    }
}
