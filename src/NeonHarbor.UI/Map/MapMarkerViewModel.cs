using NeonHarbor.World.Districts;
using NeonHarbor.World.Markers;

namespace NeonHarbor.UI.Map;

public sealed record MapMarkerViewModel
{
    public required string Id { get; init; }
    public required string Label { get; init; }
    public required string IconKey { get; init; }
    public required string DistrictId { get; init; }
    public required MapCoordinate Coordinate { get; init; }
    public bool IsSelected { get; init; }
    public bool IsDimmed { get; init; }

    public static MapMarkerViewModel FromMarker(MapMarker marker, bool isSelected = false)
    {
        return new MapMarkerViewModel
        {
            Id = marker.Id,
            Label = marker.DisplayName,
            IconKey = IconKeyFor(marker.Kind),
            DistrictId = marker.DistrictId,
            Coordinate = marker.Coordinate,
            IsSelected = isSelected,
            IsDimmed = !marker.IsActive
        };
    }

    private static string IconKeyFor(MapMarkerKind kind)
    {
        return kind switch
        {
            MapMarkerKind.Objective => "objective",
            MapMarkerKind.DeadDrop => "dead_drop",
            MapMarkerKind.Property => "property",
            MapMarkerKind.Vehicle => "vehicle",
            MapMarkerKind.Vendor => "vendor",
            MapMarkerKind.PoliceCheckpoint => "police_checkpoint",
            _ => "marker"
        };
    }
}
