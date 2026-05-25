namespace NeonHarbor.Gameplay.Weather
{
    public sealed class WeatherSchedulerSnapshot
    {
        public WeatherSchedulerSnapshot(string currentWeatherId, long startedAtMinutes, long endsAtMinutes, int seed, int transitionCount)
        {
            CurrentWeatherId = currentWeatherId;
            StartedAtMinutes = startedAtMinutes;
            EndsAtMinutes = endsAtMinutes;
            Seed = seed;
            TransitionCount = transitionCount;
        }

        public string CurrentWeatherId { get; }

        public long StartedAtMinutes { get; }

        public long EndsAtMinutes { get; }

        public int Seed { get; }

        public int TransitionCount { get; }
    }
}
