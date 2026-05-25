using NeonHarbor.Core.Contracts;

namespace NeonHarbor.Core.Registry;

public sealed class GameRegistry
{
    private readonly Dictionary<string, RegistryCategory> categories = new(StringComparer.Ordinal);

    public IReadOnlyDictionary<string, RegistryCategory> Categories => categories;

    public void AddCategory(RegistryCategory category)
    {
        categories[category.Kind] = category;
    }

    public bool TryGetCategory(string kind, out RegistryCategory? category)
    {
        return categories.TryGetValue(kind, out category);
    }

    public bool TryGet(string kind, StableId id, out RegistryRecord? record)
    {
        record = null;
        return categories.TryGetValue(kind, out RegistryCategory? category) && category.TryGet(id, out record);
    }
}
