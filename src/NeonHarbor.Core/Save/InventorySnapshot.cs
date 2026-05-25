namespace NeonHarbor.Core.Save;

public sealed class InventorySnapshot
{
    public int SchemaVersion { get; init; } = 1;

    public string InventoryId { get; init; } = string.Empty;

    public List<InventoryStackSnapshot> Stacks { get; init; } = new();
}

public sealed class InventoryStackSnapshot
{
    public string ItemId { get; init; } = string.Empty;

    public int Quantity { get; init; }

    public string? InstanceId { get; init; }
}
