using System;
using NeonHarbor.Gameplay.Shared;

namespace NeonHarbor.Gameplay.Outcomes
{
    public sealed class RespawnPointDefinition
    {
        public RespawnPointDefinition(
            string respawnPointId,
            string displayName,
            RespawnPointKind kind,
            string districtId,
            Vector3f position)
        {
            RespawnPointId = StableId.Require(respawnPointId, nameof(respawnPointId));

            if (string.IsNullOrWhiteSpace(displayName))
            {
                throw new ArgumentException("Display name is required.", nameof(displayName));
            }

            DisplayName = displayName;
            Kind = kind;
            DistrictId = StableId.Require(districtId, nameof(districtId));
            Position = position;
        }

        public string RespawnPointId { get; }

        public string DisplayName { get; }

        public RespawnPointKind Kind { get; }

        public string DistrictId { get; }

        public Vector3f Position { get; }
    }
}
