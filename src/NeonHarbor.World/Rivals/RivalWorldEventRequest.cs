using NeonHarbor.Core.Contracts;

namespace NeonHarbor.World.Rivals;

public sealed class RivalWorldEventRequest
{
    public RivalWorldEventRequest(string eventId, string eventKind, string districtId, string? targetId, int seed)
    {
        EventId = new StableId(eventId).ToString();
        EventKind = eventKind;
        DistrictId = new StableId(districtId).ToString();
        TargetId = string.IsNullOrWhiteSpace(targetId) ? null : new StableId(targetId).ToString();
        Seed = seed;
    }

    public string EventId { get; }

    public string EventKind { get; }

    public string DistrictId { get; }

    public string? TargetId { get; }

    public int Seed { get; }
}
