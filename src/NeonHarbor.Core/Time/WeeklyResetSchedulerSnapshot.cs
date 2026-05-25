namespace NeonHarbor.Core
{
    public sealed class WeeklyResetSchedulerSnapshot
    {
        public WeeklyResetSchedulerSnapshot(string eventId, int lastProcessedWeek)
        {
            EventId = eventId;
            LastProcessedWeek = lastProcessedWeek;
        }

        public string EventId { get; }

        public int LastProcessedWeek { get; }
    }
}
