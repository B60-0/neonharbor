using System;
using NeonHarbor.Core.Contracts;

namespace NeonHarbor.Gameplay.Weather
{
    public sealed class WeatherDefinition
    {
        public WeatherDefinition(
            string id,
            string displayName,
            float intensity,
            float visibilityModifier,
            float salesBonus,
            bool isWet,
            bool npcUmbrellas,
            int minDurationMinutes,
            int maxDurationMinutes)
        {
            if (!StableId.IsValid(id))
            {
                throw new ArgumentException("Weather ID must be a stable ID.", nameof(id));
            }

            if (string.IsNullOrWhiteSpace(displayName))
            {
                throw new ArgumentException("Weather display name is required.", nameof(displayName));
            }

            if (minDurationMinutes <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(minDurationMinutes), "Weather duration must be positive.");
            }

            if (maxDurationMinutes < minDurationMinutes)
            {
                throw new ArgumentOutOfRangeException(nameof(maxDurationMinutes), "Max duration must be at least min duration.");
            }

            Id = id;
            DisplayName = displayName;
            Intensity = intensity;
            VisibilityModifier = visibilityModifier;
            SalesBonus = salesBonus;
            IsWet = isWet;
            NpcUmbrellas = npcUmbrellas;
            MinDurationMinutes = minDurationMinutes;
            MaxDurationMinutes = maxDurationMinutes;
        }

        public string Id { get; }

        public string DisplayName { get; }

        public float Intensity { get; }

        public float VisibilityModifier { get; }

        public float SalesBonus { get; }

        public bool IsWet { get; }

        public bool NpcUmbrellas { get; }

        public int MinDurationMinutes { get; }

        public int MaxDurationMinutes { get; }
    }
}
