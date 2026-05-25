namespace NeonHarbor.Gameplay.Feedback;

public sealed record FeedbackEvent(
    long Sequence,
    string EventId,
    FeedbackEventKind Kind,
    FeedbackEventContext Context);
