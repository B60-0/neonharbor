namespace NeonHarbor.Core.Save;

public sealed class WorldClockSnapshot
{
    public int SchemaVersion { get; init; } = 1;

    public int Day { get; init; } = 1;

    public int MinuteOfDay { get; init; }

    public int CalendarSeed { get; init; }
}
