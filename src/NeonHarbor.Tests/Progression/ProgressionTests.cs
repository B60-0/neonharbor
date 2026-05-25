using NeonHarbor.Gameplay.Progression;

namespace NeonHarbor.Tests.Progression;

internal static class ProgressionTests
{
    public static void XpGainUsesSourceAmount()
    {
        RankProgressionService service = CreateService();
        ProgressionState state = service.CreateNewState();

        ProgressionAwardResult result = service.AwardXp(state, "xp.direct_sale", eventCount: 3);

        TestAssert.Equal(75, result.XpAwarded, "Direct sale source should award XP per event.");
        TestAssert.Equal(75, state.TotalXp, "State should accumulate awarded XP.");
        TestAssert.False(result.RankChanged, "Three starter sales should not cross the next rank threshold.");
    }

    public static void TierProgressionGrantsUnlocks()
    {
        RankProgressionService service = CreateService();
        ProgressionState state = service.CreateNewState();

        ProgressionAwardResult result = service.AwardXp(state, "xp.direct_sale", eventCount: 4);

        TestAssert.True(result.RankChanged, "Crossing a rank threshold should report a rank change.");
        TestAssert.Equal("rank.drifter.2", result.CurrentRank.RankId, "Player should reach Drifter II.");
        TestAssert.Equal(2, result.CurrentRank.Tier, "Player should be in tier 2.");
        TestAssert.True(service.IsUnlockAvailable(state, "unlock.package.pouch"), "Tier unlock should be granted.");
    }

    public static void UnlockAvailabilityReconcilesStartingAndFutureUnlocks()
    {
        RankProgressionService service = CreateService();
        ProgressionState state = service.CreateNewState();

        TestAssert.True(service.IsUnlockAvailable(state, "unlock.system.direct_sales"), "Starting rank unlocks should be available.");
        TestAssert.False(service.IsUnlockAvailable(state, "unlock.district.lantern_row"), "Future rank unlocks should stay locked.");

        service.AwardRawXp(state, 200, "debug.progression_test");

        TestAssert.True(service.IsUnlockAvailable(state, "unlock.district.lantern_row"), "Crossed rank unlock should become available.");
    }

    public static void BudgetScalingCapsAtTen()
    {
        RankProgressionService service = CreateService();
        ProgressionState state = new(totalXp: 10_000, unlockIds: null, achievementIds: null, completedStoryMilestoneIds: null);

        double multiplier = service.GetCustomerBudgetMultiplier(state);

        TestAssert.Equal(10d, multiplier, "Customer budget multiplier should cap at 10x.");
    }

    public static void RepeatableEndgameRankAdvancesByRepeatXp()
    {
        RankProgressionService service = CreateService();
        ProgressionState state = new(totalXp: 1_200, unlockIds: null, achievementIds: null, completedStoryMilestoneIds: null);

        RankStatus status = service.GetRankStatus(state);

        TestAssert.True(status.IsRepeatableEndgame, "Harbor King should be repeatable.");
        TestAssert.Equal("rank.harbor_king", status.RankId, "Player should be in Harbor King.");
        TestAssert.Equal(2, status.RepeatLevel, "Repeat level should advance once after one repeat XP interval.");
        TestAssert.Equal(1_400, status.NextRankXp.GetValueOrDefault(), "Next repeat threshold should advance deterministically.");
    }

    public static void AchievementHooksFireOnceForNetWorthAndStoryMilestones()
    {
        RecordingAchievementSink sink = new();
        RankProgressionService service = CreateService(sink);
        ProgressionState state = service.CreateNewState();

        IReadOnlyList<string> netWorthAchievements = service.RecordNetWorth(state, 1_500);
        IReadOnlyList<string> duplicateNetWorthAchievements = service.RecordNetWorth(state, 1_500);
        IReadOnlyList<string> storyAchievements = service.CompleteStoryMilestone(state, "story.first_sale");

        TestAssert.Equal(1, netWorthAchievements.Count, "Net worth milestone should unlock once.");
        TestAssert.Equal(0, duplicateNetWorthAchievements.Count, "Repeated net worth checks should not duplicate achievements.");
        TestAssert.Equal("achievement.net_worth.1000", netWorthAchievements[0], "Net worth achievement ID should be stable.");
        TestAssert.Equal("achievement.story.first_sale", storyAchievements[0], "Story achievement ID should be stable.");
        TestAssert.Equal(2, sink.Events.Count, "Achievement sink should receive one event per new achievement.");
        TestAssert.True(service.IsUnlockAvailable(state, "unlock.profile.badge.first_thousand"), "Net worth milestone unlock should be granted.");
        TestAssert.True(service.IsUnlockAvailable(state, "unlock.story.note.first_sale"), "Story milestone unlock should be granted.");
    }

    private static RankProgressionService CreateService(IProgressionAchievementSink? sink = null)
    {
        return new RankProgressionService(CreateRegistry(), sink);
    }

    private static RankProgressionRegistry CreateRegistry()
    {
        return new RankProgressionRegistry(
            new[]
            {
                new RankTierDefinition(
                    "rank.drifter.1",
                    "Drifter I",
                    "rank_drifter",
                    "Drifter",
                    tier: 1,
                    minXp: 0,
                    customerBudgetMultiplier: 1d,
                    unlockIds: new[] { "unlock.system.direct_sales" }),
                new RankTierDefinition(
                    "rank.drifter.2",
                    "Drifter II",
                    "rank_drifter",
                    "Drifter",
                    tier: 2,
                    minXp: 100,
                    customerBudgetMultiplier: 1.2d,
                    unlockIds: new[] { "unlock.package.pouch" }),
                new RankTierDefinition(
                    "rank.runner.1",
                    "Runner I",
                    "rank_runner",
                    "Runner",
                    tier: 1,
                    minXp: 200,
                    customerBudgetMultiplier: 1.5d,
                    unlockIds: new[] { "unlock.district.lantern_row" }),
                new RankTierDefinition(
                    "rank.harbor_king",
                    "Harbor King",
                    "rank_harbor_king",
                    "Harbor King",
                    tier: 1,
                    minXp: 1000,
                    customerBudgetMultiplier: 10d,
                    unlockIds: new[] { "unlock.prestige.harbor_king" },
                    isRepeatableEndgame: true,
                    repeatXp: 200)
            },
            new[]
            {
                new XpSourceDefinition("xp.direct_sale", "Direct Sale", 25, "sales")
            },
            new[]
            {
                new ProgressionMilestoneDefinition(
                    "milestone.net_worth.1000",
                    "First Thousand",
                    "achievement.net_worth.1000",
                    netWorthRequired: 1000,
                    storyMilestoneId: null,
                    unlockIds: new[] { "unlock.profile.badge.first_thousand" })
            },
            new[]
            {
                new ProgressionMilestoneDefinition(
                    "milestone.story.first_sale",
                    "First Sale",
                    "achievement.story.first_sale",
                    netWorthRequired: null,
                    storyMilestoneId: "story.first_sale",
                    unlockIds: new[] { "unlock.story.note.first_sale" })
            });
    }

    private sealed class RecordingAchievementSink : IProgressionAchievementSink
    {
        public List<ProgressionAchievementEvent> Events { get; } = new();

        public void AchievementUnlocked(ProgressionAchievementEvent achievementEvent)
        {
            Events.Add(achievementEvent);
        }
    }
}
