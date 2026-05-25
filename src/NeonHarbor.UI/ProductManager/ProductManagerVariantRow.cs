using NeonHarbor.Core.Inventory;

namespace NeonHarbor.UI.ProductManager;

public sealed record ProductManagerVariantRow(
    string ProductId,
    string VariantId,
    string DisplayName,
    string Family,
    QualityTier Quality,
    IReadOnlyList<string> Effects,
    int AddictivenessRisk,
    int SuggestedPrice,
    int AskingPrice,
    bool IsListed,
    bool IsFavorite,
    IReadOnlyList<ProductManagerInventoryLocation> InventoryByLocation,
    IReadOnlyList<string> AdditiveHistory,
    long CreatedAtWorldMinute)
{
    public int TotalInventoryCount => InventoryByLocation.Sum(location => location.Count);
}
