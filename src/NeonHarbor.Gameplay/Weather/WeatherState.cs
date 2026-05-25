using NeonHarbor.Core;

namespace NeonHarbor.Gameplay.Weather
{
    public sealed class WeatherState
    {
        public WeatherState(WeatherDefinition currentWeather, GameTimestamp startedAt, GameTimestamp endsAt)
        {
            CurrentWeather = currentWeather;
            StartedAt = startedAt;
            EndsAt = endsAt;
        }

        public WeatherDefinition CurrentWeather { get; }

        public GameTimestamp StartedAt { get; }

        public GameTimestamp EndsAt { get; }

        public string CurrentWeatherId
        {
            get { return CurrentWeather.Id; }
        }

        public float Intensity
        {
            get { return CurrentWeather.Intensity; }
        }

        public float VisibilityModifier
        {
            get { return CurrentWeather.VisibilityModifier; }
        }

        public float SalesBonus
        {
            get { return CurrentWeather.SalesBonus; }
        }

        public bool IsWet
        {
            get { return CurrentWeather.IsWet; }
        }

        public bool NpcUmbrellas
        {
            get { return CurrentWeather.NpcUmbrellas; }
        }
    }
}
