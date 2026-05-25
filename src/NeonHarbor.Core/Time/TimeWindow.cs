using System;

namespace NeonHarbor.Core
{
    public sealed class TimeWindow
    {
        public TimeWindow(TimeOfDay start, int durationMinutes)
        {
            if (durationMinutes <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(durationMinutes), "Window duration must be positive.");
            }

            Start = start;
            DurationMinutes = durationMinutes;
            End = start.AddMinutes(durationMinutes);
        }

        public TimeOfDay Start { get; }

        public TimeOfDay End { get; }

        public int DurationMinutes { get; }

        public bool CoversFullDay
        {
            get { return DurationMinutes >= GameTimestamp.MinutesPerDay; }
        }

        public bool WrapsMidnight
        {
            get { return !CoversFullDay && Start.MinuteOfDay + DurationMinutes > GameTimestamp.MinutesPerDay; }
        }

        public bool Contains(GameTimestamp timestamp)
        {
            return ContainsMinuteOfDay(timestamp.MinuteOfDay);
        }

        public bool ContainsMinuteOfDay(int minuteOfDay)
        {
            if (minuteOfDay < 0 || minuteOfDay >= GameTimestamp.MinutesPerDay)
            {
                throw new ArgumentOutOfRangeException(nameof(minuteOfDay), "Minute of day must be between 0 and 1439.");
            }

            if (CoversFullDay)
            {
                return true;
            }

            if (!WrapsMidnight)
            {
                return minuteOfDay >= Start.MinuteOfDay && minuteOfDay < End.MinuteOfDay;
            }

            return minuteOfDay >= Start.MinuteOfDay || minuteOfDay < End.MinuteOfDay;
        }

        public static TimeWindow FromStartAndDuration(string start, int durationMinutes)
        {
            return new TimeWindow(TimeOfDay.Parse(start), durationMinutes);
        }
    }
}
