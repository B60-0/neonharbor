namespace NeonHarbor.UI.Feedback;

public sealed record FeedbackToastViewModel
{
    public required long Sequence { get; init; }
    public required string EventId { get; init; }
    public required string TextToken { get; init; }
    public required string IconKey { get; init; }
    public required int Priority { get; init; }
}
