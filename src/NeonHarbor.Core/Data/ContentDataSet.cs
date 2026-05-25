using System.Collections.Generic;

namespace NeonHarbor.Core.Data;

public sealed class ContentDataSet
{
    public int SchemaVersion { get; set; } = ContentSchema.CurrentVersion;

    public List<EffectDef> Effects { get; set; } = new();
    public List<AdditiveDef> Additives { get; set; } = new();
    public List<ProductDef> Products { get; set; } = new();
    public List<PackageDef> Packages { get; set; } = new();
    public List<CustomerDef> Customers { get; set; } = new();
    public List<BrokerDef> Brokers { get; set; } = new();
    public List<SupplierDef> Suppliers { get; set; } = new();
    public List<EmployeeRoleDef> EmployeeRoles { get; set; } = new();
    public List<VehicleDef> Vehicles { get; set; } = new();
    public List<PropertyDef> Properties { get; set; } = new();
    public List<BusinessDef> Businesses { get; set; } = new();
    public List<DistrictDef> Districts { get; set; } = new();
    public List<PoliceRuleDef> PoliceRules { get; set; } = new();
    public List<WeatherDef> Weather { get; set; } = new();
    public List<RivalEventDef> RivalEvents { get; set; } = new();

    public void MergeFrom(ContentDataSet other)
    {
        Effects.AddRange(other.Effects);
        Additives.AddRange(other.Additives);
        Products.AddRange(other.Products);
        Packages.AddRange(other.Packages);
        Customers.AddRange(other.Customers);
        Brokers.AddRange(other.Brokers);
        Suppliers.AddRange(other.Suppliers);
        EmployeeRoles.AddRange(other.EmployeeRoles);
        Vehicles.AddRange(other.Vehicles);
        Properties.AddRange(other.Properties);
        Businesses.AddRange(other.Businesses);
        Districts.AddRange(other.Districts);
        PoliceRules.AddRange(other.PoliceRules);
        Weather.AddRange(other.Weather);
        RivalEvents.AddRange(other.RivalEvents);
    }
}
