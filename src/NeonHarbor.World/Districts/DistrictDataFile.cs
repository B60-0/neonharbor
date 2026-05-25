using System;
using System.Collections.Generic;

namespace NeonHarbor.World.Districts;

public sealed record DistrictDataFile
{
    public int SchemaVersion { get; init; } = 1;
    public IReadOnlyList<DistrictDefinition> Districts { get; init; } = Array.Empty<DistrictDefinition>();
}
