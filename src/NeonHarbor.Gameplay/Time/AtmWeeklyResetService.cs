using System.Collections.Generic;
using NeonHarbor.Core;

namespace NeonHarbor.Gameplay.Time
{
    public sealed class AtmWeeklyResetService
    {
        public const string WeeklyResetEventId = "atm_weekly_deposit_reset";

        private readonly WeeklyResetScheduler _scheduler;

        public AtmWeeklyResetService(GameTimestamp start)
        {
            _scheduler = new WeeklyResetScheduler(WeeklyResetEventId, start);
        }

        private AtmWeeklyResetService(WeeklyResetScheduler scheduler)
        {
            _scheduler = scheduler;
        }

        public IReadOnlyList<GameTimeEvent> AdvanceTo(GameTimestamp now)
        {
            return _scheduler.AdvanceTo(now);
        }

        public WeeklyResetSchedulerSnapshot ToSnapshot()
        {
            return _scheduler.ToSnapshot();
        }

        public static AtmWeeklyResetService FromSnapshot(WeeklyResetSchedulerSnapshot snapshot)
        {
            return new AtmWeeklyResetService(WeeklyResetScheduler.FromSnapshot(snapshot));
        }
    }
}
