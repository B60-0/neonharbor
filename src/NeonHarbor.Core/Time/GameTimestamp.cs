using System;

namespace NeonHarbor.Core
{
    public readonly struct GameTimestamp : IComparable<GameTimestamp>, IEquatable<GameTimestamp>
    {
        public const int MinutesPerHour = 60;
        public const int HoursPerDay = 24;
        public const int MinutesPerDay = MinutesPerHour * HoursPerDay;
        public const int DaysPerWeek = 7;
        public const int MinutesPerWeek = MinutesPerDay * DaysPerWeek;

        public GameTimestamp(long totalMinutes)
        {
            if (totalMinutes < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(totalMinutes), "Game time cannot be negative.");
            }

            TotalMinutes = totalMinutes;
        }

        public long TotalMinutes { get; }

        public long TotalDays
        {
            get { return TotalMinutes / MinutesPerDay; }
        }

        public int Day
        {
            get { return (int)TotalDays + 1; }
        }

        public int WeekNumber
        {
            get { return (int)(TotalDays / DaysPerWeek) + 1; }
        }

        public int DayOfWeekIndex
        {
            get { return (int)(TotalDays % DaysPerWeek); }
        }

        public GameDayOfWeek DayOfWeek
        {
            get { return (GameDayOfWeek)DayOfWeekIndex; }
        }

        public int MinuteOfDay
        {
            get { return (int)(TotalMinutes % MinutesPerDay); }
        }

        public int Hour
        {
            get { return MinuteOfDay / MinutesPerHour; }
        }

        public int Minute
        {
            get { return MinuteOfDay % MinutesPerHour; }
        }

        public GameTimestamp AddMinutes(long minutes)
        {
            long next = checked(TotalMinutes + minutes);
            if (next < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(minutes), "Game time cannot move before zero.");
            }

            return new GameTimestamp(next);
        }

        public static GameTimestamp FromParts(int weekNumber, GameDayOfWeek dayOfWeek, int hour, int minute)
        {
            if (weekNumber < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(weekNumber), "Week numbers start at 1.");
            }

            if (hour < 0 || hour >= HoursPerDay)
            {
                throw new ArgumentOutOfRangeException(nameof(hour), "Hour must be between 0 and 23.");
            }

            if (minute < 0 || minute >= MinutesPerHour)
            {
                throw new ArgumentOutOfRangeException(nameof(minute), "Minute must be between 0 and 59.");
            }

            int dayIndex = (int)dayOfWeek;
            if (dayIndex < 0 || dayIndex >= DaysPerWeek)
            {
                throw new ArgumentOutOfRangeException(nameof(dayOfWeek), "Day of week is outside the game calendar.");
            }

            long totalDays = ((long)weekNumber - 1) * DaysPerWeek + dayIndex;
            long totalMinutes = totalDays * MinutesPerDay + hour * MinutesPerHour + minute;
            return new GameTimestamp(totalMinutes);
        }

        public int CompareTo(GameTimestamp other)
        {
            return TotalMinutes.CompareTo(other.TotalMinutes);
        }

        public bool Equals(GameTimestamp other)
        {
            return TotalMinutes == other.TotalMinutes;
        }

        public override bool Equals(object? obj)
        {
            return obj is GameTimestamp other && Equals(other);
        }

        public override int GetHashCode()
        {
            return TotalMinutes.GetHashCode();
        }

        public override string ToString()
        {
            return "W" + WeekNumber + " " + DayOfWeek + " " + Hour.ToString("00") + ":" + Minute.ToString("00");
        }

        public static bool operator <(GameTimestamp left, GameTimestamp right)
        {
            return left.TotalMinutes < right.TotalMinutes;
        }

        public static bool operator <=(GameTimestamp left, GameTimestamp right)
        {
            return left.TotalMinutes <= right.TotalMinutes;
        }

        public static bool operator >(GameTimestamp left, GameTimestamp right)
        {
            return left.TotalMinutes > right.TotalMinutes;
        }

        public static bool operator >=(GameTimestamp left, GameTimestamp right)
        {
            return left.TotalMinutes >= right.TotalMinutes;
        }
    }
}
