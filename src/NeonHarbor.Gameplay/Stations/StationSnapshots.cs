namespace NeonHarbor.Gameplay.Stations;

public sealed class ProductionStationSnapshot
{
    public int SchemaVersion { get; init; } = 1;

    public string StationId { get; init; } = string.Empty;

    public string StationTypeId { get; init; } = string.Empty;

    public string? RecipeId { get; init; }

    public string OperatorRole { get; init; } = string.Empty;

    public string? OutputDestinationId { get; init; }

    public ProductionStationState State { get; init; } = ProductionStationState.Idle;

    public int DurationSeconds { get; init; }

    public int RemainingSeconds { get; init; }

    public List<StationSlotSnapshot> InputSlots { get; init; } = new();

    public List<StationSlotSnapshot> OutputSlots { get; init; } = new();

    public List<StationStackSnapshot> PendingOutputs { get; init; } = new();
}

public sealed class StationSlotSnapshot
{
    public string SlotId { get; init; } = string.Empty;

    public int Capacity { get; init; }

    public List<StationStackSnapshot> Stacks { get; init; } = new();
}

public sealed class StationStackSnapshot
{
    public string ItemId { get; init; } = string.Empty;

    public int Quantity { get; init; }
}
