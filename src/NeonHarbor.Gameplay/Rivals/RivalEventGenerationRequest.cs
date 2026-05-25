using System;
using NeonHarbor.Gameplay.Shared;

namespace NeonHarbor.Gameplay.Rivals
{
    public sealed class RivalEventGenerationRequest
    {
        public RivalEventGenerationRequest(
            string districtId,
            int currentMinute,
            int seed,
            string? brokerId = null,
            string? deadDropId = null)
        {
            DistrictId = StableId.Require(districtId, "districtId");

            if (currentMinute < 0)
            {
                throw new ArgumentOutOfRangeException("currentMinute");
            }

            CurrentMinute = currentMinute;
            Seed = seed;
            BrokerId = string.IsNullOrWhiteSpace(brokerId) ? null : StableId.Require(brokerId, "brokerId");
            DeadDropId = string.IsNullOrWhiteSpace(deadDropId) ? null : StableId.Require(deadDropId, "deadDropId");
        }

        public string DistrictId { get; private set; }

        public int CurrentMinute { get; private set; }

        public int Seed { get; private set; }

        public string? BrokerId { get; private set; }

        public string? DeadDropId { get; private set; }
    }
}
