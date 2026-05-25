using NeonHarbor.Core;

namespace NeonHarbor.Gameplay.Weather
{
    public sealed class WeatherTransitionEvent
    {
        public WeatherTransitionEvent(string previousWeatherId, string currentWeatherId, GameTimestamp occurredAt)
        {
            PreviousWeatherId = previousWeatherId;
            CurrentWeatherId = currentWeatherId;
            OccurredAt = occurredAt;
        }

        public string PreviousWeatherId { get; }

        public string CurrentWeatherId { get; }

        public GameTimestamp OccurredAt { get; }
    }
}
