using System.Text.Json;
using System.Text.Json.Serialization;

namespace NeonHarbor.Gameplay.Quests;

public sealed class QuestCatalog
{
    private readonly Dictionary<string, QuestDefinition> quests;

    public QuestCatalog(IEnumerable<QuestDefinition> quests)
    {
        this.quests = new Dictionary<string, QuestDefinition>(StringComparer.Ordinal);

        foreach (QuestDefinition quest in quests)
        {
            if (this.quests.ContainsKey(quest.Id))
            {
                throw new ArgumentException($"Duplicate quest ID '{quest.Id}'.", nameof(quests));
            }

            this.quests.Add(quest.Id, quest);
        }
    }

    public IReadOnlyDictionary<string, QuestDefinition> Quests => quests;

    public bool TryGet(string questId, out QuestDefinition? quest)
    {
        return quests.TryGetValue(questId, out quest);
    }

    public QuestDefinition GetRequired(string questId)
    {
        return TryGet(questId, out QuestDefinition? quest)
            ? quest!
            : throw new KeyNotFoundException($"Unknown quest ID '{questId}'.");
    }

    public static QuestCatalog FromJson(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            throw new ArgumentException("Quest JSON is required.", nameof(json));
        }

        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            ReadCommentHandling = JsonCommentHandling.Skip,
            AllowTrailingCommas = true
        };
        options.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase));

        QuestCatalogDocument document = JsonSerializer.Deserialize<QuestCatalogDocument>(json, options)
            ?? throw new InvalidOperationException("Quest document could not be read.");

        if (document.SchemaVersion != 1)
        {
            throw new InvalidOperationException($"Unsupported quest schema version {document.SchemaVersion}.");
        }

        if (!string.Equals(document.Kind, "tutorial_quests", StringComparison.Ordinal))
        {
            throw new InvalidOperationException("Quest document kind must be 'tutorial_quests'.");
        }

        return new QuestCatalog(document.Items.Select(item => item.ToDefinition()));
    }

    public static QuestCatalog CreateDefaultTutorialCatalog()
    {
        return new QuestCatalog(new[] { TutorialQuestDefinitions.CreateOnboardingQuest() });
    }

    private sealed class QuestCatalogDocument
    {
        public int SchemaVersion { get; set; }

        public string Kind { get; set; } = string.Empty;

        public List<QuestDto> Items { get; set; } = new();
    }

    private sealed class QuestDto
    {
        public string Id { get; set; } = string.Empty;

        public string DisplayName { get; set; } = string.Empty;

        public string StoryText { get; set; } = string.Empty;

        public List<QuestStepDto> Steps { get; set; } = new();

        public QuestDefinition ToDefinition()
        {
            return new QuestDefinition(
                Id,
                DisplayName,
                StoryText,
                Steps.Select(step => step.ToDefinition()));
        }
    }

    private sealed class QuestStepDto
    {
        public string Id { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;

        public string ObjectiveText { get; set; } = string.Empty;

        public string CompletionSignalId { get; set; } = string.Empty;

        public int RequiredCount { get; set; } = 1;

        public string BlockedHint { get; set; } = string.Empty;

        public string PlaceholderDialogue { get; set; } = string.Empty;

        public List<QuestRewardDto> Rewards { get; set; } = new();

        public QuestStepDefinition ToDefinition()
        {
            return new QuestStepDefinition(
                Id,
                Title,
                ObjectiveText,
                CompletionSignalId,
                RequiredCount,
                BlockedHint,
                PlaceholderDialogue,
                Rewards.Select(reward => reward.ToDefinition()));
        }
    }

    private sealed class QuestRewardDto
    {
        public string Id { get; set; } = string.Empty;

        public QuestRewardKind Kind { get; set; }

        public int Amount { get; set; }

        public string TargetId { get; set; } = string.Empty;

        public QuestRewardDefinition ToDefinition()
        {
            return new QuestRewardDefinition(Id, Kind, Amount, TargetId);
        }
    }
}
