using NeonHarbor.Core.Save;

namespace NeonHarbor.Gameplay.Police;

public sealed class PoliceStateMachine
{
    private readonly PoliceSystemConfig config;
    private readonly List<PoliceSearchItem> confiscatedItems = new();

    public PoliceStateMachine(PoliceSystemConfig? config = null)
    {
        this.config = config ?? new PoliceSystemConfig();
    }

    public PoliceState State { get; private set; } = PoliceState.None;

    public int WantedLevel { get; private set; }

    public float Suspicion { get; private set; }

    public bool IsSearchInProgress { get; private set; }

    public bool IsInChase { get; private set; }

    public float VisibleChaseSeconds { get; private set; }

    public float EvasionSeconds { get; private set; }

    public int OutstandingFines { get; private set; }

    public IReadOnlyList<PoliceSearchItem> ConfiscatedItems => confiscatedItems.ToArray();

    public PoliceSaveState ToSaveState(long currentWorldMinute = 0)
    {
        long evasionEndsAt = State is PoliceState.Wanted or PoliceState.DeadOrAlive
            ? currentWorldMinute + Math.Max(0, (long)Math.Ceiling(config.EvasionSeconds - EvasionSeconds))
            : 0;

        return new PoliceSaveState
        {
            State = ToSaveStateName(State),
            WantedLevel = WantedLevel,
            Suspicion = (int)Math.Round(Suspicion),
            EvasionEndsAtWorldMinute = evasionEndsAt
        };
    }

    public static PoliceStateMachine FromSaveState(PoliceSaveState saveState, PoliceSystemConfig? config = null)
    {
        ArgumentNullException.ThrowIfNull(saveState);

        PoliceStateMachine police = new PoliceStateMachine(config)
        {
            State = FromSaveStateName(saveState.State),
            WantedLevel = Math.Clamp(saveState.WantedLevel, 0, (config ?? new PoliceSystemConfig()).MaxWantedLevel),
            Suspicion = Math.Max(0, saveState.Suspicion)
        };

        police.IsInChase = police.State is PoliceState.Wanted or PoliceState.DeadOrAlive;
        return police;
    }

    public void ApplyTrigger(PoliceTrigger trigger)
    {
        ArgumentNullException.ThrowIfNull(trigger);

        if (!trigger.Observed && trigger.Kind != PoliceTriggerKind.ContrabandSearch)
        {
            return;
        }

        switch (trigger.Kind)
        {
            case PoliceTriggerKind.PublicDealing:
                AddSuspicion(40.0f * trigger.Severity);
                OutstandingFines += config.PublicDealingFine * trigger.Severity;
                break;
            case PoliceTriggerKind.FailedPickpocket:
                AddSuspicion(60.0f * trigger.Severity);
                break;
            case PoliceTriggerKind.ContrabandSearch:
                State = PoliceState.UnderArrest;
                WantedLevel = Math.Max(WantedLevel, Math.Min(config.MaxWantedLevel, 1 + trigger.Severity));
                break;
            case PoliceTriggerKind.CurfewViolation:
                AddSuspicion(30.0f * trigger.Severity);
                OutstandingFines += config.CurfewFine * trigger.Severity;
                break;
            case PoliceTriggerKind.FleeingSearch:
                RaiseWanted(Math.Max(2, trigger.Severity));
                IsSearchInProgress = false;
                break;
            case PoliceTriggerKind.Assault:
                RaiseWanted(Math.Max(3, trigger.Severity));
                break;
            case PoliceTriggerKind.Vandalism:
                AddSuspicion(45.0f * trigger.Severity);
                OutstandingFines += config.VandalismFine * trigger.Severity;
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(trigger));
        }
    }

    public void BeginSearch()
    {
        IsSearchInProgress = true;
        if (State is PoliceState.None or PoliceState.Suspicious)
        {
            State = PoliceState.Investigating;
        }
    }

    public void ApplySearchResult(PoliceSearchResult result)
    {
        ArgumentNullException.ThrowIfNull(result);

        IsSearchInProgress = false;
        if (!result.HasContraband)
        {
            if (State == PoliceState.Investigating)
            {
                State = PoliceState.Suspicious;
            }

            return;
        }

        confiscatedItems.AddRange(result.FoundContraband);
        OutstandingFines += result.FineAmount;
        ApplyTrigger(new PoliceTrigger(PoliceTriggerKind.ContrabandSearch, severity: result.FoundContraband.Count));
    }

    public void FleeSearch()
    {
        ApplyTrigger(new PoliceTrigger(PoliceTriggerKind.FleeingSearch));
    }

    public void ProcessLineOfSight(PoliceSightObservation observation, float deltaSeconds)
    {
        ArgumentNullException.ThrowIfNull(observation);
        ValidateDelta(deltaSeconds);

        if (observation.Visibility01 <= 0.0f || State is PoliceState.UnderArrest or PoliceState.Wanted or PoliceState.DeadOrAlive)
        {
            return;
        }

        AddSuspicion(config.LineOfSightSuspicionPerSecond * observation.Visibility01 * deltaSeconds);
    }

    public void StepChase(float deltaSeconds, bool hasLineOfSight)
    {
        ValidateDelta(deltaSeconds);

        if (State is not (PoliceState.Wanted or PoliceState.DeadOrAlive))
        {
            return;
        }

        IsInChase = true;
        if (hasLineOfSight)
        {
            VisibleChaseSeconds += deltaSeconds;
            EvasionSeconds = 0.0f;
            return;
        }

        EvasionSeconds += deltaSeconds;
        if (EvasionSeconds >= config.EvasionSeconds)
        {
            WantedLevel = 0;
            IsInChase = false;
            VisibleChaseSeconds = 0.0f;
            EvasionSeconds = 0.0f;
            Suspicion = Math.Max(Suspicion, config.SuspicionThreshold);
            State = PoliceState.Suspicious;
        }
    }

    public void StepCooldown(float deltaSeconds)
    {
        ValidateDelta(deltaSeconds);

        if (State is PoliceState.UnderArrest or PoliceState.Wanted or PoliceState.DeadOrAlive)
        {
            return;
        }

        Suspicion = Math.Max(0.0f, Suspicion - config.SuspicionDecayPerSecond * deltaSeconds);
        if (State == PoliceState.Investigating && Suspicion < config.InvestigationThreshold)
        {
            State = Suspicion >= config.SuspicionThreshold ? PoliceState.Suspicious : PoliceState.None;
        }
        else if (State == PoliceState.Suspicious && Suspicion <= 0.0f)
        {
            State = PoliceState.None;
        }
    }

    public void SetWantedLevel(int level)
    {
        WantedLevel = Math.Clamp(level, 0, config.MaxWantedLevel);
        IsSearchInProgress = false;
        VisibleChaseSeconds = 0.0f;
        EvasionSeconds = 0.0f;

        if (WantedLevel == 0)
        {
            IsInChase = false;
            Suspicion = 0.0f;
            State = PoliceState.None;
            return;
        }

        IsInChase = true;
        State = WantedLevel >= config.DeadOrAliveWantedLevel
            ? PoliceState.DeadOrAlive
            : PoliceState.Wanted;
    }

    private void AddSuspicion(float amount)
    {
        Suspicion = Math.Max(0.0f, Suspicion + amount);
        if (State is PoliceState.UnderArrest or PoliceState.Wanted or PoliceState.DeadOrAlive)
        {
            return;
        }

        if (Suspicion >= config.InvestigationThreshold)
        {
            State = PoliceState.Investigating;
        }
        else if (Suspicion >= config.SuspicionThreshold && State == PoliceState.None)
        {
            State = PoliceState.Suspicious;
        }
    }

    private void RaiseWanted(int level)
    {
        SetWantedLevel(Math.Max(WantedLevel, level));
    }

    private static void ValidateDelta(float deltaSeconds)
    {
        if (deltaSeconds < 0.0f)
        {
            throw new ArgumentOutOfRangeException(nameof(deltaSeconds));
        }
    }

    private static string ToSaveStateName(PoliceState state)
    {
        return state switch
        {
            PoliceState.None => "none",
            PoliceState.Suspicious => "suspicious",
            PoliceState.Investigating => "investigating",
            PoliceState.UnderArrest => "under_arrest",
            PoliceState.Wanted => "wanted",
            PoliceState.DeadOrAlive => "dead_or_alive",
            _ => "none"
        };
    }

    private static PoliceState FromSaveStateName(string? state)
    {
        return state switch
        {
            "suspicious" => PoliceState.Suspicious,
            "investigating" => PoliceState.Investigating,
            "under_arrest" => PoliceState.UnderArrest,
            "wanted" => PoliceState.Wanted,
            "dead_or_alive" => PoliceState.DeadOrAlive,
            _ => PoliceState.None
        };
    }
}
