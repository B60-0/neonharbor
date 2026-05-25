using NeonHarbor.Core.Contracts;

namespace NeonHarbor.Gameplay.Feedback;

public sealed class FeedbackCueDefinition
{
    public FeedbackCueDefinition(
        string eventId,
        FeedbackEventKind kind,
        string soundCueId,
        string vfxCueId,
        string uiToken,
        int priority)
    {
        EventId = new StableId(eventId).Value;
        Kind = kind;
        SoundCueId = new StableId(soundCueId).Value;
        VfxCueId = new StableId(vfxCueId).Value;
        UiToken = string.IsNullOrWhiteSpace(uiToken) ? throw new ArgumentException("UI token is required.", nameof(uiToken)) : uiToken;
        Priority = priority;
    }

    public string EventId { get; }

    public FeedbackEventKind Kind { get; }

    public string SoundCueId { get; }

    public string VfxCueId { get; }

    public string UiToken { get; }

    public int Priority { get; }
}
