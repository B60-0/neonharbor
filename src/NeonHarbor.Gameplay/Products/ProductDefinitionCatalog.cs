using System.Text.Json;
using NeonHarbor.Core.Registry;

namespace NeonHarbor.Gameplay.Products;

public sealed class ProductDefinitionCatalog
{
    private readonly Dictionary<string, ProductDefinition> definitions = new(StringComparer.Ordinal);

    public ProductDefinitionCatalog(IEnumerable<ProductDefinition> definitions)
    {
        ArgumentNullException.ThrowIfNull(definitions);

        foreach (ProductDefinition definition in definitions)
        {
            Register(definition);
        }
    }

    public IReadOnlyCollection<ProductDefinition> Definitions => definitions.Values;

    public static ProductDefinitionCatalog Empty { get; } = new(Array.Empty<ProductDefinition>());

    public static ProductDefinitionCatalog FromRegistryCategory(RegistryCategory category)
    {
        ArgumentNullException.ThrowIfNull(category);

        return new ProductDefinitionCatalog(category.Records.Values.Select(record =>
        {
            string family = ReadString(record.Extra, "familyId")
                ?? ReadString(record.Extra, "family")
                ?? "Unknown";
            int baseValue = ReadInt(record.Extra, "baseValue") ?? 0;
            int maxEffects = ReadInt(record.Extra, "maxEffects") ?? 0;
            string unlockRankId = ReadString(record.Extra, "unlockRankId")
                ?? ReadString(record.Extra, "unlock")
                ?? string.Empty;
            return new ProductDefinition(
                record.Id,
                record.DisplayName,
                family,
                baseValue,
                QualityTier.Standard,
                unlockRankId,
                maxEffects);
        }));
    }

    public void Register(ProductDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(definition);

        if (string.IsNullOrWhiteSpace(definition.Id))
        {
            throw new ArgumentException("Product definition ID is required.", nameof(definition));
        }

        if (definitions.ContainsKey(definition.Id))
        {
            throw new InvalidOperationException($"Duplicate product definition ID '{definition.Id}'.");
        }

        definitions.Add(definition.Id, definition);
    }

    public ProductDefinition GetOrFallback(string productId)
    {
        if (!string.IsNullOrWhiteSpace(productId)
            && definitions.TryGetValue(productId, out ProductDefinition? definition))
        {
            return definition;
        }

        string safeId = string.IsNullOrWhiteSpace(productId) ? "product.unknown" : productId;
        return new ProductDefinition(safeId, safeId, "Unknown", 0, QualityTier.Standard, string.Empty, 0);
    }

    private static string? ReadString(IReadOnlyDictionary<string, JsonElement> values, string key)
    {
        return values.TryGetValue(key, out JsonElement value) && value.ValueKind == JsonValueKind.String
            ? value.GetString()
            : null;
    }

    private static int? ReadInt(IReadOnlyDictionary<string, JsonElement> values, string key)
    {
        if (!values.TryGetValue(key, out JsonElement value))
        {
            return null;
        }

        return value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out int number)
            ? number
            : null;
    }
}
