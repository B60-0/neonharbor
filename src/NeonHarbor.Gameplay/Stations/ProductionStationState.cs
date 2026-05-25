namespace NeonHarbor.Gameplay.Stations;

public enum ProductionStationState
{
    Idle,
    WaitingForInputs,
    Ready,
    Processing,
    WaitingForOutputSpace,
    Complete,
    Blocked
}
