using NeonHarbor.Core.Contracts;

namespace NeonHarbor.Gameplay.Quests;

public sealed class QuestProgressService
{
    private readonly QuestCatalog catalog;
    private readonly QuestProgressState state;

    public QuestProgressService(QuestCatalog catalog, QuestProgressState? state = null)
    {
        this.catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
        this.state = state ?? new QuestProgressState();
    }

    public QuestProgressState State => state;

    public QuestRuntimeState StartQuest(string questId)
    {
        QuestDefinition quest = catalog.GetRequired(questId);
        QuestRuntimeState runtime = state.GetOrCreate(quest.Id);
        runtime.IsStarted = true;
        runtime.IsCompleted = runtime.CurrentStepIndex >= quest.Steps.Count;
        return runtime;
    }

    public QuestStepDefinition? GetCurrentStep(string questId)
    {
        if (!catalog.TryGet(questId, out QuestDefinition? quest))
        {
            return null;
        }

        QuestDefinition questDefinition = quest ?? throw new InvalidOperationException($"Quest '{questId}' resolved to null.");
        if (!state.TryGet(questId, out QuestRuntimeState? runtime) || runtime is null ||
            !runtime.IsStarted ||
            runtime.IsCompleted ||
            runtime.CurrentStepIndex < 0 ||
            runtime.CurrentStepIndex >= questDefinition.Steps.Count)
        {
            return null;
        }

        return questDefinition.Steps[runtime.CurrentStepIndex];
    }

    public string GetBlockedHint(string questId)
    {
        return GetCurrentStep(questId)?.BlockedHint ?? string.Empty;
    }

    public QuestSignalResult RecordSignal(
        string signalId,
        IQuestRewardSink? rewardSink = null,
        int count = 1)
    {
        string stableSignalId = new StableId(signalId).Value;
        if (count <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(count), "Signal count must be positive.");
        }

        foreach (QuestRuntimeState runtime in state.Quests.Values)
        {
            if (!runtime.IsStarted || runtime.IsCompleted)
            {
                continue;
            }

            QuestDefinition quest = catalog.GetRequired(runtime.QuestId);
            QuestStepDefinition step = quest.Steps[runtime.CurrentStepIndex];
            if (!string.Equals(step.CompletionSignalId, stableSignalId, StringComparison.Ordinal))
            {
                return QuestSignalResult.Blocked(runtime.QuestId, step, stableSignalId);
            }

            int nextCount = runtime.SignalCounts.TryGetValue(stableSignalId, out int current)
                ? current + count
                : count;
            runtime.SignalCounts[stableSignalId] = nextCount;

            if (nextCount < step.RequiredCount)
            {
                return QuestSignalResult.Progressed(runtime.QuestId, step, nextCount, step.RequiredCount);
            }

            return CompleteCurrentStep(quest, runtime, step, rewardSink, stableSignalId);
        }

        return QuestSignalResult.Ignored(stableSignalId);
    }

    private static QuestSignalResult CompleteCurrentStep(
        QuestDefinition quest,
        QuestRuntimeState runtime,
        QuestStepDefinition step,
        IQuestRewardSink? rewardSink,
        string signalId)
    {
        var grantedRewards = new List<string>();
        foreach (QuestRewardDefinition reward in step.Rewards)
        {
            if (runtime.GrantedRewardIds.Contains(reward.Id))
            {
                continue;
            }

            if (rewardSink is not null && !rewardSink.Grant(reward, out string? failureReason))
            {
                return QuestSignalResult.RewardFailed(runtime.QuestId, step, signalId, reward.Id, failureReason ?? "reward_failed");
            }

            runtime.GrantedRewardIds.Add(reward.Id);
            grantedRewards.Add(reward.Id);
        }

        runtime.CompletedStepIds.Add(step.Id);
        runtime.CurrentStepIndex++;
        runtime.IsCompleted = runtime.CurrentStepIndex >= quest.Steps.Count;

        QuestStepDefinition? nextStep = runtime.IsCompleted ? null : quest.Steps[runtime.CurrentStepIndex];
        return QuestSignalResult.Completed(runtime.QuestId, step, nextStep, signalId, runtime.IsCompleted, grantedRewards);
    }
}

public sealed class QuestSignalResult
{
    private QuestSignalResult(
        bool accepted,
        bool completedStep,
        bool completedQuest,
        string signalId,
        string questId = "",
        QuestStepDefinition? step = null,
        QuestStepDefinition? nextStep = null,
        int progress = 0,
        int required = 0,
        string reason = "",
        string blockedHint = "",
        IReadOnlyList<string>? grantedRewardIds = null)
    {
        Accepted = accepted;
        CompletedStep = completedStep;
        CompletedQuest = completedQuest;
        SignalId = signalId;
        QuestId = questId;
        Step = step;
        NextStep = nextStep;
        Progress = progress;
        Required = required;
        Reason = reason;
        BlockedHint = blockedHint;
        GrantedRewardIds = grantedRewardIds ?? Array.Empty<string>();
    }

    public bool Accepted { get; }

    public bool CompletedStep { get; }

    public bool CompletedQuest { get; }

    public string SignalId { get; }

    public string QuestId { get; }

    public QuestStepDefinition? Step { get; }

    public QuestStepDefinition? NextStep { get; }

    public int Progress { get; }

    public int Required { get; }

    public string Reason { get; }

    public string BlockedHint { get; }

    public IReadOnlyList<string> GrantedRewardIds { get; }

    public static QuestSignalResult Progressed(string questId, QuestStepDefinition step, int progress, int required)
    {
        return new QuestSignalResult(true, false, false, step.CompletionSignalId, questId, step, progress: progress, required: required);
    }

    public static QuestSignalResult Completed(
        string questId,
        QuestStepDefinition step,
        QuestStepDefinition? nextStep,
        string signalId,
        bool completedQuest,
        IReadOnlyList<string> grantedRewardIds)
    {
        return new QuestSignalResult(true, true, completedQuest, signalId, questId, step, nextStep, grantedRewardIds: grantedRewardIds);
    }

    public static QuestSignalResult Blocked(string questId, QuestStepDefinition step, string signalId)
    {
        return new QuestSignalResult(false, false, false, signalId, questId, step, reason: "quest.step_blocked", blockedHint: step.BlockedHint);
    }

    public static QuestSignalResult RewardFailed(string questId, QuestStepDefinition step, string signalId, string rewardId, string reason)
    {
        return new QuestSignalResult(false, false, false, signalId, questId, step, reason: reason, blockedHint: $"Reward '{rewardId}' could not be granted.");
    }

    public static QuestSignalResult Ignored(string signalId)
    {
        return new QuestSignalResult(false, false, false, signalId, reason: "quest.no_active_step");
    }
}
