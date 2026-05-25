using NeonHarbor.Core.Contracts;

namespace NeonHarbor.World.Rivals;

public sealed class RivalSpawnAnchor
{
    public RivalSpawnAnchor(
        string anchorId,
        string districtId,
        string[] supportedEventKinds,
        float x,
        float y,
        float z)
    {
        AnchorId = new StableId(anchorId).ToString();
        DistrictId = new StableId(districtId).ToString();
        SupportedEventKinds = supportedEventKinds ?? [];
        X = x;
        Y = y;
        Z = z;
    }

    public string AnchorId { get; }

    public string DistrictId { get; }

    public IReadOnlyList<string> SupportedEventKinds { get; }

    public float X { get; }

    public float Y { get; }

    public float Z { get; }

    public bool Supports(string eventKind)
    {
        return SupportedEventKinds.Any(kind => string.Equals(kind, eventKind, StringComparison.OrdinalIgnoreCase));
    }
}
