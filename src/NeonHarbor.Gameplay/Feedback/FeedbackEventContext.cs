using NeonHarbor.Core.Contracts;

namespace NeonHarbor.Gameplay.Feedback;

public sealed record FeedbackEventContext
{
    public string? SourceId { get; init; }
    public string? TargetId { get; init; }
    public string? DetailId { get; init; }
    public string? ReasonId { get; init; }
    public int? Quantity { get; init; }
    public int? Amount { get; init; }
    public int? PreviousValue { get; init; }
    public int? CurrentValue { get; init; }

    public void Validate()
    {
        ValidateStableId(SourceId, nameof(SourceId));
        ValidateStableId(TargetId, nameof(TargetId));
        ValidateStableId(DetailId, nameof(DetailId));
        ValidateStableId(ReasonId, nameof(ReasonId));

        if (Quantity.HasValue && Quantity.Value < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(Quantity), "Quantity must be zero or greater.");
        }

        if (Amount.HasValue && Amount.Value < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(Amount), "Amount must be zero or greater.");
        }
    }

    private static void ValidateStableId(string? value, string propertyName)
    {
        if (value is not null && !StableId.IsValid(value))
        {
            throw new ArgumentException("Feedback context values must be stable IDs.", propertyName);
        }
    }
}
