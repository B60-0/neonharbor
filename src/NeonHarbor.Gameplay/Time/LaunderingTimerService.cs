using NeonHarbor.Core;

namespace NeonHarbor.Gameplay.Time
{
    public sealed class LaunderingTimerService
    {
        public const int BaselineDurationMinutes = GameTimestamp.MinutesPerDay;

        private readonly TimedOperationQueue _timers;

        public LaunderingTimerService()
            : this(new TimedOperationQueue())
        {
        }

        private LaunderingTimerService(TimedOperationQueue timers)
        {
            _timers = timers;
        }

        public TimedOperationQueue Timers
        {
            get { return _timers; }
        }

        public TimedOperation StartLaundering(string queueId, string businessId, GameTimestamp now)
        {
            return _timers.Start(queueId, businessId, now, BaselineDurationMinutes);
        }

        public static LaunderingTimerService FromSnapshots(System.Collections.Generic.IEnumerable<TimedOperationSnapshot> snapshots)
        {
            return new LaunderingTimerService(TimedOperationQueue.FromSnapshots(snapshots));
        }
    }
}
