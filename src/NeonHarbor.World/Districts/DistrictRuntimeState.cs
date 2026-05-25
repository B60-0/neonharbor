namespace NeonHarbor.World.Districts;

public sealed record DistrictRuntimeState
{
    public required string DistrictId { get; init; }
    public bool IsUnlocked { get; init; }
    public float PolicePressure { get; init; }
    public float RivalInfluence { get; init; }

    public DistrictRuntimeState WithPolicePressure(float pressure)
    {
        return this with { PolicePressure = Clamp01(pressure) };
    }

    public DistrictRuntimeState WithRivalInfluence(float influence)
    {
        return this with { RivalInfluence = Clamp01(influence) };
    }

    internal static float Clamp01(float value)
    {
        if (value < 0f)
        {
            return 0f;
        }

        if (value > 1f)
        {
            return 1f;
        }

        return value;
    }
}
