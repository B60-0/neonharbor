using NeonHarbor.Core.Contracts;

namespace NeonHarbor.Gameplay.Stations;

public sealed class StationDefinition : IStableDefinition
{
    public string Id { get; init; } = string.Empty;

    public string DisplayName { get; init; } = string.Empty;

    public string OperatorRole { get; init; } = string.Empty;

    public List<StationSlotDefinition> InputSlots { get; init; } = new();

    public List<StationSlotDefinition> OutputSlots { get; init; } = new();

    public List<string> SupportedRecipeIds { get; init; } = new();
}

public sealed record StationSlotDefinition(string SlotId, int Capacity);
