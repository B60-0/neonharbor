namespace NeonHarbor.Gameplay.Police;

public enum PoliceState
{
    None,
    Suspicious,
    Investigating,
    UnderArrest,
    Wanted,
    DeadOrAlive
}

public enum PoliceTriggerKind
{
    PublicDealing,
    FailedPickpocket,
    ContrabandSearch,
    CurfewViolation,
    FleeingSearch,
    Assault,
    Vandalism
}
