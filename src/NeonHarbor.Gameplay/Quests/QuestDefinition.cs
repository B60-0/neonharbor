using NeonHarbor.Core.Contracts;

namespace NeonHarbor.Gameplay.Quests;

public sealed class QuestDefinition
{
    public QuestDefinition(
        string id,
        string displayName,
        string storyText,
        IEnumerable<QuestStepDefinition> steps)
    {
        Id = new StableId(id).Value;
        DisplayName = string.IsNullOrWhiteSpace(displayName) ? Id : displayName;
        StoryText = storyText ?? string.Empty;
        Steps = steps?.ToArray() ?? throw new ArgumentNullException(nameof(steps));

        if (Steps.Count == 0)
        {
            throw new ArgumentException("Quest must define at least one step.", nameof(steps));
        }

        var stepIds = new HashSet<string>(StringComparer.Ordinal);
        foreach (QuestStepDefinition step in Steps)
        {
            if (!stepIds.Add(step.Id))
            {
                throw new ArgumentException($"Duplicate step ID '{step.Id}' in quest '{Id}'.", nameof(steps));
            }
        }
    }

    public string Id { get; }

    public string DisplayName { get; }

    public string StoryText { get; }

    public IReadOnlyList<QuestStepDefinition> Steps { get; }
}

public sealed class QuestStepDefinition
{
    public QuestStepDefinition(
        string id,
        string title,
        string objectiveText,
        string completionSignalId,
        int requiredCount = 1,
        string blockedHint = "",
        string placeholderDialogue = "",
        IEnumerable<QuestRewardDefinition>? rewards = null)
    {
        Id = new StableId(id).Value;
        Title = string.IsNullOrWhiteSpace(title) ? Id : title;
        ObjectiveText = objectiveText ?? string.Empty;
        CompletionSignalId = new StableId(completionSignalId).Value;
        RequiredCount = requiredCount <= 0
            ? throw new ArgumentOutOfRangeException(nameof(requiredCount), "Required count must be positive.")
            : requiredCount;
        BlockedHint = blockedHint ?? string.Empty;
        PlaceholderDialogue = placeholderDialogue ?? string.Empty;
        Rewards = rewards?.ToArray() ?? Array.Empty<QuestRewardDefinition>();
    }

    public string Id { get; }

    public string Title { get; }

    public string ObjectiveText { get; }

    public string CompletionSignalId { get; }

    public int RequiredCount { get; }

    public string BlockedHint { get; }

    public string PlaceholderDialogue { get; }

    public IReadOnlyList<QuestRewardDefinition> Rewards { get; }
}

public sealed class QuestRewardDefinition
{
    public QuestRewardDefinition(string id, QuestRewardKind kind, int amount = 0, string targetId = "")
    {
        Id = new StableId(id).Value;
        Kind = kind;
        Amount = amount;
        TargetId = string.IsNullOrWhiteSpace(targetId) ? string.Empty : new StableId(targetId).Value;

        if (RequiresPositiveAmount(kind) && amount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Reward amount must be positive.");
        }
    }

    public string Id { get; }

    public QuestRewardKind Kind { get; }

    public int Amount { get; }

    public string TargetId { get; }

    private static bool RequiresPositiveAmount(QuestRewardKind kind)
    {
        return kind is QuestRewardKind.Cash or QuestRewardKind.AccountBalance or QuestRewardKind.Item;
    }
}

public enum QuestRewardKind
{
    Cash,
    AccountBalance,
    Item,
    StoryFlag,
    CustomerKnown
}
