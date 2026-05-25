using NeonHarbor.Gameplay.Shared;

namespace NeonHarbor.Gameplay.Police;

public sealed class PoliceContrabandRegistry
{
    private readonly HashSet<string> itemIds;

    public PoliceContrabandRegistry(IEnumerable<string> contrabandItemIds)
    {
        ArgumentNullException.ThrowIfNull(contrabandItemIds);
        itemIds = new HashSet<string>(StringComparer.Ordinal);

        foreach (string itemId in contrabandItemIds)
        {
            itemIds.Add(StableId.Require(itemId, nameof(contrabandItemIds)));
        }
    }

    public bool IsContraband(string itemId)
    {
        return itemIds.Contains(itemId);
    }
}

public sealed class PoliceSearchItem
{
    public PoliceSearchItem(string itemId, int quantity, string? containerId = null)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity));
        }

        ItemId = StableId.Require(itemId, nameof(itemId));
        Quantity = quantity;
        ContainerId = containerId;
    }

    public string ItemId { get; }

    public int Quantity { get; }

    public string? ContainerId { get; }

    public PoliceSearchItem WithQuantity(int quantity)
    {
        return new PoliceSearchItem(ItemId, quantity, ContainerId);
    }
}

public interface IVehicleSearchProvider
{
    IEnumerable<PoliceSearchItem> GetSearchableCargo();
}

public sealed class PoliceSearchSubject
{
    public PoliceSearchSubject(
        IEnumerable<PoliceSearchItem> bodyItems,
        string? hiddenItemId = null,
        IVehicleSearchProvider? vehicleSearchProvider = null)
    {
        ArgumentNullException.ThrowIfNull(bodyItems);

        BodyItems = bodyItems.ToArray();
        HiddenItemId = hiddenItemId is null ? null : StableId.Require(hiddenItemId, nameof(hiddenItemId));
        VehicleSearchProvider = vehicleSearchProvider;
    }

    public IReadOnlyList<PoliceSearchItem> BodyItems { get; }

    public string? HiddenItemId { get; }

    public IVehicleSearchProvider? VehicleSearchProvider { get; }
}

public sealed class PoliceSearchOptions
{
    public static readonly PoliceSearchOptions BodyOnly = new();

    public bool IncludeVehicle { get; init; }
}

public sealed class PoliceSearchResult
{
    public PoliceSearchResult(
        IEnumerable<PoliceSearchItem> foundContraband,
        PoliceSearchItem? hiddenItem,
        int fineAmount)
    {
        FoundContraband = foundContraband.ToArray();
        HiddenItem = hiddenItem;
        FineAmount = fineAmount;
    }

    public IReadOnlyList<PoliceSearchItem> FoundContraband { get; }

    public PoliceSearchItem? HiddenItem { get; }

    public int FineAmount { get; }

    public bool HasContraband => FoundContraband.Count > 0;
}

public sealed class PoliceSearchService
{
    private readonly PoliceContrabandRegistry contrabandRegistry;
    private readonly PoliceSystemConfig config;

    public PoliceSearchService(PoliceContrabandRegistry contrabandRegistry, PoliceSystemConfig? config = null)
    {
        this.contrabandRegistry = contrabandRegistry ?? throw new ArgumentNullException(nameof(contrabandRegistry));
        this.config = config ?? new PoliceSystemConfig();
    }

    public PoliceSearchResult Search(PoliceSearchSubject subject, PoliceSearchOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(subject);
        options ??= PoliceSearchOptions.BodyOnly;

        List<PoliceSearchItem> found = new();
        PoliceSearchItem? hidden = SearchBody(subject, found);

        if (options.IncludeVehicle && subject.VehicleSearchProvider is not null)
        {
            foreach (PoliceSearchItem item in subject.VehicleSearchProvider.GetSearchableCargo())
            {
                AddIfContraband(item, found);
            }
        }

        int quantityFound = found.Sum(item => item.Quantity);
        int fine = quantityFound == 0
            ? 0
            : config.BaseSearchFine + quantityFound * config.ConfiscationFinePerItem;

        return new PoliceSearchResult(found, hidden, fine);
    }

    private PoliceSearchItem? SearchBody(PoliceSearchSubject subject, List<PoliceSearchItem> found)
    {
        PoliceSearchItem? hidden = null;
        bool hiddenItemUsed = false;

        foreach (PoliceSearchItem item in subject.BodyItems)
        {
            if (!contrabandRegistry.IsContraband(item.ItemId))
            {
                continue;
            }

            int quantityFound = item.Quantity;
            if (!hiddenItemUsed && subject.HiddenItemId == item.ItemId)
            {
                hiddenItemUsed = true;
                quantityFound -= 1;
                hidden = item.WithQuantity(1);
            }

            if (quantityFound > 0)
            {
                found.Add(item.WithQuantity(quantityFound));
            }
        }

        return hidden;
    }

    private void AddIfContraband(PoliceSearchItem item, List<PoliceSearchItem> found)
    {
        if (contrabandRegistry.IsContraband(item.ItemId))
        {
            found.Add(item);
        }
    }
}
