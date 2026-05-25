using NeonHarbor.Core.Save;
using NeonHarbor.Gameplay.Products;
using CoreQualityTier = NeonHarbor.Core.Inventory.QualityTier;

namespace NeonHarbor.UI.ProductManager;

public sealed class ProductManagerViewModel
{
    private readonly ProductDefinitionCatalog catalog;
    private readonly ProductListingService listings;

    public ProductManagerViewModel(ProductDefinitionCatalog catalog, ProductListingService listings)
    {
        this.catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
        this.listings = listings ?? throw new ArgumentNullException(nameof(listings));
    }

    public IReadOnlyList<ProductManagerVariantRow> BuildRows(
        SaveGame saveGame,
        ProductManagerSortMode sortMode = ProductManagerSortMode.Favorite)
    {
        ArgumentNullException.ThrowIfNull(saveGame);

        Dictionary<ProductVariantKey, ProductVariantDraft> drafts = new();

        foreach (KnownProductSaveState known in saveGame.KnownProducts.Products)
        {
            if (string.IsNullOrWhiteSpace(known.ProductId))
            {
                continue;
            }

            string variantId = string.IsNullOrWhiteSpace(known.VariantId)
                ? ProductVariantIds.FromName(known.ProductId, known.DisplayName)
                : known.VariantId;

            ProductVariantDraft draft = GetDraft(drafts, known.ProductId, variantId);
            draft.DisplayName = FirstNonEmpty(known.DisplayName, draft.DisplayName, variantId);
            draft.Effects = MergeOrdered(draft.Effects, known.EffectIds);
            draft.AdditiveHistory = MergeOrdered(draft.AdditiveHistory, known.AdditiveHistoryIds);
            draft.SuggestedPrice = known.SuggestedPrice > 0 ? known.SuggestedPrice : draft.SuggestedPrice;
            draft.AskingPrice = known.AskingPrice > 0 ? known.AskingPrice : draft.AskingPrice;
            draft.Risk = Math.Max(draft.Risk, known.Risk);
            draft.QualityScore = known.Quality > 0 ? Math.Max(draft.QualityScore, known.Quality) : draft.QualityScore;
            draft.IsListed = known.IsListed;
            draft.IsFavorite = known.IsFavorite;
            draft.CreatedAtWorldMinute = Math.Max(draft.CreatedAtWorldMinute, known.CreatedAtWorldMinute);
        }

        foreach (InventoryContainerSaveState container in saveGame.Inventory.Containers)
        {
            string locationId = FirstNonEmpty(container.LocationStableId, container.ContainerId, "location.unknown");

            foreach (ItemStackSaveState stack in container.Stacks)
            {
                ProductItemMetadataSaveState? metadata = stack.ProductMetadata;
                if (metadata is null || string.IsNullOrWhiteSpace(metadata.ProductId))
                {
                    continue;
                }

                string variantId = string.IsNullOrWhiteSpace(metadata.VariantId)
                    ? ProductVariantIds.FromName(metadata.ProductId, metadata.VariantName)
                    : metadata.VariantId;

                ProductVariantDraft draft = GetDraft(drafts, metadata.ProductId, variantId);
                draft.DisplayName = FirstNonEmpty(draft.DisplayName, metadata.VariantName, variantId);
                draft.Effects = MergeOrdered(draft.Effects, metadata.EffectIds);
                draft.AdditiveHistory = MergeOrdered(draft.AdditiveHistory, metadata.AdditiveHistoryIds);
                draft.SuggestedPrice = metadata.Value > 0 ? Math.Max(draft.SuggestedPrice, metadata.Value) : draft.SuggestedPrice;
                draft.Risk = Math.Max(draft.Risk, metadata.Risk);
                draft.QualityScore = Math.Max(draft.QualityScore, metadata.Quality);
                draft.CreatedAtWorldMinute = Math.Max(draft.CreatedAtWorldMinute, metadata.CreatedAtWorldMinute);

                int unitCount = Math.Max(1, metadata.UnitCount);
                int quantity = Math.Max(0, stack.Quantity) * unitCount;
                if (quantity > 0)
                {
                    draft.InventoryByLocation[locationId] = draft.InventoryByLocation.TryGetValue(locationId, out int existing)
                        ? existing + quantity
                        : quantity;
                }
            }
        }

        List<ProductManagerVariantRow> rows = drafts.Values
            .Select(ToRow)
            .ToList();

        return Sort(rows, sortMode);
    }

    public void SetAskingPrice(SaveGame saveGame, string productId, string variantId, int askingPrice)
    {
        listings.SetAskingPrice(saveGame, productId, variantId, askingPrice);
    }

    public void SetListed(SaveGame saveGame, string productId, string variantId, bool isListed)
    {
        listings.SetListed(saveGame, productId, variantId, isListed);
    }

    public void SetFavorite(SaveGame saveGame, string productId, string variantId, bool isFavorite)
    {
        listings.SetFavorite(saveGame, productId, variantId, isFavorite);
    }

    private ProductVariantDraft GetDraft(
        Dictionary<ProductVariantKey, ProductVariantDraft> drafts,
        string productId,
        string variantId)
    {
        ProductVariantKey key = new(productId, variantId);
        if (drafts.TryGetValue(key, out ProductVariantDraft? existing))
        {
            return existing;
        }

        ProductDefinition definition = catalog.GetOrFallback(productId);
        ProductVariantDraft created = new()
        {
            ProductId = productId,
            VariantId = variantId,
            DisplayName = definition.DisplayName,
            Family = definition.FamilyId,
            SuggestedPrice = Math.Max(0, definition.BaseValue),
            AskingPrice = Math.Max(0, definition.BaseValue),
            QualityScore = 0.5f
        };

        drafts.Add(key, created);
        return created;
    }

    private ProductManagerVariantRow ToRow(ProductVariantDraft draft)
    {
        int suggestedPrice = draft.SuggestedPrice;
        int askingPrice = draft.AskingPrice > 0 ? draft.AskingPrice : suggestedPrice;

        return new ProductManagerVariantRow(
            draft.ProductId,
            draft.VariantId,
            draft.DisplayName,
            draft.Family,
            ToQualityTier(draft.QualityScore),
            draft.Effects,
            draft.Risk,
            suggestedPrice,
            askingPrice,
            draft.IsListed,
            draft.IsFavorite,
            draft.InventoryByLocation
                .OrderBy(pair => pair.Key, StringComparer.Ordinal)
                .Select(pair => new ProductManagerInventoryLocation(pair.Key, pair.Value))
                .ToArray(),
            draft.AdditiveHistory,
            draft.CreatedAtWorldMinute);
    }

    private static CoreQualityTier ToQualityTier(float quality)
    {
        if (quality < 0.125f)
        {
            return CoreQualityTier.Trash;
        }

        if (quality < 0.375f)
        {
            return CoreQualityTier.Poor;
        }

        if (quality < 0.625f)
        {
            return CoreQualityTier.Standard;
        }

        return quality < 0.875f ? CoreQualityTier.Premium : CoreQualityTier.Pristine;
    }

    private static IReadOnlyList<ProductManagerVariantRow> Sort(
        List<ProductManagerVariantRow> rows,
        ProductManagerSortMode sortMode)
    {
        IOrderedEnumerable<ProductManagerVariantRow> ordered = sortMode switch
        {
            ProductManagerSortMode.Value => rows
                .OrderByDescending(row => row.SuggestedPrice)
                .ThenBy(row => row.DisplayName, StringComparer.Ordinal),
            ProductManagerSortMode.Family => rows
                .OrderBy(row => row.Family, StringComparer.Ordinal)
                .ThenBy(row => row.DisplayName, StringComparer.Ordinal),
            ProductManagerSortMode.Quality => rows
                .OrderByDescending(row => row.Quality)
                .ThenBy(row => row.DisplayName, StringComparer.Ordinal),
            ProductManagerSortMode.RecentlyCreated => rows
                .OrderByDescending(row => row.CreatedAtWorldMinute)
                .ThenBy(row => row.DisplayName, StringComparer.Ordinal),
            _ => rows
                .OrderByDescending(row => row.IsFavorite)
                .ThenBy(row => row.DisplayName, StringComparer.Ordinal)
        };

        return ordered.ToArray();
    }

    private static string FirstNonEmpty(params string?[] values)
    {
        foreach (string? value in values)
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                return value;
            }
        }

        return string.Empty;
    }

    private static IReadOnlyList<string> MergeOrdered(
        IReadOnlyList<string> existing,
        IEnumerable<string> incoming)
    {
        List<string> merged = existing.ToList();
        foreach (string value in incoming)
        {
            if (!string.IsNullOrWhiteSpace(value) && !merged.Contains(value, StringComparer.Ordinal))
            {
                merged.Add(value);
            }
        }

        return merged;
    }

    private readonly record struct ProductVariantKey(string ProductId, string VariantId);

    private sealed class ProductVariantDraft
    {
        public string ProductId { get; init; } = string.Empty;
        public string VariantId { get; init; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string Family { get; init; } = "Unknown";
        public float QualityScore { get; set; }
        public IReadOnlyList<string> Effects { get; set; } = Array.Empty<string>();
        public int Risk { get; set; }
        public int SuggestedPrice { get; set; }
        public int AskingPrice { get; set; }
        public bool IsListed { get; set; }
        public bool IsFavorite { get; set; }
        public Dictionary<string, int> InventoryByLocation { get; } = new(StringComparer.Ordinal);
        public IReadOnlyList<string> AdditiveHistory { get; set; } = Array.Empty<string>();
        public long CreatedAtWorldMinute { get; set; }
    }
}
