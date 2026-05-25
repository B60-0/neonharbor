using System;
using System.Collections.Generic;
using System.Linq;

namespace NeonHarbor.World.Districts;

public sealed record CheckpointSchedule
{
    public int StartHour { get; init; }
    public int EndHour { get; init; }
    public IReadOnlyList<int> DaysOfWeek { get; init; } = Array.Empty<int>();

    public bool IsActive(int dayOfWeek, int hour)
    {
        if (hour < 0 || hour > 23)
        {
            throw new ArgumentOutOfRangeException(nameof(hour), "Hour must be between 0 and 23.");
        }

        var dayMatches = DaysOfWeek.Count == 0 || DaysOfWeek.Contains(dayOfWeek);
        if (!dayMatches)
        {
            return false;
        }

        if (StartHour == EndHour)
        {
            return true;
        }

        if (StartHour < EndHour)
        {
            return hour >= StartHour && hour < EndHour;
        }

        return hour >= StartHour || hour < EndHour;
    }
}
