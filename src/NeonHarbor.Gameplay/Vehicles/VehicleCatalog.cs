using System;
using System.Collections.Generic;
using NeonHarbor.Core.Data;

namespace NeonHarbor.Gameplay.Vehicles
{
    public sealed class VehicleCatalog
    {
        private readonly Dictionary<string, VehicleDefinition> _definitions;

        public VehicleCatalog(IEnumerable<VehicleDefinition> definitions)
        {
            if (definitions == null)
            {
                throw new ArgumentNullException(nameof(definitions));
            }

            _definitions = new Dictionary<string, VehicleDefinition>(StringComparer.Ordinal);
            foreach (VehicleDefinition definition in definitions)
            {
                if (_definitions.ContainsKey(definition.VehicleId))
                {
                    throw new InvalidOperationException("Duplicate vehicle definition '" + definition.VehicleId + "'.");
                }

                _definitions.Add(definition.VehicleId, definition);
            }
        }

        public IReadOnlyCollection<VehicleDefinition> Definitions
        {
            get { return _definitions.Values; }
        }

        public bool TryGet(string vehicleId, out VehicleDefinition definition)
        {
            if (vehicleId == null)
            {
                definition = null!;
                return false;
            }

            return _definitions.TryGetValue(vehicleId, out definition!);
        }

        public VehicleDefinition Require(string vehicleId)
        {
            if (!TryGet(vehicleId, out VehicleDefinition definition))
            {
                throw new InvalidOperationException("Unknown vehicle definition '" + vehicleId + "'.");
            }

            return definition;
        }

        public static VehicleCatalog FromContentDefs(
            IEnumerable<VehicleDef> definitions,
            string fallbackSpawnLocationId,
            string fallbackParkingLocationId)
        {
            if (definitions == null)
            {
                throw new ArgumentNullException(nameof(definitions));
            }

            var mapped = new List<VehicleDefinition>();
            foreach (VehicleDef definition in definitions)
            {
                mapped.Add(VehicleDefinition.FromContentDef(definition, fallbackSpawnLocationId, fallbackParkingLocationId));
            }

            return new VehicleCatalog(mapped);
        }
    }
}
