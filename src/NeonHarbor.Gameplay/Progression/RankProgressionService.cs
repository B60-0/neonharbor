using System;
using System.Collections.Generic;

namespace NeonHarbor.Gameplay.Progression
{
    public interface IProgressionAchievementSink
    {
        void AchievementUnlocked(ProgressionAchievementEvent achievementEvent);
    }

    public sealed class ProgressionAchievementEvent
    {
        public ProgressionAchievementEvent(string achievementId, string triggerId, string triggerKind)
        {
            ProgressionIds.RequireStableId(achievementId, "achievementId");
            ProgressionIds.RequireStableId(triggerId, "triggerId");

            AchievementId = achievementId;
            TriggerId = triggerId;
            TriggerKind = string.IsNullOrWhiteSpace(triggerKind) ? "progression" : triggerKind;
        }

        public string AchievementId { get; }

        public string TriggerId { get; }

        public string TriggerKind { get; }
    }

    public sealed class RankStatus
    {
        public RankStatus(
            string rankId,
            string displayName,
            string bandId,
            string bandName,
            int tier,
            int totalXp,
            int minXp,
            int? nextRankXp,
            bool isRepeatableEndgame,
            int repeatLevel)
        {
            RankId = rankId;
            DisplayName = displayName;
            BandId = bandId;
            BandName = bandName;
            Tier = tier;
            TotalXp = totalXp;
            MinXp = minXp;
            NextRankXp = nextRankXp;
            IsRepeatableEndgame = isRepeatableEndgame;
            RepeatLevel = repeatLevel;
        }

        public string RankId { get; }

        public string DisplayName { get; }

        public string BandId { get; }

        public string BandName { get; }

        public int Tier { get; }

        public int TotalXp { get; }

        public int MinXp { get; }

        public int? NextRankXp { get; }

        public bool IsRepeatableEndgame { get; }

        public int RepeatLevel { get; }

        public int XpIntoRank => Math.Max(0, TotalXp - MinXp);

        public int? XpUntilNextRank => NextRankXp.HasValue ? Math.Max(0, NextRankXp.Value - TotalXp) : null;
    }

    public sealed class ProgressionAwardResult
    {
        public ProgressionAwardResult(
            int xpAwarded,
            RankStatus previousRank,
            RankStatus currentRank,
            IReadOnlyList<string> newlyGrantedUnlockIds,
            IReadOnlyList<string> newlyCompletedAchievementIds)
        {
            XpAwarded = xpAwarded;
            PreviousRank = previousRank;
            CurrentRank = currentRank;
            NewlyGrantedUnlockIds = newlyGrantedUnlockIds;
            NewlyCompletedAchievementIds = newlyCompletedAchievementIds;
        }

        public int XpAwarded { get; }

        public RankStatus PreviousRank { get; }

        public RankStatus CurrentRank { get; }

        public IReadOnlyList<string> NewlyGrantedUnlockIds { get; }

        public IReadOnlyList<string> NewlyCompletedAchievementIds { get; }

        public bool RankChanged => PreviousRank.RankId != CurrentRank.RankId
            || PreviousRank.RepeatLevel != CurrentRank.RepeatLevel;
    }

    public sealed class RankProgressionService
    {
        public const double MaxCustomerBudgetMultiplier = 10d;

        private readonly RankProgressionRegistry _registry;
        private readonly IProgressionAchievementSink? _achievementSink;

        public RankProgressionService(RankProgressionRegistry registry, IProgressionAchievementSink? achievementSink = null)
        {
            _registry = registry ?? throw new ArgumentNullException("registry");
            _achievementSink = achievementSink;
        }

        public ProgressionState CreateNewState()
        {
            var state = new ProgressionState();
            ReconcileRankUnlocks(state);
            return state;
        }

        public ProgressionAwardResult AwardXp(ProgressionState state, string xpSourceId, int eventCount = 1)
        {
            if (state == null)
            {
                throw new ArgumentNullException("state");
            }

            if (eventCount <= 0)
            {
                throw new ArgumentOutOfRangeException("eventCount", "Event count must be positive.");
            }

            XpSourceDefinition source = _registry.GetXpSource(xpSourceId);
            return AwardRawXp(state, CheckedMultiply(source.XpAmount, eventCount), source.Id);
        }

        public ProgressionAwardResult AwardRawXp(ProgressionState state, int amount, string sourceId)
        {
            if (state == null)
            {
                throw new ArgumentNullException("state");
            }

            if (amount <= 0)
            {
                throw new ArgumentOutOfRangeException("amount", "XP award amount must be positive.");
            }

            ProgressionIds.RequireStableId(sourceId, "sourceId");

            RankStatus previousRank = GetRankStatus(state);
            state.TotalXp = CheckedAdd(state.TotalXp, amount);
            IReadOnlyList<string> unlocks = ReconcileRankUnlocks(state);
            RankStatus currentRank = GetRankStatus(state);

            return new ProgressionAwardResult(amount, previousRank, currentRank, unlocks, Array.Empty<string>());
        }

        public RankStatus GetRankStatus(ProgressionState state)
        {
            if (state == null)
            {
                throw new ArgumentNullException("state");
            }

            RankTierDefinition definition = _registry.Ranks[0];
            RankTierDefinition? nextRank = null;

            for (int i = 0; i < _registry.Ranks.Count; i++)
            {
                RankTierDefinition candidate = _registry.Ranks[i];
                if (candidate.MinXp <= state.TotalXp)
                {
                    definition = candidate;
                    continue;
                }

                nextRank = candidate;
                break;
            }

            int repeatLevel = 0;
            int? nextRankXp = nextRank?.MinXp;
            int minXp = definition.MinXp;

            if (definition.IsRepeatableEndgame)
            {
                repeatLevel = 1 + ((state.TotalXp - definition.MinXp) / definition.RepeatXp);
                minXp = definition.MinXp + ((repeatLevel - 1) * definition.RepeatXp);
                nextRankXp = minXp + definition.RepeatXp;
            }

            return new RankStatus(
                definition.Id,
                definition.DisplayName,
                definition.BandId,
                definition.BandName,
                definition.Tier,
                state.TotalXp,
                minXp,
                nextRankXp,
                definition.IsRepeatableEndgame,
                repeatLevel);
        }

        public bool IsUnlockAvailable(ProgressionState state, string unlockId)
        {
            if (state == null)
            {
                throw new ArgumentNullException("state");
            }

            ProgressionIds.RequireStableId(unlockId, "unlockId");
            return state.UnlockIds.Contains(unlockId);
        }

        public double GetCustomerBudgetMultiplier(ProgressionState state)
        {
            if (state == null)
            {
                throw new ArgumentNullException("state");
            }

            RankTierDefinition definition = GetCurrentRankDefinition(state.TotalXp);
            return Math.Min(MaxCustomerBudgetMultiplier, definition.CustomerBudgetMultiplier);
        }

        public IReadOnlyList<string> ReconcileRankUnlocks(ProgressionState state)
        {
            if (state == null)
            {
                throw new ArgumentNullException("state");
            }

            var granted = new List<string>();
            foreach (RankTierDefinition rank in _registry.Ranks)
            {
                if (rank.MinXp > state.TotalXp)
                {
                    break;
                }

                AddUnlocks(state, rank.UnlockIds, granted);
            }

            return granted;
        }

        public IReadOnlyList<string> RecordNetWorth(ProgressionState state, int netWorth)
        {
            if (state == null)
            {
                throw new ArgumentNullException("state");
            }

            if (netWorth < 0)
            {
                throw new ArgumentOutOfRangeException("netWorth", "Net worth must not be negative.");
            }

            var achievements = new List<string>();
            foreach (ProgressionMilestoneDefinition milestone in _registry.NetWorthMilestones)
            {
                if (milestone.NetWorthRequired.HasValue && netWorth >= milestone.NetWorthRequired.Value)
                {
                    CompleteAchievement(state, milestone, "net_worth", achievements);
                }
            }

            return achievements;
        }

        public IReadOnlyList<string> CompleteStoryMilestone(ProgressionState state, string storyMilestoneId)
        {
            if (state == null)
            {
                throw new ArgumentNullException("state");
            }

            ProgressionIds.RequireStableId(storyMilestoneId, "storyMilestoneId");
            state.CompletedStoryMilestoneIds.Add(storyMilestoneId);

            var achievements = new List<string>();
            ProgressionMilestoneDefinition? milestone = _registry.GetStoryMilestone(storyMilestoneId);
            if (milestone != null)
            {
                CompleteAchievement(state, milestone, storyMilestoneId, achievements);
            }

            return achievements;
        }

        private RankTierDefinition GetCurrentRankDefinition(int totalXp)
        {
            RankTierDefinition definition = _registry.Ranks[0];
            foreach (RankTierDefinition candidate in _registry.Ranks)
            {
                if (candidate.MinXp > totalXp)
                {
                    break;
                }

                definition = candidate;
            }

            return definition;
        }

        private void CompleteAchievement(
            ProgressionState state,
            ProgressionMilestoneDefinition milestone,
            string triggerId,
            List<string> achievements)
        {
            if (!state.AchievementIds.Add(milestone.AchievementId))
            {
                return;
            }

            achievements.Add(milestone.AchievementId);
            AddUnlocks(state, milestone.UnlockIds, new List<string>());
            _achievementSink?.AchievementUnlocked(new ProgressionAchievementEvent(milestone.AchievementId, triggerId, milestone.Id));
        }

        private static void AddUnlocks(ProgressionState state, IEnumerable<string> unlockIds, List<string> granted)
        {
            foreach (string unlockId in unlockIds)
            {
                if (state.UnlockIds.Add(unlockId))
                {
                    granted.Add(unlockId);
                }
            }
        }

        private static int CheckedAdd(int current, int amount)
        {
            long total = (long)current + amount;
            if (total > int.MaxValue)
            {
                throw new OverflowException("XP exceeds Int32.MaxValue.");
            }

            return (int)total;
        }

        private static int CheckedMultiply(int amount, int count)
        {
            long total = (long)amount * count;
            if (total > int.MaxValue)
            {
                throw new OverflowException("XP award exceeds Int32.MaxValue.");
            }

            return (int)total;
        }
    }
}
