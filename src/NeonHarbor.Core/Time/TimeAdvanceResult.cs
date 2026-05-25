namespace NeonHarbor.Core
{
    public sealed class TimeAdvanceResult
    {
        public TimeAdvanceResult(GameTimestamp previous, GameTimestamp current, long elapsedGameMinutes)
        {
            Previous = previous;
            Current = current;
            ElapsedGameMinutes = elapsedGameMinutes;
        }

        public GameTimestamp Previous { get; }

        public GameTimestamp Current { get; }

        public long ElapsedGameMinutes { get; }

        public bool CrossedDay
        {
            get { return Current.TotalDays != Previous.TotalDays; }
        }

        public bool CrossedWeek
        {
            get { return Current.WeekNumber != Previous.WeekNumber; }
        }
    }
}
