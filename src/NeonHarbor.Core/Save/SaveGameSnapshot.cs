namespace NeonHarbor.Core.Save;

public sealed class SaveGameSnapshot
{
    public int SchemaVersion { get; init; } = 1;

    public string SaveId { get; init; } = string.Empty;

    public string PlayerProfileId { get; init; } = string.Empty;

    public long CreatedUtcTicks { get; init; }

    public long UpdatedUtcTicks { get; init; }

    public WorldClockSnapshot Clock { get; init; } = new();

    public List<InventorySnapshot> Inventories { get; init; } = new();

    public Dictionary<string, SaveSectionSnapshot> Sections { get; init; } = new();
}
