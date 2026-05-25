using System;
using System.Collections.Generic;
using System.Linq;

namespace NeonHarbor.Gameplay.Outcomes
{
    public sealed class RespawnPointRegistry
    {
        private readonly Dictionary<string, RespawnPointDefinition> points;

        public RespawnPointRegistry(IEnumerable<RespawnPointDefinition> definitions)
        {
            if (definitions == null)
            {
                throw new ArgumentNullException(nameof(definitions));
            }

            points = new Dictionary<string, RespawnPointDefinition>(StringComparer.Ordinal);
            foreach (RespawnPointDefinition definition in definitions)
            {
                if (points.ContainsKey(definition.RespawnPointId))
                {
                    throw new InvalidOperationException("Duplicate respawn point ID '" + definition.RespawnPointId + "'.");
                }

                points.Add(definition.RespawnPointId, definition);
            }
        }

        public RespawnPointDefinition GetRequired(string respawnPointId)
        {
            if (!points.TryGetValue(respawnPointId, out RespawnPointDefinition? point))
            {
                throw new KeyNotFoundException("Unknown respawn point ID '" + respawnPointId + "'.");
            }

            return point;
        }

        public RespawnPointDefinition GetFirstOfKind(RespawnPointKind kind)
        {
            RespawnPointDefinition? point = points.Values.FirstOrDefault(value => value.Kind == kind);
            if (point == null)
            {
                throw new InvalidOperationException("No respawn point exists for kind '" + kind + "'.");
            }

            return point;
        }
    }
}
