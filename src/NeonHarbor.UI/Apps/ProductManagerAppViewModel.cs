namespace NeonHarbor.UI.Apps;

public sealed class ProductManagerAppViewModel
{
    private readonly IProductListingService _service;

    public ProductManagerAppViewModel(IProductListingService service)
    {
        _service = service;
        Refresh();
    }

    public IReadOnlyList<ProductListingRow> Products { get; private set; } = Array.Empty<ProductListingRow>();

    public string? LastError { get; private set; }

    public void Refresh()
    {
        Products = _service.GetProducts()
            .OrderByDescending(product => product.IsFavorite)
            .ThenBy(product => product.Family, StringComparer.Ordinal)
            .ThenBy(product => product.VariantName, StringComparer.Ordinal)
            .ToArray();
    }

    public bool EditAskingPrice(string productInstanceId, int askingPrice)
    {
        if (!_service.TrySetAskingPrice(productInstanceId, askingPrice, out string? reason))
        {
            LastError = reason ?? "price_update_failed";
            return false;
        }

        LastError = null;
        Refresh();
        return true;
    }
}
