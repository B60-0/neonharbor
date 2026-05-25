using NeonHarbor.Core.Contracts;

namespace NeonHarbor.Core.Registry;

public sealed class RegistryCategory
{
    private readonly Dictionary<StableId, RegistryRecord> records;

    public RegistryCategory(string kind, IReadOnlyDictionary<StableId, RegistryRecord> records)
    {
        Kind = kind;
        this.records = new Dictionary<StableId, RegistryRecord>(records);
    }

    public string Kind { get; }

    public IReadOnlyDictionary<StableId, RegistryRecord> Records => records;

    public bool TryGet(StableId id, out RegistryRecord? record)
    {
        return records.TryGetValue(id, out record);
    }
}
