using NeonHarbor.Core;
using NeonHarbor.Core.Contracts;

namespace NeonHarbor.World.Checkpoints;

public enum CheckpointBarrierMode
{
    OpenWhenInactive,
    SearchWhenActive,
    ClosedWhenActive
}

public sealed class CheckpointActiveWindow
{
    public CheckpointActiveWindow(int startMinuteOfDay, int endMinuteOfDay, int everyNthDay = 1, int dayOffset = 0)
    {
        if (startMinuteOfDay < 0 || startMinuteOfDay >= GameTimestamp.MinutesPerDay)
        {
            throw new ArgumentOutOfRangeException(nameof(startMinuteOfDay));
        }

        if (endMinuteOfDay < 0 || endMinuteOfDay >= GameTimestamp.MinutesPerDay)
        {
            throw new ArgumentOutOfRangeException(nameof(endMinuteOfDay));
        }

        if (everyNthDay <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(everyNthDay));
        }

        if (dayOffset < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(dayOffset));
        }

        StartMinuteOfDay = startMinuteOfDay;
        EndMinuteOfDay = endMinuteOfDay;
        EveryNthDay = everyNthDay;
        DayOffset = dayOffset;
    }

    public int StartMinuteOfDay { get; }

    public int EndMinuteOfDay { get; }

    public int EveryNthDay { get; }

    public int DayOffset { get; }

    public bool Contains(GameTimestamp timestamp)
    {
        if (StartMinuteOfDay == EndMinuteOfDay)
        {
            return MatchesDay(timestamp.Day);
        }

        if (StartMinuteOfDay < EndMinuteOfDay)
        {
            return MatchesDay(timestamp.Day)
                && timestamp.MinuteOfDay >= StartMinuteOfDay
                && timestamp.MinuteOfDay < EndMinuteOfDay;
        }

        if (timestamp.MinuteOfDay >= StartMinuteOfDay)
        {
            return MatchesDay(timestamp.Day);
        }

        return timestamp.MinuteOfDay < EndMinuteOfDay && MatchesDay(timestamp.Day - 1);
    }

    private bool MatchesDay(int day)
    {
        if (day < 1)
        {
            return false;
        }

        return (day - 1 - DayOffset) % EveryNthDay == 0;
    }
}

public sealed class CheckpointDefinition
{
    public CheckpointDefinition(
        string id,
        string displayName,
        IEnumerable<CheckpointActiveWindow> activeWindows,
        CheckpointBarrierMode barrierMode = CheckpointBarrierMode.SearchWhenActive)
    {
        if (!StableId.TryCreate(id, out StableId stableId))
        {
            throw new ArgumentException("Checkpoint ID must be a stable ID.", nameof(id));
        }

        if (string.IsNullOrWhiteSpace(displayName))
        {
            throw new ArgumentException("Display name is required.", nameof(displayName));
        }

        ArgumentNullException.ThrowIfNull(activeWindows);

        Id = stableId.ToString();
        DisplayName = displayName;
        ActiveWindows = activeWindows.ToArray();
        BarrierMode = barrierMode;
    }

    public string Id { get; }

    public string DisplayName { get; }

    public IReadOnlyList<CheckpointActiveWindow> ActiveWindows { get; }

    public CheckpointBarrierMode BarrierMode { get; }

    public bool IsActiveAt(GameTimestamp timestamp)
    {
        return ActiveWindows.Any(window => window.Contains(timestamp));
    }
}

public sealed class CheckpointBarrierState
{
    public CheckpointBarrierState(string checkpointId, bool isActive, bool barrierLowered, bool requiresSearch)
    {
        CheckpointId = checkpointId;
        IsActive = isActive;
        BarrierLowered = barrierLowered;
        RequiresSearch = requiresSearch;
    }

    public string CheckpointId { get; }

    public bool IsActive { get; }

    public bool BarrierLowered { get; }

    public bool RequiresSearch { get; }
}

public sealed class CheckpointBarrierController
{
    public CheckpointBarrierState Evaluate(CheckpointDefinition checkpoint, GameTimestamp timestamp)
    {
        ArgumentNullException.ThrowIfNull(checkpoint);

        bool active = checkpoint.IsActiveAt(timestamp);
        if (!active)
        {
            return new CheckpointBarrierState(checkpoint.Id, false, false, false);
        }

        bool requiresSearch = checkpoint.BarrierMode == CheckpointBarrierMode.SearchWhenActive;
        bool barrierLowered = checkpoint.BarrierMode is CheckpointBarrierMode.SearchWhenActive or CheckpointBarrierMode.ClosedWhenActive;
        return new CheckpointBarrierState(checkpoint.Id, true, barrierLowered, requiresSearch);
    }
}
