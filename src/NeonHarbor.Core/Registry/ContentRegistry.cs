using NeonHarbor.Core.Data;

namespace NeonHarbor.Core.Registry;

public sealed class ContentRegistry
{
    internal ContentRegistry(
        RegistryIndex<EffectDef> effects,
        RegistryIndex<AdditiveDef> additives,
        RegistryIndex<ProductDef> products,
        RegistryIndex<PackageDef> packages,
        RegistryIndex<CustomerDef> customers,
        RegistryIndex<BrokerDef> brokers,
        RegistryIndex<SupplierDef> suppliers,
        RegistryIndex<EmployeeRoleDef> employeeRoles,
        RegistryIndex<VehicleDef> vehicles,
        RegistryIndex<PropertyDef> properties,
        RegistryIndex<BusinessDef> businesses,
        RegistryIndex<DistrictDef> districts,
        RegistryIndex<PoliceRuleDef> policeRules,
        RegistryIndex<WeatherDef> weather,
        RegistryIndex<RivalEventDef> rivalEvents)
    {
        Effects = effects;
        Additives = additives;
        Products = products;
        Packages = packages;
        Customers = customers;
        Brokers = brokers;
        Suppliers = suppliers;
        EmployeeRoles = employeeRoles;
        Vehicles = vehicles;
        Properties = properties;
        Businesses = businesses;
        Districts = districts;
        PoliceRules = policeRules;
        Weather = weather;
        RivalEvents = rivalEvents;
    }

    public RegistryIndex<EffectDef> Effects { get; }
    public RegistryIndex<AdditiveDef> Additives { get; }
    public RegistryIndex<ProductDef> Products { get; }
    public RegistryIndex<PackageDef> Packages { get; }
    public RegistryIndex<CustomerDef> Customers { get; }
    public RegistryIndex<BrokerDef> Brokers { get; }
    public RegistryIndex<SupplierDef> Suppliers { get; }
    public RegistryIndex<EmployeeRoleDef> EmployeeRoles { get; }
    public RegistryIndex<VehicleDef> Vehicles { get; }
    public RegistryIndex<PropertyDef> Properties { get; }
    public RegistryIndex<BusinessDef> Businesses { get; }
    public RegistryIndex<DistrictDef> Districts { get; }
    public RegistryIndex<PoliceRuleDef> PoliceRules { get; }
    public RegistryIndex<WeatherDef> Weather { get; }
    public RegistryIndex<RivalEventDef> RivalEvents { get; }
}
