using NeonHarbor.Gameplay.Shared;

namespace NeonHarbor.Gameplay.Police;

public sealed class PoliceSystemConfig
{
    public PoliceSystemConfig(string ruleId = "police_rust_quay")
    {
        RuleId = StableId.Require(ruleId, nameof(ruleId));
    }

    public string RuleId { get; }

    public float SuspicionThreshold { get; init; } = 25.0f;

    public float InvestigationThreshold { get; init; } = 75.0f;

    public float SuspicionDecayPerSecond { get; init; } = 5.0f;

    public float LineOfSightSuspicionPerSecond { get; init; } = 18.0f;

    public float EvasionSeconds { get; init; } = 12.0f;

    public int MaxWantedLevel { get; init; } = 5;

    public int DeadOrAliveWantedLevel { get; init; } = 5;

    public int BaseSearchFine { get; init; } = 120;

    public int ConfiscationFinePerItem { get; init; } = 35;

    public int CurfewFine { get; init; } = 80;

    public int VandalismFine { get; init; } = 140;

    public int PublicDealingFine { get; init; } = 100;
}
