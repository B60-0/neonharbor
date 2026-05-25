namespace NeonHarbor.Core.Registry;

public sealed class RegistryDocument
{
    public int SchemaVersion { get; set; }

    public string Kind { get; set; } = string.Empty;

    public List<RegistryRecord> Items { get; set; } = new();
}
