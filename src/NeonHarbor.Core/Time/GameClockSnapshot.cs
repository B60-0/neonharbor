namespace NeonHarbor.Core
{
    public sealed class GameClockSnapshot
    {
        public GameClockSnapshot(long totalMinutes, double gameMinutesPerRealSecond, double fractionalMinutes)
        {
            TotalMinutes = totalMinutes;
            GameMinutesPerRealSecond = gameMinutesPerRealSecond;
            FractionalMinutes = fractionalMinutes;
        }

        public long TotalMinutes { get; }

        public double GameMinutesPerRealSecond { get; }

        public double FractionalMinutes { get; }
    }
}
