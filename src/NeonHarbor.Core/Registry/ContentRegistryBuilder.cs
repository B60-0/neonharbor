using System.Collections.Generic;
using NeonHarbor.Core.Data;

namespace NeonHarbor.Core.Registry;

public sealed class ContentRegistryBuilder
{
    public ContentRegistryBuildResult Build(ContentDataSet dataSet)
    {
        var log = new ContentValidationLog();

        if (dataSet.SchemaVersion != ContentSchema.CurrentVersion)
        {
            log.Error(
                "NHREG001",
                "schemaVersion",
                $"Unsupported content schema version {dataSet.SchemaVersion}. Expected {ContentSchema.CurrentVersion}.");
        }

        var effects = RegistryIndex<EffectDef>.Build(dataSet.Effects, "effects", log);
        var additives = RegistryIndex<AdditiveDef>.Build(dataSet.Additives, "additives", log);
        var products = RegistryIndex<ProductDef>.Build(dataSet.Products, "products", log);
        var packages = RegistryIndex<PackageDef>.Build(dataSet.Packages, "packages", log);
        var customers = RegistryIndex<CustomerDef>.Build(dataSet.Customers, "customers", log);
        var brokers = RegistryIndex<BrokerDef>.Build(dataSet.Brokers, "brokers", log);
        var suppliers = RegistryIndex<SupplierDef>.Build(dataSet.Suppliers, "suppliers", log);
        var employeeRoles = RegistryIndex<EmployeeRoleDef>.Build(dataSet.EmployeeRoles, "employeeRoles", log);
        var vehicles = RegistryIndex<VehicleDef>.Build(dataSet.Vehicles, "vehicles", log);
        var properties = RegistryIndex<PropertyDef>.Build(dataSet.Properties, "properties", log);
        var businesses = RegistryIndex<BusinessDef>.Build(dataSet.Businesses, "businesses", log);
        var districts = RegistryIndex<DistrictDef>.Build(dataSet.Districts, "districts", log);
        var policeRules = RegistryIndex<PoliceRuleDef>.Build(dataSet.PoliceRules, "policeRules", log);
        var weather = RegistryIndex<WeatherDef>.Build(dataSet.Weather, "weather", log);
        var rivalEvents = RegistryIndex<RivalEventDef>.Build(dataSet.RivalEvents, "rivalEvents", log);

        ValidateRequiredFields(dataSet, log);
        ValidateReferences(dataSet, effects, additives, products, packages, districts, policeRules, weather, log);

        if (log.HasErrors)
        {
            return new ContentRegistryBuildResult(null, log);
        }

        var registry = new ContentRegistry(
            effects,
            additives,
            products,
            packages,
            customers,
            brokers,
            suppliers,
            employeeRoles,
            vehicles,
            properties,
            businesses,
            districts,
            policeRules,
            weather,
            rivalEvents);

        return new ContentRegistryBuildResult(registry, log);
    }

    private static void ValidateRequiredFields(ContentDataSet dataSet, ContentValidationLog log)
    {
        for (var i = 0; i < dataSet.Additives.Count; i++)
        {
            RequireString(dataSet.Additives[i].BaseEffectId, $"additives[{i}].baseEffectId", "Additive requires a base effect id.", log);
        }

        for (var i = 0; i < dataSet.Products.Count; i++)
        {
            RequireString(dataSet.Products[i].Family, $"products[{i}].family", "Product requires a family.", log);
            RequireString(dataSet.Products[i].DefaultQuality, $"products[{i}].defaultQuality", "Product requires a default quality.", log);
        }

        for (var i = 0; i < dataSet.Packages.Count; i++)
        {
            RequirePositive(dataSet.Packages[i].UnitCapacity, $"packages[{i}].unitCapacity", "Package unit capacity must be greater than zero.", log);
            RequirePositive(dataSet.Packages[i].StackLimit, $"packages[{i}].stackLimit", "Package stack limit must be greater than zero.", log);
        }

        for (var i = 0; i < dataSet.Customers.Count; i++)
        {
            RequireString(dataSet.Customers[i].DistrictId, $"customers[{i}].districtId", "Customer requires a district id.", log);
        }

        for (var i = 0; i < dataSet.Brokers.Count; i++)
        {
            RequireString(dataSet.Brokers[i].DistrictId, $"brokers[{i}].districtId", "Broker requires a district id.", log);
        }

        for (var i = 0; i < dataSet.Suppliers.Count; i++)
        {
            RequireString(dataSet.Suppliers[i].DistrictId, $"suppliers[{i}].districtId", "Supplier requires a district id.", log);
        }

        for (var i = 0; i < dataSet.EmployeeRoles.Count; i++)
        {
            RequireString(dataSet.EmployeeRoles[i].RoleKey, $"employeeRoles[{i}].roleKey", "Employee role requires a role key.", log);
        }

        for (var i = 0; i < dataSet.Properties.Count; i++)
        {
            RequireString(dataSet.Properties[i].DistrictId, $"properties[{i}].districtId", "Property requires a district id.", log);
        }

        for (var i = 0; i < dataSet.Businesses.Count; i++)
        {
            RequireString(dataSet.Businesses[i].DistrictId, $"businesses[{i}].districtId", "Business requires a district id.", log);
        }

        for (var i = 0; i < dataSet.Districts.Count; i++)
        {
            RequireString(dataSet.Districts[i].PoliceRuleId, $"districts[{i}].policeRuleId", "District requires a police rule id.", log);
        }

        for (var i = 0; i < dataSet.RivalEvents.Count; i++)
        {
            RequireString(dataSet.RivalEvents[i].EventType, $"rivalEvents[{i}].eventType", "Rival event requires an event type.", log);
        }
    }

    private static void ValidateReferences(
        ContentDataSet dataSet,
        RegistryIndex<EffectDef> effects,
        RegistryIndex<AdditiveDef> additives,
        RegistryIndex<ProductDef> products,
        RegistryIndex<PackageDef> packages,
        RegistryIndex<DistrictDef> districts,
        RegistryIndex<PoliceRuleDef> policeRules,
        RegistryIndex<WeatherDef> weather,
        ContentValidationLog log)
    {
        for (var i = 0; i < dataSet.Additives.Count; i++)
        {
            var additive = dataSet.Additives[i];
            RequireReference(effects, additive.BaseEffectId, $"additives[{i}].baseEffectId", "effect", log);
            for (var ruleIndex = 0; ruleIndex < additive.ReplacementRules.Count; ruleIndex++)
            {
                var rule = additive.ReplacementRules[ruleIndex];
                RequireReference(effects, rule.FromEffectId, $"additives[{i}].replacementRules[{ruleIndex}].fromEffectId", "effect", log);
                RequireReference(effects, rule.ToEffectId, $"additives[{i}].replacementRules[{ruleIndex}].toEffectId", "effect", log);
            }
        }

        for (var i = 0; i < dataSet.Products.Count; i++)
        {
            RequireReferences(effects, dataSet.Products[i].StartingEffectIds, $"products[{i}].startingEffectIds", "effect", log);
        }

        for (var i = 0; i < dataSet.Customers.Count; i++)
        {
            var customer = dataSet.Customers[i];
            RequireReference(districts, customer.DistrictId, $"customers[{i}].districtId", "district", log);
            RequireReferences(effects, customer.FavoriteEffectIds, $"customers[{i}].favoriteEffectIds", "effect", log);
            RequireReferences(effects, customer.FavoriteEffects, $"customers[{i}].favoriteEffects", "effect", log);
            RequireReferences(products, customer.ProductAffinityIds, $"customers[{i}].productAffinityIds", "product", log);
            RequireReferences(products, customer.ProductAffinities.Keys, $"customers[{i}].productAffinities", "product", log);
        }

        for (var i = 0; i < dataSet.Brokers.Count; i++)
        {
            RequireReference(districts, dataSet.Brokers[i].DistrictId, $"brokers[{i}].districtId", "district", log);
        }

        for (var i = 0; i < dataSet.Suppliers.Count; i++)
        {
            var supplier = dataSet.Suppliers[i];
            RequireReference(districts, supplier.DistrictId, $"suppliers[{i}].districtId", "district", log);
            for (var entryIndex = 0; entryIndex < supplier.Catalog.Count; entryIndex++)
            {
                ValidateCatalogReference(supplier.Catalog[entryIndex], $"suppliers[{i}].catalog[{entryIndex}]", additives, products, packages, log);
            }
        }

        for (var i = 0; i < dataSet.Properties.Count; i++)
        {
            RequireReference(districts, dataSet.Properties[i].DistrictId, $"properties[{i}].districtId", "district", log);
        }

        for (var i = 0; i < dataSet.Businesses.Count; i++)
        {
            RequireReference(districts, dataSet.Businesses[i].DistrictId, $"businesses[{i}].districtId", "district", log);
        }

        for (var i = 0; i < dataSet.Districts.Count; i++)
        {
            var district = dataSet.Districts[i];
            RequireReference(policeRules, district.PoliceRuleId, $"districts[{i}].policeRuleId", "police rule", log);
            RequireReferences(weather, district.WeatherProfileIds, $"districts[{i}].weatherProfileIds", "weather", log);
        }

        for (var i = 0; i < dataSet.RivalEvents.Count; i++)
        {
            var rivalEvent = dataSet.RivalEvents[i];
            if (!string.IsNullOrWhiteSpace(rivalEvent.DistrictId))
            {
                RequireReference(districts, rivalEvent.DistrictId, $"rivalEvents[{i}].districtId", "district", log);
            }
        }
    }

    private static void ValidateCatalogReference(
        SupplierCatalogEntryDef entry,
        string path,
        RegistryIndex<AdditiveDef> additives,
        RegistryIndex<ProductDef> products,
        RegistryIndex<PackageDef> packages,
        ContentValidationLog log)
    {
        switch (entry.DefinitionType)
        {
            case "additive":
                RequireReference(additives, entry.DefinitionId, $"{path}.definitionId", "additive", log);
                break;
            case "product":
                RequireReference(products, entry.DefinitionId, $"{path}.definitionId", "product", log);
                break;
            case "package":
                RequireReference(packages, entry.DefinitionId, $"{path}.definitionId", "package", log);
                break;
            default:
                log.Error("NHREG008", $"{path}.definitionType", $"Supplier catalog type '{entry.DefinitionType}' is unsupported. Use additive, product, or package.");
                break;
        }
    }

    private static void RequireString(string value, string path, string message, ContentValidationLog log)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            log.Error("NHREG006", path, message);
        }
    }

    private static void RequirePositive(int value, string path, string message, ContentValidationLog log)
    {
        if (value <= 0)
        {
            log.Error("NHREG006", path, message);
        }
    }

    private static void RequireReferences<TDef>(
        RegistryIndex<TDef> index,
        IEnumerable<string> ids,
        string path,
        string label,
        ContentValidationLog log)
        where TDef : IContentDef
    {
        var i = 0;
        foreach (string id in ids)
        {
            RequireReference(index, id, $"{path}[{i}]", label, log);
            i++;
        }
    }

    private static void RequireReference<TDef>(
        RegistryIndex<TDef> index,
        string id,
        string path,
        string label,
        ContentValidationLog log)
        where TDef : IContentDef
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return;
        }

        if (!index.Contains(id))
        {
            log.Error("NHREG007", path, $"Unknown {label} id '{id}'.");
        }
    }
}
