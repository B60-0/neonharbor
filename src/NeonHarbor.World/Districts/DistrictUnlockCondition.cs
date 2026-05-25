using System;
using System.Collections.Generic;

namespace NeonHarbor.World.Districts;

public sealed record DistrictUnlockCondition
{
    private static readonly IReadOnlyList<string> RankBandOrder = new[]
    {
        "Drifter",
        "Runner",
        "Mixer",
        "Fixer",
        "Operator",
        "Captain",
        "Architect",
        "Mogul",
        "Baron",
        "Harbor King"
    };

    public bool AlwaysUnlocked { get; init; }
    public string? RequiredRankBand { get; init; }
    public int RequiredRankTier { get; init; }
    public IReadOnlyList<string> RequiredContactIds { get; init; } = Array.Empty<string>();
    public IReadOnlyList<string> RequiredStoryFlagIds { get; init; } = Array.Empty<string>();

    public bool IsSatisfiedBy(DistrictProgressionState progression)
    {
        if (AlwaysUnlocked)
        {
            return true;
        }

        if (!string.IsNullOrWhiteSpace(RequiredRankBand))
        {
            var requiredRankIndex = RankIndex(RequiredRankBand);
            var currentRankIndex = RankIndex(progression.RankBand);

            if (requiredRankIndex < 0 || currentRankIndex < 0)
            {
                if (!string.Equals(RequiredRankBand, progression.RankBand, StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }
            }

            if (currentRankIndex < requiredRankIndex)
            {
                return false;
            }

            if (currentRankIndex == requiredRankIndex && progression.RankTier < RequiredRankTier)
            {
                return false;
            }
        }

        foreach (var contactId in RequiredContactIds)
        {
            if (!progression.ContactIds.Contains(contactId))
            {
                return false;
            }
        }

        foreach (var storyFlagId in RequiredStoryFlagIds)
        {
            if (!progression.StoryFlagIds.Contains(storyFlagId))
            {
                return false;
            }
        }

        return true;
    }

    private static int RankIndex(string rankBand)
    {
        for (var index = 0; index < RankBandOrder.Count; index++)
        {
            if (string.Equals(RankBandOrder[index], rankBand, StringComparison.OrdinalIgnoreCase))
            {
                return index;
            }
        }

        return -1;
    }
}
