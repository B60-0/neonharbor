using System;
using NeonHarbor.Gameplay.Shared;

namespace NeonHarbor.Gameplay.Rivals
{
    public sealed class RivalEventDefinition
    {
        public RivalEventDefinition(
            string eventId,
            string displayName,
            RivalEventKind kind,
            string? districtId,
            RivalState minRivalState,
            int minInfluence,
            int weight,
            string summary)
        {
            EventId = StableId.Require(eventId, "eventId");

            if (string.IsNullOrWhiteSpace(displayName))
            {
                throw new ArgumentException("Display name is required.", "displayName");
            }

            if (minInfluence < 0 || minInfluence > RivalTuning.MaxInfluence)
            {
                throw new ArgumentOutOfRangeException("minInfluence");
            }

            if (weight <= 0)
            {
                throw new ArgumentOutOfRangeException("weight");
            }

            DisplayName = displayName;
            Kind = kind;
            DistrictId = string.IsNullOrWhiteSpace(districtId) ? null : StableId.Require(districtId, "districtId");
            MinRivalState = minRivalState;
            MinInfluence = minInfluence;
            Weight = weight;
            Summary = summary ?? string.Empty;
        }

        public string EventId { get; private set; }

        public string DisplayName { get; private set; }

        public RivalEventKind Kind { get; private set; }

        public string? DistrictId { get; private set; }

        public RivalState MinRivalState { get; private set; }

        public int MinInfluence { get; private set; }

        public int Weight { get; private set; }

        public string Summary { get; private set; }
    }
}
