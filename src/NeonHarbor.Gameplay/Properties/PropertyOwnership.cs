using NeonHarbor.Core.Contracts;

namespace NeonHarbor.Gameplay.Properties;

public interface IPropertyPurchaseContext
{
    int AccountBalance { get; }

    bool IsDistrictUnlocked(string districtId);

    bool TrySpendAccount(int amount);
}

public sealed class PropertyWallet : IPropertyPurchaseContext
{
    private readonly HashSet<string> unlockedDistricts = new(StringComparer.Ordinal);

    public PropertyWallet(int accountBalance, IEnumerable<string>? unlockedDistrictIds = null)
    {
        AccountBalance = accountBalance;

        foreach (string districtId in unlockedDistrictIds ?? Array.Empty<string>())
        {
            unlockedDistricts.Add(districtId);
        }
    }

    public int AccountBalance { get; private set; }

    public bool IsDistrictUnlocked(string districtId)
    {
        return string.IsNullOrWhiteSpace(districtId) || unlockedDistricts.Contains(districtId);
    }

    public bool TrySpendAccount(int amount)
    {
        if (amount < 0 || AccountBalance < amount)
        {
            return false;
        }

        AccountBalance -= amount;
        return true;
    }
}

public sealed record PropertyPurchaseResult(bool Success, string? Reason = null)
{
    public static PropertyPurchaseResult Ok() => new(true);

    public static PropertyPurchaseResult Fail(string reason) => new(false, reason);
}

public sealed class PropertyPurchaseService
{
    private readonly PropertyCatalog catalog;

    public PropertyPurchaseService(PropertyCatalog catalog)
    {
        this.catalog = catalog;
    }

    public PropertyPurchaseResult TryPurchase(PropertyPortfolio portfolio, StableId propertyId, IPropertyPurchaseContext context)
    {
        if (!catalog.TryGet(propertyId, out PropertyDefinition? definition))
        {
            return PropertyPurchaseResult.Fail("property_unknown");
        }

        if (portfolio.IsOwned(propertyId.Value))
        {
            return PropertyPurchaseResult.Fail("already_owned");
        }

        if (!context.IsDistrictUnlocked(definition!.DistrictId))
        {
            return PropertyPurchaseResult.Fail("district_locked");
        }

        if (context.AccountBalance < definition.Price)
        {
            return PropertyPurchaseResult.Fail("insufficient_account_balance");
        }

        if (!context.TrySpendAccount(definition.Price))
        {
            return PropertyPurchaseResult.Fail("spend_failed");
        }

        portfolio.AddOwned(propertyId.Value);
        return PropertyPurchaseResult.Ok();
    }
}

public sealed class PropertyPortfolio
{
    private readonly Dictionary<string, OwnedPropertyState> ownedProperties = new(StringComparer.Ordinal);

    public IReadOnlyDictionary<string, OwnedPropertyState> OwnedProperties => ownedProperties;

    public bool IsOwned(string propertyId)
    {
        return ownedProperties.ContainsKey(propertyId);
    }

    public bool TryGetOwned(string propertyId, out OwnedPropertyState? state)
    {
        return ownedProperties.TryGetValue(propertyId, out state);
    }

    public OwnedPropertyState AddOwned(string propertyId)
    {
        if (!ownedProperties.TryGetValue(propertyId, out OwnedPropertyState? state))
        {
            state = new OwnedPropertyState(propertyId);
            ownedProperties.Add(propertyId, state);
        }

        return state;
    }

    public PropertyPortfolioSnapshot ToSnapshot()
    {
        return new PropertyPortfolioSnapshot
        {
            OwnedProperties = ownedProperties.Values
                .Select(property => new OwnedPropertySnapshot
                {
                    PropertyId = property.PropertyId,
                    PlacedObjects = property.PlacedObjects
                        .Select(placed => new PlacedBuildObjectSnapshot
                        {
                            PlacedObjectId = placed.PlacedObjectId,
                            ObjectDefinitionId = placed.ObjectDefinitionId,
                            X = placed.Position.X,
                            Y = placed.Position.Y,
                            RotationDegrees = placed.RotationDegrees
                        })
                        .ToList()
                })
                .ToList()
        };
    }

    public static PropertyPortfolio FromSnapshot(PropertyPortfolioSnapshot snapshot)
    {
        var portfolio = new PropertyPortfolio();

        foreach (OwnedPropertySnapshot owned in snapshot.OwnedProperties)
        {
            OwnedPropertyState state = portfolio.AddOwned(owned.PropertyId);
            foreach (PlacedBuildObjectSnapshot placed in owned.PlacedObjects)
            {
                state.PlacedObjects.Add(new PlacedBuildObjectState(
                    placed.PlacedObjectId,
                    placed.ObjectDefinitionId,
                    new GridPosition(placed.X, placed.Y),
                    placed.RotationDegrees));
            }
        }

        return portfolio;
    }
}

public sealed class OwnedPropertyState
{
    public OwnedPropertyState(string propertyId)
    {
        PropertyId = propertyId;
    }

    public string PropertyId { get; }

    public List<PlacedBuildObjectState> PlacedObjects { get; } = new();
}

public sealed record GridPosition(int X, int Y);

public sealed class PlacedBuildObjectState
{
    public PlacedBuildObjectState(string placedObjectId, string objectDefinitionId, GridPosition position, int rotationDegrees)
    {
        PlacedObjectId = string.IsNullOrWhiteSpace(placedObjectId) ? Guid.NewGuid().ToString("N") : placedObjectId;
        ObjectDefinitionId = objectDefinitionId;
        Position = position;
        RotationDegrees = BuildRotation.NormalizeDegrees(rotationDegrees);
    }

    public string PlacedObjectId { get; }

    public string ObjectDefinitionId { get; }

    public GridPosition Position { get; set; }

    public int RotationDegrees { get; set; }
}

public sealed class PropertyPortfolioSnapshot
{
    public int SchemaVersion { get; init; } = 1;

    public List<OwnedPropertySnapshot> OwnedProperties { get; init; } = new();
}

public sealed class OwnedPropertySnapshot
{
    public string PropertyId { get; init; } = string.Empty;

    public List<PlacedBuildObjectSnapshot> PlacedObjects { get; init; } = new();
}

public sealed class PlacedBuildObjectSnapshot
{
    public string PlacedObjectId { get; init; } = string.Empty;

    public string ObjectDefinitionId { get; init; } = string.Empty;

    public int X { get; init; }

    public int Y { get; init; }

    public int RotationDegrees { get; init; }
}

public static class BuildRotation
{
    public const int North = 0;
    public const int East = 90;
    public const int South = 180;
    public const int West = 270;

    public static int NormalizeDegrees(int degrees)
    {
        int normalized = degrees % 360;
        if (normalized < 0)
        {
            normalized += 360;
        }

        return normalized switch
        {
            0 or 90 or 180 or 270 => normalized,
            _ => throw new ArgumentOutOfRangeException(nameof(degrees), "Rotation must be 0, 90, 180, or 270 degrees.")
        };
    }
}
