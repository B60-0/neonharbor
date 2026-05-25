namespace NeonHarbor.Gameplay.Products;

public sealed record ProductSalesListing(
    string ProductId,
    string VariantId,
    string DisplayName,
    int AskingPrice,
    bool IsListed,
    bool IsFavorite);

public interface IProductListingSink
{
    void UpsertListing(ProductSalesListing listing);
}

public interface IDirectSalesProductListingSink : IProductListingSink
{
}

public interface IBrokerProductListingSink : IProductListingSink
{
}
