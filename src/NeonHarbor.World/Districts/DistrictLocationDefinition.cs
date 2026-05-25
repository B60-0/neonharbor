using System;
using System.Collections.Generic;

namespace NeonHarbor.World.Districts;

public sealed record DistrictLocationDefinition
{
    public required string Id { get; init; }
    public required string DisplayName { get; init; }
    public required MapCoordinate Coordinate { get; init; }
    public float FacingDegrees { get; init; }
    public IReadOnlyList<string> Tags { get; init; } = Array.Empty<string>();
}
