using System;
using System.Collections.Generic;

namespace NeonHarbor.World.Markers;

public sealed record MapMarkerDataFile
{
    public int SchemaVersion { get; init; } = 1;
    public IReadOnlyList<MapMarker> Markers { get; init; } = Array.Empty<MapMarker>();
}
