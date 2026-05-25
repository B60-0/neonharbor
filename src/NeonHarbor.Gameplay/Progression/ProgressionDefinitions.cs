using System;
using System.Collections.Generic;
using System.Linq;

namespace NeonHarbor.Gameplay.Progression
{
    public static class ProgressionRecordTypes
    {
        public const string RankTier = "rankTier";
        public const string XpSource = "xpSource";
        public const string NetWorthMilestone = "netWorthMilestone";
        public const string StoryMilestone = "storyMilestone";
    }

    public sealed class RankTierDefinition
    {
        public RankTierDefinition(
            string id,
            string displayName,
            string bandId,
            string bandName,
            int tier,
            int minXp,
            double customerBudgetMultiplier,
            IEnumerable<string> unlockIds,
            bool isRepeatableEndgame = false,
            int repeatXp = 0)
        {
            ProgressionIds.RequireStableId(id, "id");
            ProgressionIds.RequireStableId(bandId, "bandId");

            if (string.IsNullOrWhiteSpace(displayName))
            {
                throw new ArgumentException("Display name is required.", "displayName");
            }

            if (string.IsNullOrWhiteSpace(bandName))
            {
                throw new ArgumentException("Band name is required.", "bandName");
            }

            if (tier < 1)
            {
                throw new ArgumentOutOfRangeException("tier", "Tier must be at least 1.");
            }

            if (minXp < 0)
            {
                throw new ArgumentOutOfRangeException("minXp", "Rank XP thresholds must not be negative.");
            }

            if (customerBudgetMultiplier < 1d || customerBudgetMultiplier > RankProgressionService.MaxCustomerBudgetMultiplier)
            {
                throw new ArgumentOutOfRangeException("customerBudgetMultiplier", "Customer budget multiplier must be between 1x and 10x.");
            }

            if (isRepeatableEndgame && repeatXp <= 0)
            {
                throw new ArgumentOutOfRangeException("repeatXp", "Repeatable endgame ranks require a positive repeat XP amount.");
            }

            Id = id;
            DisplayName = displayName;
            BandId = bandId;
            BandName = bandName;
            Tier = tier;
            MinXp = minXp;
            CustomerBudgetMultiplier = customerBudgetMultiplier;
            UnlockIds = ProgressionIds.CleanStableIds(unlockIds, "unlockIds");
            IsRepeatableEndgame = isRepeatableEndgame;
            RepeatXp = repeatXp;
        }

        public string Id { get; }

        public string DisplayName { get; }

        public string BandId { get; }

        public string BandName { get; }

        public int Tier { get; }

        public int MinXp { get; }

        public double CustomerBudgetMultiplier { get; }

        public IReadOnlyList<string> UnlockIds { get; }

        public bool IsRepeatableEndgame { get; }

        public int RepeatXp { get; }
    }

    public sealed class XpSourceDefinition
    {
        public XpSourceDefinition(string id, string displayName, int xpAmount, string category)
        {
            ProgressionIds.RequireStableId(id, "id");

            if (string.IsNullOrWhiteSpace(displayName))
            {
                throw new ArgumentException("Display name is required.", "displayName");
            }

            if (xpAmount <= 0)
            {
                throw new ArgumentOutOfRangeException("xpAmount", "XP source amounts must be positive.");
            }

            Id = id;
            DisplayName = displayName;
            XpAmount = xpAmount;
            Category = string.IsNullOrWhiteSpace(category) ? "general" : category;
        }

        public string Id { get; }

        public string DisplayName { get; }

        public int XpAmount { get; }

        public string Category { get; }
    }

    public sealed class ProgressionMilestoneDefinition
    {
        public ProgressionMilestoneDefinition(
            string id,
            string displayName,
            string achievementId,
            int? netWorthRequired,
            string? storyMilestoneId,
            IEnumerable<string> unlockIds)
        {
            ProgressionIds.RequireStableId(id, "id");
            ProgressionIds.RequireStableId(achievementId, "achievementId");

            if (netWorthRequired is < 0)
            {
                throw new ArgumentOutOfRangeException("netWorthRequired", "Net worth milestones must not be negative.");
            }

            if (!string.IsNullOrWhiteSpace(storyMilestoneId))
            {
                ProgressionIds.RequireStableId(storyMilestoneId, "storyMilestoneId");
            }

            Id = id;
            DisplayName = string.IsNullOrWhiteSpace(displayName) ? id : displayName;
            AchievementId = achievementId;
            NetWorthRequired = netWorthRequired;
            StoryMilestoneId = storyMilestoneId;
            UnlockIds = ProgressionIds.CleanStableIds(unlockIds, "unlockIds");
        }

        public string Id { get; }

        public string DisplayName { get; }

        public string AchievementId { get; }

        public int? NetWorthRequired { get; }

        public string? StoryMilestoneId { get; }

        public IReadOnlyList<string> UnlockIds { get; }
    }

    internal static class ProgressionIds
    {
        public static void RequireStableId(string value, string parameterName)
        {
            if (!NeonHarbor.Core.Contracts.StableId.IsValid(value))
            {
                throw new ArgumentException("Invalid stable ID '" + value + "'.", parameterName);
            }
        }

        public static IReadOnlyList<string> CleanStableIds(IEnumerable<string>? ids, string parameterName)
        {
            if (ids == null)
            {
                return Array.Empty<string>();
            }

            var cleaned = new List<string>();
            foreach (string id in ids.Where(id => !string.IsNullOrWhiteSpace(id)).Distinct(StringComparer.Ordinal))
            {
                RequireStableId(id, parameterName);
                cleaned.Add(id);
            }

            return cleaned;
        }
    }
}
