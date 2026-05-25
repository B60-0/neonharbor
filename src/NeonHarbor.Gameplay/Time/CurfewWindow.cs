using System;
using System.Collections.Generic;
using NeonHarbor.Core;
using NeonHarbor.Core.Contracts;

namespace NeonHarbor.Gameplay.Time
{
    public sealed class CurfewWindow
    {
        private readonly HashSet<GameDayOfWeek>? _activeStartDays;

        public CurfewWindow(string curfewId, TimeWindow window, IEnumerable<GameDayOfWeek>? activeStartDays)
        {
            if (!StableId.IsValid(curfewId))
            {
                throw new ArgumentException("Curfew ID must be a stable ID.", nameof(curfewId));
            }

            CurfewId = curfewId;
            Window = window;

            if (activeStartDays != null)
            {
                _activeStartDays = new HashSet<GameDayOfWeek>(activeStartDays);
            }
        }

        public string CurfewId { get; }

        public TimeWindow Window { get; }

        public bool IsActive(GameTimestamp now)
        {
            if (_activeStartDays == null || _activeStartDays.Count == 0)
            {
                return Window.Contains(now);
            }

            if (!Window.WrapsMidnight)
            {
                return _activeStartDays.Contains(now.DayOfWeek) && Window.Contains(now);
            }

            if (_activeStartDays.Contains(now.DayOfWeek) && now.MinuteOfDay >= Window.Start.MinuteOfDay)
            {
                return true;
            }

            GameDayOfWeek previousDay = PreviousDay(now.DayOfWeek);
            return _activeStartDays.Contains(previousDay) && now.MinuteOfDay < Window.End.MinuteOfDay;
        }

        private static GameDayOfWeek PreviousDay(GameDayOfWeek day)
        {
            return (GameDayOfWeek)(((int)day + GameTimestamp.DaysPerWeek - 1) % GameTimestamp.DaysPerWeek);
        }
    }
}
