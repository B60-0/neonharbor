using System;
using System.Collections.Generic;

namespace NeonHarbor.World.Districts;

public sealed record WorldSaveSnapshot
{
    public int Version { get; init; } = 1;
    public IReadOnlyList<DistrictRuntimeState> Districts { get; init; } = Array.Empty<DistrictRuntimeState>();
}
