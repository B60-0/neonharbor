using System;
using NeonHarbor.Core;
using NeonHarbor.Core.Contracts;

namespace NeonHarbor.Gameplay.Time
{
    public sealed class OrderWindowSchedule
    {
        public const int DefaultOrderWindowMinutes = 120;

        public OrderWindowSchedule(string customerId, TimeOfDay orderTime, GameDayOfWeek? preferredDay, int durationMinutes)
        {
            if (!StableId.IsValid(customerId))
            {
                throw new ArgumentException("Customer ID must be a stable ID.", nameof(customerId));
            }

            CustomerId = customerId;
            PreferredDay = preferredDay;
            Window = new TimeWindow(orderTime, durationMinutes);
        }

        public string CustomerId { get; }

        public GameDayOfWeek? PreferredDay { get; }

        public TimeWindow Window { get; }

        public bool IsInsideWindow(GameTimestamp now)
        {
            if (!PreferredDay.HasValue)
            {
                return Window.Contains(now);
            }

            if (!Window.WrapsMidnight)
            {
                return now.DayOfWeek == PreferredDay.Value && Window.Contains(now);
            }

            GameDayOfWeek nextDay = NextDay(PreferredDay.Value);
            bool onStartDay = now.DayOfWeek == PreferredDay.Value && now.MinuteOfDay >= Window.Start.MinuteOfDay;
            bool onNextDay = now.DayOfWeek == nextDay && now.MinuteOfDay < Window.End.MinuteOfDay;
            return onStartDay || onNextDay;
        }

        public static OrderWindowSchedule TwoHourWindow(string customerId, string orderTime, GameDayOfWeek? preferredDay)
        {
            return new OrderWindowSchedule(customerId, TimeOfDay.Parse(orderTime), preferredDay, DefaultOrderWindowMinutes);
        }

        private static GameDayOfWeek NextDay(GameDayOfWeek day)
        {
            return (GameDayOfWeek)(((int)day + 1) % GameTimestamp.DaysPerWeek);
        }
    }
}
