using System;
using System.Collections.Generic;
using NeonHarbor.Core.Contracts;

namespace NeonHarbor.Core
{
    public sealed class WeeklyResetScheduler
    {
        private readonly string _eventId;
        private int _lastProcessedWeek;

        public WeeklyResetScheduler(string eventId, GameTimestamp start)
            : this(eventId, start.WeekNumber)
        {
        }

        private WeeklyResetScheduler(string eventId, int lastProcessedWeek)
        {
            if (!StableId.IsValid(eventId))
            {
                throw new ArgumentException("Weekly reset event ID must be a stable ID.", nameof(eventId));
            }

            if (lastProcessedWeek < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(lastProcessedWeek), "Week numbers start at 1.");
            }

            _eventId = eventId;
            _lastProcessedWeek = lastProcessedWeek;
        }

        public int LastProcessedWeek
        {
            get { return _lastProcessedWeek; }
        }

        public IReadOnlyList<GameTimeEvent> AdvanceTo(GameTimestamp now)
        {
            var events = new List<GameTimeEvent>();
            while (_lastProcessedWeek < now.WeekNumber)
            {
                _lastProcessedWeek++;
                GameTimestamp occurredAt = GameTimestamp.FromParts(_lastProcessedWeek, GameDayOfWeek.Monday, 0, 0);
                events.Add(new GameTimeEvent(_eventId, GameTimeEventType.WeeklyReset, occurredAt, _eventId));
            }

            return events;
        }

        public WeeklyResetSchedulerSnapshot ToSnapshot()
        {
            return new WeeklyResetSchedulerSnapshot(_eventId, _lastProcessedWeek);
        }

        public static WeeklyResetScheduler FromSnapshot(WeeklyResetSchedulerSnapshot snapshot)
        {
            return new WeeklyResetScheduler(snapshot.EventId, snapshot.LastProcessedWeek);
        }
    }
}
