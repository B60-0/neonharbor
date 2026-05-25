using System;
using System.Globalization;

namespace NeonHarbor.Core
{
    public readonly struct TimeOfDay : IEquatable<TimeOfDay>
    {
        public TimeOfDay(int hour, int minute)
        {
            if (hour < 0 || hour >= GameTimestamp.HoursPerDay)
            {
                throw new ArgumentOutOfRangeException(nameof(hour), "Hour must be between 0 and 23.");
            }

            if (minute < 0 || minute >= GameTimestamp.MinutesPerHour)
            {
                throw new ArgumentOutOfRangeException(nameof(minute), "Minute must be between 0 and 59.");
            }

            Hour = hour;
            Minute = minute;
            MinuteOfDay = hour * GameTimestamp.MinutesPerHour + minute;
        }

        public int Hour { get; }

        public int Minute { get; }

        public int MinuteOfDay { get; }

        public TimeOfDay AddMinutes(int minutes)
        {
            int wrapped = ((MinuteOfDay + minutes) % GameTimestamp.MinutesPerDay + GameTimestamp.MinutesPerDay) % GameTimestamp.MinutesPerDay;
            return FromMinuteOfDay(wrapped);
        }

        public static TimeOfDay FromMinuteOfDay(int minuteOfDay)
        {
            if (minuteOfDay < 0 || minuteOfDay >= GameTimestamp.MinutesPerDay)
            {
                throw new ArgumentOutOfRangeException(nameof(minuteOfDay), "Minute of day must be between 0 and 1439.");
            }

            return new TimeOfDay(minuteOfDay / GameTimestamp.MinutesPerHour, minuteOfDay % GameTimestamp.MinutesPerHour);
        }

        public static TimeOfDay Parse(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Time of day is required.", nameof(value));
            }

            string[] parts = value.Split(':');
            if (parts.Length != 2 ||
                !int.TryParse(parts[0], NumberStyles.None, CultureInfo.InvariantCulture, out int hour) ||
                !int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out int minute))
            {
                throw new FormatException("Time of day must use HH:mm format.");
            }

            return new TimeOfDay(hour, minute);
        }

        public bool Equals(TimeOfDay other)
        {
            return MinuteOfDay == other.MinuteOfDay;
        }

        public override bool Equals(object? obj)
        {
            return obj is TimeOfDay other && Equals(other);
        }

        public override int GetHashCode()
        {
            return MinuteOfDay;
        }

        public override string ToString()
        {
            return Hour.ToString("00") + ":" + Minute.ToString("00");
        }
    }
}
