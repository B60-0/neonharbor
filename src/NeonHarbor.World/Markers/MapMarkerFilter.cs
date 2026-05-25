using System.Collections.Generic;
using System.Linq;

namespace NeonHarbor.World.Markers;

public sealed record MapMarkerFilter
{
    public IReadOnlySet<MapMarkerKind>? Kinds { get; init; }
    public IReadOnlySet<string>? DistrictIds { get; init; }
    public IReadOnlySet<string>? UnlockedDistrictIds { get; init; }
    public bool IncludeInactive { get; init; }
    public bool IncludeUndiscovered { get; init; }

    public bool Allows(MapMarker marker)
    {
        if (!IncludeInactive && !marker.IsActive)
        {
            return false;
        }

        if (!IncludeUndiscovered && !marker.IsDiscovered)
        {
            return false;
        }

        if (Kinds is not null && !Kinds.Contains(marker.Kind))
        {
            return false;
        }

        if (DistrictIds is not null && !DistrictIds.Contains(marker.DistrictId))
        {
            return false;
        }

        if (marker.RequiresUnlockedDistrict && UnlockedDistrictIds is not null && !UnlockedDistrictIds.Contains(marker.DistrictId))
        {
            return false;
        }

        return true;
    }
}
