using System;
using NeonHarbor.Core.Data;
using NeonHarbor.Gameplay.Shared;

namespace NeonHarbor.Gameplay.Vehicles
{
    public sealed class VehicleDefinition
    {
        public VehicleDefinition(
            string vehicleId,
            string displayName,
            int price,
            int cargoSlots,
            int speedRating,
            float topSpeed,
            float acceleration,
            string spawnLocationId,
            string defaultParkingLocationId)
        {
            VehicleId = StableId.Require(vehicleId, nameof(vehicleId));
            DisplayName = string.IsNullOrWhiteSpace(displayName) ? vehicleId : displayName;
            Price = RequireNonNegative(price, nameof(price));
            CargoSlots = RequirePositive(cargoSlots, nameof(cargoSlots));
            SpeedRating = RequirePositive(speedRating, nameof(speedRating));
            TopSpeed = RequirePositive(topSpeed, nameof(topSpeed));
            Acceleration = RequirePositive(acceleration, nameof(acceleration));
            SpawnLocationId = StableId.Require(spawnLocationId, nameof(spawnLocationId));
            DefaultParkingLocationId = StableId.Require(defaultParkingLocationId, nameof(defaultParkingLocationId));
        }

        public string VehicleId { get; }
        public string DisplayName { get; }
        public int Price { get; }
        public int CargoSlots { get; }
        public int SpeedRating { get; }
        public float TopSpeed { get; }
        public float Acceleration { get; }
        public string SpawnLocationId { get; }
        public string DefaultParkingLocationId { get; }

        public static VehicleDefinition FromContentDef(
            VehicleDef definition,
            string fallbackSpawnLocationId,
            string fallbackParkingLocationId)
        {
            if (definition == null)
            {
                throw new ArgumentNullException(nameof(definition));
            }

            return new VehicleDefinition(
                definition.Id,
                definition.DisplayName,
                definition.Price,
                definition.CargoSlots,
                definition.SpeedRating,
                (float)definition.TopSpeed,
                (float)definition.Acceleration,
                string.IsNullOrWhiteSpace(definition.SpawnLocationId) ? fallbackSpawnLocationId : definition.SpawnLocationId,
                string.IsNullOrWhiteSpace(definition.DefaultParkingLocationId) ? fallbackParkingLocationId : definition.DefaultParkingLocationId);
        }

        private static int RequireNonNegative(int value, string parameterName)
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(parameterName, "Value must not be negative.");
            }

            return value;
        }

        private static int RequirePositive(int value, string parameterName)
        {
            if (value <= 0)
            {
                throw new ArgumentOutOfRangeException(parameterName, "Value must be positive.");
            }

            return value;
        }

        private static float RequirePositive(float value, string parameterName)
        {
            if (value <= 0.0f || float.IsNaN(value) || float.IsInfinity(value))
            {
                throw new ArgumentOutOfRangeException(parameterName, "Value must be a finite positive number.");
            }

            return value;
        }
    }
}
