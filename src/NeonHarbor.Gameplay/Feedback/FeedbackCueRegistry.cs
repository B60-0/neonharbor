namespace NeonHarbor.Gameplay.Feedback;

public sealed class FeedbackCueRegistry
{
    private readonly Dictionary<string, FeedbackCueDefinition> definitions;

    public FeedbackCueRegistry(IEnumerable<FeedbackCueDefinition> definitions)
    {
        this.definitions = new Dictionary<string, FeedbackCueDefinition>(StringComparer.Ordinal);
        foreach (FeedbackCueDefinition definition in definitions)
        {
            if (this.definitions.ContainsKey(definition.EventId))
            {
                throw new InvalidOperationException("Duplicate feedback event ID: " + definition.EventId);
            }

            this.definitions.Add(definition.EventId, definition);
        }
    }

    public IReadOnlyDictionary<string, FeedbackCueDefinition> Definitions => definitions;

    public bool TryGet(string eventId, out FeedbackCueDefinition? definition)
    {
        return definitions.TryGetValue(eventId, out definition);
    }
}
