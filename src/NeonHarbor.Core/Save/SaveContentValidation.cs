using System;
using System.Collections.Generic;
using System.Linq;

namespace NeonHarbor.Core.Save;

public interface ISaveContentCatalog
{
    bool Contains(SaveContentKind kind, string stableId);
}

public sealed class PermissiveSaveContentCatalog : ISaveContentCatalog
{
    public static PermissiveSaveContentCatalog Instance { get; } = new();

    private PermissiveSaveContentCatalog()
    {
    }

    public bool Contains(SaveContentKind kind, string stableId)
    {
        return true;
    }
}

public sealed class SetSaveContentCatalog : ISaveContentCatalog
{
    private readonly HashSet<(SaveContentKind Kind, string StableId)> _knownIds;

    public SetSaveContentCatalog(IEnumerable<(SaveContentKind Kind, string StableId)> knownIds)
    {
        _knownIds = knownIds
            .Where(entry => !string.IsNullOrWhiteSpace(entry.StableId))
            .ToHashSet();
    }

    public bool Contains(SaveContentKind kind, string stableId)
    {
        return _knownIds.Contains((kind, stableId));
    }
}

public sealed class SaveContentValidator
{
    private readonly ISaveContentCatalog _catalog;

    public SaveContentValidator(ISaveContentCatalog catalog)
    {
        _catalog = catalog;
    }

    public SaveContentValidationReport Validate(SaveGame saveGame)
    {
        if (saveGame is null)
        {
            throw new ArgumentNullException(nameof(saveGame));
        }

        var report = new SaveContentValidationReport();

        Check(report, SaveContentKind.District, saveGame.Player.CurrentDistrictId, "player.currentDistrictId");
        Check(report, SaveContentKind.Property, saveGame.Player.CurrentPropertyId, "player.currentPropertyId");
        Check(report, SaveContentKind.RankBand, saveGame.Rank.RankBandId, "rank.rankBandId");

        for (var containerNumber = 0; containerNumber < saveGame.Inventory.Containers.Count; containerNumber++)
        {
            var container = saveGame.Inventory.Containers[containerNumber];
            var containerPath = $"inventory.containers[{containerNumber}]";
            Check(report, SaveContentKind.Location, container.LocationStableId, $"{containerPath}.locationStableId");

            for (var stackNumber = 0; stackNumber < container.Stacks.Count; stackNumber++)
            {
                var stack = container.Stacks[stackNumber];
                var stackPath = $"{containerPath}.stacks[{stackNumber}]";
                Check(report, SaveContentKind.Item, stack.ItemId, $"{stackPath}.itemId");
                CheckProductMetadata(report, stack.ProductMetadata, $"{stackPath}.productMetadata");
            }
        }

        for (var number = 0; number < saveGame.KnownProducts.Products.Count; number++)
        {
            var product = saveGame.KnownProducts.Products[number];
            var path = $"knownProducts.products[{number}]";
            Check(report, SaveContentKind.Product, product.ProductId, $"{path}.productId");
            CheckMany(report, SaveContentKind.Effect, product.EffectIds, $"{path}.effectIds");
            CheckMany(report, SaveContentKind.Additive, product.AdditiveHistoryIds, $"{path}.additiveHistoryIds");
        }

        for (var number = 0; number < saveGame.Customers.Entries.Count; number++)
        {
            var customer = saveGame.Customers.Entries[number];
            Check(report, SaveContentKind.Customer, customer.CustomerId, $"customers.entries[{number}].customerId");
            Check(report, SaveContentKind.Broker, customer.AssignedBrokerId, $"customers.entries[{number}].assignedBrokerId");
        }

        for (var number = 0; number < saveGame.Brokers.Entries.Count; number++)
        {
            var broker = saveGame.Brokers.Entries[number];
            var path = $"brokers.entries[{number}]";
            Check(report, SaveContentKind.Broker, broker.BrokerId, $"{path}.brokerId");
            CheckMany(report, SaveContentKind.Customer, broker.AssignedCustomerIds, $"{path}.assignedCustomerIds");
        }

        for (var number = 0; number < saveGame.Employees.Entries.Count; number++)
        {
            var employee = saveGame.Employees.Entries[number];
            var path = $"employees.entries[{number}]";
            Check(report, SaveContentKind.Employee, employee.RoleId, $"{path}.roleId");
            Check(report, SaveContentKind.Property, employee.PropertyId, $"{path}.propertyId");
        }

        for (var number = 0; number < saveGame.Suppliers.Entries.Count; number++)
        {
            var supplier = saveGame.Suppliers.Entries[number];
            var path = $"suppliers.entries[{number}]";
            Check(report, SaveContentKind.Supplier, supplier.SupplierId, $"{path}.supplierId");
            for (var orderNumber = 0; orderNumber < supplier.Orders.Count; orderNumber++)
            {
                var order = supplier.Orders[orderNumber];
                var orderPath = $"{path}.orders[{orderNumber}]";
                Check(report, SaveContentKind.Location, order.DeadDropId, $"{orderPath}.deadDropId");
                for (var itemNumber = 0; itemNumber < order.Items.Count; itemNumber++)
                {
                    var item = order.Items[itemNumber];
                    var itemPath = $"{orderPath}.items[{itemNumber}]";
                    Check(report, SaveContentKind.Item, item.ItemId, $"{itemPath}.itemId");
                    CheckProductMetadata(report, item.ProductMetadata, $"{itemPath}.productMetadata");
                }
            }
        }

        for (var number = 0; number < saveGame.Properties.Entries.Count; number++)
        {
            var property = saveGame.Properties.Entries[number];
            var path = $"properties.entries[{number}]";
            Check(report, SaveContentKind.Property, property.PropertyId, $"{path}.propertyId");
            for (var objectNumber = 0; objectNumber < property.PlacedObjects.Count; objectNumber++)
            {
                var placedObject = property.PlacedObjects[objectNumber];
                var objectPath = $"{path}.placedObjects[{objectNumber}]";
                Check(report, SaveContentKind.PlacedObject, placedObject.DefinitionId, $"{objectPath}.definitionId");
            }
        }

        for (var number = 0; number < saveGame.Businesses.Entries.Count; number++)
        {
            var business = saveGame.Businesses.Entries[number];
            var path = $"businesses.entries[{number}]";
            Check(report, SaveContentKind.Business, business.BusinessId, $"{path}.businessId");
        }

        for (var number = 0; number < saveGame.Vehicles.Entries.Count; number++)
        {
            var vehicle = saveGame.Vehicles.Entries[number];
            var path = $"vehicles.entries[{number}]";
            Check(report, SaveContentKind.Vehicle, vehicle.VehicleId, $"{path}.vehicleId");
            Check(report, SaveContentKind.Location, vehicle.ParkingLocationId, $"{path}.parkingLocationId");
        }

        CheckMany(report, SaveContentKind.Checkpoint, saveGame.Police.ActiveCheckpointIds, "police.activeCheckpointIds");
        Check(report, SaveContentKind.Weather, saveGame.Weather.WeatherId, "weather.weatherId");
        Check(report, SaveContentKind.RivalFaction, saveGame.RivalFaction.FactionId, "rivalFaction.factionId");

        for (var number = 0; number < saveGame.RivalFaction.DistrictInfluence.Count; number++)
        {
            Check(report, SaveContentKind.District, saveGame.RivalFaction.DistrictInfluence[number].DistrictId, $"rivalFaction.districtInfluence[{number}].districtId");
        }

        for (var number = 0; number < saveGame.RivalFaction.PendingEvents.Count; number++)
        {
            var pendingEvent = saveGame.RivalFaction.PendingEvents[number];
            var path = $"rivalFaction.pendingEvents[{number}]";
            Check(report, SaveContentKind.RivalEvent, pendingEvent.EventDefId, $"{path}.eventDefId");
            Check(report, SaveContentKind.District, pendingEvent.DistrictId, $"{path}.districtId");
        }

        return report;
    }

    private void CheckProductMetadata(SaveContentValidationReport report, ProductItemMetadataSaveState? metadata, string path)
    {
        if (metadata is null)
        {
            return;
        }

        Check(report, SaveContentKind.Product, metadata.ProductId, $"{path}.productId");
        Check(report, SaveContentKind.Package, metadata.PackageId, $"{path}.packageId");
        CheckMany(report, SaveContentKind.Effect, metadata.EffectIds, $"{path}.effectIds");
        CheckMany(report, SaveContentKind.Additive, metadata.AdditiveHistoryIds, $"{path}.additiveHistoryIds");
    }

    private void CheckMany(SaveContentValidationReport report, SaveContentKind kind, IEnumerable<string> stableIds, string path)
    {
        var number = 0;
        foreach (var stableId in stableIds)
        {
            Check(report, kind, stableId, $"{path}[{number}]");
            number++;
        }
    }

    private void Check(SaveContentValidationReport report, SaveContentKind kind, string stableId, string path)
    {
        if (string.IsNullOrWhiteSpace(stableId))
        {
            return;
        }

        if (!_catalog.Contains(kind, stableId))
        {
            report.AddMissing(kind, stableId, path);
        }
    }
}

public sealed class SaveContentValidationReport
{
    private readonly List<MissingContentReference> _missingReferences = new();

    public IReadOnlyList<MissingContentReference> MissingReferences => _missingReferences;
    public bool HasMissingContent => _missingReferences.Count > 0;

    public void AddMissing(SaveContentKind kind, string stableId, string path)
    {
        if (_missingReferences.Any(existing =>
                existing.Kind == kind &&
                existing.StableId == stableId &&
                existing.Path == path))
        {
            return;
        }

        _missingReferences.Add(new MissingContentReference
        {
            Kind = kind,
            StableId = stableId,
            Path = path
        });
    }
}
