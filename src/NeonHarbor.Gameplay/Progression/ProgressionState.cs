using System;
using System.Collections.Generic;
using NeonHarbor.Core.Save;

namespace NeonHarbor.Gameplay.Progression
{
    public sealed class ProgressionState
    {
        public const int CurrentSchemaVersion = 1;

        public ProgressionState()
            : this(totalXp: 0, unlockIds: null, achievementIds: null, completedStoryMilestoneIds: null)
        {
        }

        public ProgressionState(
            int totalXp,
            IEnumerable<string>? unlockIds,
            IEnumerable<string>? achievementIds,
            IEnumerable<string>? completedStoryMilestoneIds)
        {
            if (totalXp < 0)
            {
                throw new ArgumentOutOfRangeException("totalXp", "Total XP must not be negative.");
            }

            TotalXp = totalXp;
            UnlockIds = new HashSet<string>(ProgressionIds.CleanStableIds(unlockIds, "unlockIds"), StringComparer.Ordinal);
            AchievementIds = new HashSet<string>(ProgressionIds.CleanStableIds(achievementIds, "achievementIds"), StringComparer.Ordinal);
            CompletedStoryMilestoneIds = new HashSet<string>(ProgressionIds.CleanStableIds(completedStoryMilestoneIds, "completedStoryMilestoneIds"), StringComparer.Ordinal);
        }

        public int SchemaVersion { get; private set; } = CurrentSchemaVersion;

        public int TotalXp { get; internal set; }

        public HashSet<string> UnlockIds { get; }

        public HashSet<string> AchievementIds { get; }

        public HashSet<string> CompletedStoryMilestoneIds { get; }

        public static ProgressionState FromRankSaveState(RankSaveState saveState)
        {
            if (saveState == null)
            {
                throw new ArgumentNullException("saveState");
            }

            return new ProgressionState(saveState.Xp, saveState.UnlockIds, null, null);
        }

        public RankSaveState ToRankSaveState(RankStatus rankStatus)
        {
            if (rankStatus == null)
            {
                throw new ArgumentNullException("rankStatus");
            }

            return new RankSaveState
            {
                RankBandId = rankStatus.BandId,
                Tier = rankStatus.Tier,
                Xp = TotalXp,
                UnlockIds = new List<string>(UnlockIds)
            };
        }
    }
}
