namespace NeonHarbor.World.Rivals;

public sealed class RivalWorldEventMarker
{
    public RivalWorldEventMarker(
        string markerId,
        string eventId,
        string eventKind,
        string districtId,
        string anchorId,
        string? targetId,
        float x,
        float y,
        float z)
    {
        MarkerId = markerId;
        EventId = eventId;
        EventKind = eventKind;
        DistrictId = districtId;
        AnchorId = anchorId;
        TargetId = targetId;
        X = x;
        Y = y;
        Z = z;
    }

    public string MarkerId { get; }

    public string EventId { get; }

    public string EventKind { get; }

    public string DistrictId { get; }

    public string AnchorId { get; }

    public string? TargetId { get; }

    public float X { get; }

    public float Y { get; }

    public float Z { get; }
}
