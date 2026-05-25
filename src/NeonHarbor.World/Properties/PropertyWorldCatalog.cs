using NeonHarbor.Core.Contracts;

namespace NeonHarbor.World.Properties;

public readonly record struct WorldPoint(decimal X, decimal Y, decimal Z);

public sealed record LoadingBayMarker(string MarkerId, WorldPoint Position);

public sealed class PropertyWorldEntry
{
    public PropertyWorldEntry(string propertyId, WorldPoint entrance, IEnumerable<LoadingBayMarker>? loadingBays = null)
    {
        if (!StableId.IsValid(propertyId))
        {
            throw new ArgumentException($"Invalid property ID '{propertyId}'.", nameof(propertyId));
        }

        PropertyId = propertyId;
        Entrance = entrance;
        LoadingBays = loadingBays?.ToArray() ?? Array.Empty<LoadingBayMarker>();
    }

    public string PropertyId { get; }

    public WorldPoint Entrance { get; }

    public IReadOnlyList<LoadingBayMarker> LoadingBays { get; }
}

public sealed class PropertyWorldCatalog
{
    private readonly Dictionary<string, PropertyWorldEntry> entries;

    public PropertyWorldCatalog(IEnumerable<string> knownPropertyIds, IEnumerable<PropertyWorldEntry> entries)
    {
        this.entries = new Dictionary<string, PropertyWorldEntry>(StringComparer.Ordinal);
        var knownProperties = new HashSet<string>(knownPropertyIds, StringComparer.Ordinal);

        foreach (PropertyWorldEntry entry in entries)
        {
            if (!knownProperties.Contains(entry.PropertyId))
            {
                throw new InvalidOperationException($"World entry references unknown property '{entry.PropertyId}'.");
            }

            if (this.entries.ContainsKey(entry.PropertyId))
            {
                throw new InvalidOperationException($"Duplicate world entry for property '{entry.PropertyId}'.");
            }

            this.entries.Add(entry.PropertyId, entry);
        }
    }

    public bool TryGet(string propertyId, out PropertyWorldEntry? entry)
    {
        return entries.TryGetValue(propertyId, out entry);
    }
}
