using System;
using System.Collections.Generic;

namespace NeonHarbor.World.Districts;

public sealed record DistrictProgressionState
{
    public string RankBand { get; init; } = "Drifter";
    public int RankTier { get; init; } = 1;
    public IReadOnlySet<string> ContactIds { get; init; } = new HashSet<string>(StringComparer.Ordinal);
    public IReadOnlySet<string> StoryFlagIds { get; init; } = new HashSet<string>(StringComparer.Ordinal);
    public IReadOnlySet<string> ManuallyUnlockedDistrictIds { get; init; } = new HashSet<string>(StringComparer.Ordinal);
}
