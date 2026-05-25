using NeonHarbor.Core.Save;

namespace NeonHarbor.Gameplay.Products;

public sealed class ProductListingService
{
    private readonly IReadOnlyList<IProductListingSink> sinks;

    public ProductListingService(IEnumerable<IProductListingSink>? sinks = null)
    {
        this.sinks = sinks?.ToArray() ?? Array.Empty<IProductListingSink>();
    }

    public KnownProductSaveState SetAskingPrice(
        SaveGame saveGame,
        string productId,
        string variantId,
        int askingPrice,
        string? displayName = null)
    {
        ArgumentNullException.ThrowIfNull(saveGame);
        if (askingPrice <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(askingPrice), "Asking price must be positive.");
        }

        KnownProductSaveState state = GetOrCreate(saveGame, productId, variantId, displayName);
        state.AskingPrice = askingPrice;
        Notify(state);
        return state;
    }

    public KnownProductSaveState SetListed(
        SaveGame saveGame,
        string productId,
        string variantId,
        bool isListed,
        string? displayName = null)
    {
        ArgumentNullException.ThrowIfNull(saveGame);

        KnownProductSaveState state = GetOrCreate(saveGame, productId, variantId, displayName);
        state.IsListed = isListed;
        Notify(state);
        return state;
    }

    public KnownProductSaveState SetFavorite(
        SaveGame saveGame,
        string productId,
        string variantId,
        bool isFavorite,
        string? displayName = null)
    {
        ArgumentNullException.ThrowIfNull(saveGame);

        KnownProductSaveState state = GetOrCreate(saveGame, productId, variantId, displayName);
        state.IsFavorite = isFavorite;
        Notify(state);
        return state;
    }

    public KnownProductSaveState GetOrCreate(
        SaveGame saveGame,
        string productId,
        string variantId,
        string? displayName = null)
    {
        ArgumentNullException.ThrowIfNull(saveGame);

        if (string.IsNullOrWhiteSpace(productId))
        {
            throw new ArgumentException("Product ID is required.", nameof(productId));
        }

        if (string.IsNullOrWhiteSpace(variantId))
        {
            throw new ArgumentException("Variant ID is required.", nameof(variantId));
        }

        KnownProductSaveState? existing = saveGame.KnownProducts.Products.FirstOrDefault(product =>
            product.ProductId == productId &&
            product.VariantId == variantId);

        if (existing is not null)
        {
            if (!string.IsNullOrWhiteSpace(displayName) && string.IsNullOrWhiteSpace(existing.DisplayName))
            {
                existing.DisplayName = displayName;
            }

            return existing;
        }

        KnownProductSaveState created = new()
        {
            ProductId = productId,
            VariantId = variantId,
            DisplayName = string.IsNullOrWhiteSpace(displayName) ? variantId : displayName
        };

        saveGame.KnownProducts.Products.Add(created);
        return created;
    }

    private void Notify(KnownProductSaveState state)
    {
        ProductSalesListing listing = new(
            state.ProductId,
            state.VariantId,
            state.DisplayName,
            state.AskingPrice,
            state.IsListed,
            state.IsFavorite);

        foreach (IProductListingSink sink in sinks)
        {
            sink.UpsertListing(listing);
        }
    }
}
