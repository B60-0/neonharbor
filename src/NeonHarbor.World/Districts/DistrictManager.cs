using System;
using System.Collections.Generic;
using System.Linq;

namespace NeonHarbor.World.Districts;

public sealed class DistrictManager
{
    private readonly Dictionary<string, DistrictDefinition> _definitions;
    private readonly Dictionary<string, DistrictRuntimeState> _states;

    public DistrictManager(IEnumerable<DistrictDefinition> definitions, IEnumerable<DistrictRuntimeState>? restoredStates = null)
    {
        _definitions = definitions.ToDictionary(definition => definition.Id, StringComparer.Ordinal);
        foreach (var definition in _definitions.Values)
        {
            definition.Validate();
        }

        _states = _definitions.Values.ToDictionary(
            definition => definition.Id,
            definition => new DistrictRuntimeState
            {
                DistrictId = definition.Id,
                IsUnlocked = definition.UnlockCondition.AlwaysUnlocked,
                PolicePressure = definition.BasePolicePressure,
                RivalInfluence = definition.RivalInfluence
            },
            StringComparer.Ordinal);

        if (restoredStates is null)
        {
            return;
        }

        foreach (var restoredState in restoredStates)
        {
            if (_definitions.ContainsKey(restoredState.DistrictId))
            {
                _states[restoredState.DistrictId] = restoredState;
            }
        }
    }

    public IReadOnlyCollection<DistrictDefinition> Definitions => _definitions.Values;

    public IReadOnlyCollection<DistrictRuntimeState> States => _states.Values;

    public DistrictDefinition GetDefinition(string districtId)
    {
        return _definitions.TryGetValue(districtId, out var definition)
            ? definition
            : throw new KeyNotFoundException($"Unknown district id '{districtId}'.");
    }

    public DistrictRuntimeState GetState(string districtId)
    {
        return _states.TryGetValue(districtId, out var state)
            ? state
            : throw new KeyNotFoundException($"Unknown district id '{districtId}'.");
    }

    public bool IsUnlocked(string districtId)
    {
        return GetState(districtId).IsUnlocked;
    }

    public IReadOnlyCollection<DistrictRuntimeState> EvaluateUnlocks(DistrictProgressionState progression)
    {
        foreach (var definition in _definitions.Values)
        {
            var state = _states[definition.Id];
            if (state.IsUnlocked)
            {
                continue;
            }

            var manuallyUnlocked = progression.ManuallyUnlockedDistrictIds.Contains(definition.Id);
            if (manuallyUnlocked || definition.UnlockCondition.IsSatisfiedBy(progression))
            {
                _states[definition.Id] = state with { IsUnlocked = true };
            }
        }

        return States;
    }

    public void SetPolicePressure(string districtId, float pressure)
    {
        _states[districtId] = GetState(districtId).WithPolicePressure(pressure);
    }

    public void SetRivalInfluence(string districtId, float influence)
    {
        _states[districtId] = GetState(districtId).WithRivalInfluence(influence);
    }

    public IReadOnlySet<string> GetUnlockedDistrictIds()
    {
        return _states.Values
            .Where(state => state.IsUnlocked)
            .Select(state => state.DistrictId)
            .ToHashSet(StringComparer.Ordinal);
    }
}
