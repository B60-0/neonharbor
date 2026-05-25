namespace NeonHarbor.Gameplay.Police;

public sealed class PoliceTrigger
{
    public PoliceTrigger(PoliceTriggerKind kind, bool observed = true, int severity = 1, string? sourceId = null)
    {
        if (severity < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(severity), "Severity must be positive.");
        }

        Kind = kind;
        Observed = observed;
        Severity = severity;
        SourceId = sourceId;
    }

    public PoliceTriggerKind Kind { get; }

    public bool Observed { get; }

    public int Severity { get; }

    public string? SourceId { get; }
}

public sealed class PoliceSightObservation
{
    public PoliceSightObservation(bool hasLineOfSight, float distanceMeters, float maxSightMeters, float alignment01 = 1.0f)
    {
        if (distanceMeters < 0.0f)
        {
            throw new ArgumentOutOfRangeException(nameof(distanceMeters));
        }

        if (maxSightMeters <= 0.0f)
        {
            throw new ArgumentOutOfRangeException(nameof(maxSightMeters));
        }

        HasLineOfSight = hasLineOfSight;
        DistanceMeters = distanceMeters;
        MaxSightMeters = maxSightMeters;
        Alignment01 = Math.Clamp(alignment01, 0.0f, 1.0f);
    }

    public bool HasLineOfSight { get; }

    public float DistanceMeters { get; }

    public float MaxSightMeters { get; }

    public float Alignment01 { get; }

    public float Visibility01
    {
        get
        {
            if (!HasLineOfSight || DistanceMeters > MaxSightMeters)
            {
                return 0.0f;
            }

            float distanceFactor = 1.0f - DistanceMeters / MaxSightMeters;
            return Math.Clamp(distanceFactor * Alignment01, 0.0f, 1.0f);
        }
    }
}
