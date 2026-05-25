using System.Linq;
using NeonHarbor.Core;
using NeonHarbor.Gameplay.Time;

namespace NeonHarbor.Tests
{
    internal static class TimeSystemTests
    {
        public static void AdvancesAcceleratedTime()
        {
            var start = GameTimestamp.FromParts(1, GameDayOfWeek.Monday, 23, 30);
            var clock = new GameClock(start, 30.0);

            TimeAdvanceResult result = clock.AdvanceRealSeconds(2.0);

            TestAssert.Equal(60L, result.ElapsedGameMinutes, "Two real seconds at 30 game minutes per second should advance one game hour.");
            TestAssert.Equal(GameDayOfWeek.Tuesday, clock.Now.DayOfWeek, "Clock should cross into Tuesday.");
            TestAssert.Equal(0, clock.Now.Hour, "Clock hour should wrap to midnight.");
            TestAssert.Equal(30, clock.Now.Minute, "Clock minute should be preserved after hour advance.");
            TestAssert.True(result.CrossedDay, "Advance result should report day crossing.");
            TestAssert.False(result.CrossedWeek, "Advance result should not report week crossing.");
        }

        public static void DetectsCustomerOrderWindow()
        {
            OrderWindowSchedule schedule = OrderWindowSchedule.TwoHourWindow("cust_rust_001", "19:30", GameDayOfWeek.Tuesday);

            TestAssert.True(
                schedule.IsInsideWindow(GameTimestamp.FromParts(1, GameDayOfWeek.Tuesday, 20, 0)),
                "20:00 Tuesday should be inside a Tuesday 19:30-21:30 order window.");

            TestAssert.False(
                schedule.IsInsideWindow(GameTimestamp.FromParts(1, GameDayOfWeek.Tuesday, 21, 31)),
                "Times after the two-hour order window should be outside.");

            TestAssert.False(
                schedule.IsInsideWindow(GameTimestamp.FromParts(1, GameDayOfWeek.Wednesday, 20, 0)),
                "Preferred-day order window should not match a different day.");
        }

        public static void RaisesWeeklyAtmResetEvent()
        {
            var start = GameTimestamp.FromParts(1, GameDayOfWeek.Sunday, 23, 50);
            var reset = new AtmWeeklyResetService(start);
            var nextWeek = start.AddMinutes(20);

            var events = reset.AdvanceTo(nextWeek);

            TestAssert.Equal(1, events.Count, "Crossing into a new week should raise exactly one ATM reset event.");
            TestAssert.Equal(AtmWeeklyResetService.WeeklyResetEventId, events[0].EventId, "ATM reset should use a stable event ID.");
            TestAssert.Equal(GameTimeEventType.WeeklyReset, events[0].EventType, "ATM reset should be a weekly reset event.");
            TestAssert.Equal(2, events[0].OccurredAt.WeekNumber, "ATM reset should occur at the start of week 2.");

            TestAssert.Equal(0, reset.AdvanceTo(nextWeek.AddMinutes(1)).Count, "ATM reset should not fire twice for the same week.");
        }

        public static void DetectsOvernightCurfewWindow()
        {
            var curfew = new CurfewWindow(
                "curfew_rust_quay_weekend",
                TimeWindow.FromStartAndDuration("22:00", 8 * GameTimestamp.MinutesPerHour),
                new[] { GameDayOfWeek.Friday, GameDayOfWeek.Saturday });

            TestAssert.True(
                curfew.IsActive(GameTimestamp.FromParts(1, GameDayOfWeek.Friday, 23, 0)),
                "Friday 23:00 should be inside a Friday-start curfew.");

            TestAssert.True(
                curfew.IsActive(GameTimestamp.FromParts(1, GameDayOfWeek.Saturday, 5, 30)),
                "Saturday 05:30 should still be inside the Friday-start overnight curfew.");

            TestAssert.False(
                curfew.IsActive(GameTimestamp.FromParts(1, GameDayOfWeek.Saturday, 12, 0)),
                "Saturday noon should be outside the overnight curfew.");

            TestAssert.False(
                curfew.IsActive(GameTimestamp.FromParts(1, GameDayOfWeek.Monday, 23, 0)),
                "Monday should not use the weekend curfew start days.");
        }

        public static void ContinuesLaunderingTimerAfterSnapshot()
        {
            var start = GameTimestamp.FromParts(1, GameDayOfWeek.Monday, 8, 0);
            var service = new LaunderingTimerService();
            service.StartLaundering("launder_queue_001", "biz_lantern_ledger", start);

            GameTimestamp savedAt = start.AddMinutes(8 * GameTimestamp.MinutesPerHour);
            TestAssert.Equal(16 * GameTimestamp.MinutesPerHour, service.Timers.GetRemainingMinutes("launder_queue_001", savedAt), "Eight elapsed hours should leave sixteen hours.");

            var restored = LaunderingTimerService.FromSnapshots(service.Timers.ToSnapshots());
            GameTimestamp completedAt = start.AddMinutes(GameTimestamp.MinutesPerDay);
            var events = restored.Timers.AdvanceTo(completedAt);

            TestAssert.Equal(1, events.Count, "Restored laundering timer should complete once.");
            TestAssert.Equal("launder_queue_001", events[0].EventId, "Completion event should preserve the timer stable ID.");
            TestAssert.Equal("biz_lantern_ledger", events[0].SourceId, "Completion event should preserve the business stable ID.");
            TestAssert.Equal(0, restored.Timers.Count, "Completed laundering timer should be removed from active timers.");
            TestAssert.False(restored.Timers.ToSnapshots().Any(), "No active laundering timer snapshots should remain.");
        }
    }
}
