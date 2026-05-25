using System;
using System.Collections.Generic;
using System.Linq;
using NeonHarbor.World.Markers;

namespace NeonHarbor.UI.Map;

public sealed class MapMarkerPresenter
{
    public IReadOnlyList<MapMarkerViewModel> BuildVisibleMarkers(
        MapMarkerManager markerManager,
        MapMarkerFilter filter,
        string? selectedMarkerId = null)
    {
        return markerManager.GetVisibleMarkers(filter)
            .Select(marker => MapMarkerViewModel.FromMarker(
                marker,
                string.Equals(marker.Id, selectedMarkerId, StringComparison.Ordinal)))
            .ToArray();
    }
}
