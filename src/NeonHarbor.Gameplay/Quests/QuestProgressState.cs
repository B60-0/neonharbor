using NeonHarbor.Core.Save;

namespace NeonHarbor.Gameplay.Quests;

public sealed class QuestProgressState
{
    private readonly Dictionary<string, QuestRuntimeState> quests = new(StringComparer.Ordinal);

    public IReadOnlyDictionary<string, QuestRuntimeState> Quests => quests;

    public QuestRuntimeState GetOrCreate(string questId)
    {
        if (!quests.TryGetValue(questId, out QuestRuntimeState? state))
        {
            state = new QuestRuntimeState(questId);
            quests.Add(questId, state);
        }

        return state;
    }

    public bool TryGet(string questId, out QuestRuntimeState? state)
    {
        return quests.TryGetValue(questId, out state);
    }

    public QuestsSaveState ToSaveState()
    {
        return new QuestsSaveState
        {
            Entries = quests.Values
                .Select(quest => new QuestEntrySaveState
                {
                    QuestId = quest.QuestId,
                    IsStarted = quest.IsStarted,
                    IsCompleted = quest.IsCompleted,
                    CurrentStepIndex = quest.CurrentStepIndex,
                    CompletedStepIds = quest.CompletedStepIds.ToList(),
                    SignalCounts = quest.SignalCounts
                        .Select(pair => new QuestSignalCountSaveState
                        {
                            SignalId = pair.Key,
                            Count = pair.Value
                        })
                        .ToList(),
                    GrantedRewardIds = quest.GrantedRewardIds.ToList()
                })
                .ToList()
        };
    }

    public static QuestProgressState FromSaveState(QuestsSaveState? saveState)
    {
        var progress = new QuestProgressState();
        if (saveState is null)
        {
            return progress;
        }

        foreach (QuestEntrySaveState entry in saveState.Entries)
        {
            if (string.IsNullOrWhiteSpace(entry.QuestId))
            {
                continue;
            }

            QuestRuntimeState quest = progress.GetOrCreate(entry.QuestId);
            quest.IsStarted = entry.IsStarted;
            quest.IsCompleted = entry.IsCompleted;
            quest.CurrentStepIndex = Math.Max(0, entry.CurrentStepIndex);

            foreach (string stepId in entry.CompletedStepIds.Where(id => !string.IsNullOrWhiteSpace(id)))
            {
                quest.CompletedStepIds.Add(stepId);
            }

            foreach (QuestSignalCountSaveState signal in entry.SignalCounts)
            {
                if (!string.IsNullOrWhiteSpace(signal.SignalId) && signal.Count > 0)
                {
                    quest.SignalCounts[signal.SignalId] = signal.Count;
                }
            }

            foreach (string rewardId in entry.GrantedRewardIds.Where(id => !string.IsNullOrWhiteSpace(id)))
            {
                quest.GrantedRewardIds.Add(rewardId);
            }
        }

        return progress;
    }
}

public sealed class QuestRuntimeState
{
    public QuestRuntimeState(string questId)
    {
        QuestId = questId;
    }

    public string QuestId { get; }

    public bool IsStarted { get; set; }

    public bool IsCompleted { get; set; }

    public int CurrentStepIndex { get; set; }

    public HashSet<string> CompletedStepIds { get; } = new(StringComparer.Ordinal);

    public Dictionary<string, int> SignalCounts { get; } = new(StringComparer.Ordinal);

    public HashSet<string> GrantedRewardIds { get; } = new(StringComparer.Ordinal);
}
