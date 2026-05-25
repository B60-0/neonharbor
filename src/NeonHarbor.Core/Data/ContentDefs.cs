using System.Collections.Generic;

namespace NeonHarbor.Core.Data;

public sealed class EffectDef : IContentDef
{
    public string Id { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public int ValueModifier { get; set; }
    public int RiskModifier { get; set; }
    public List<string> Tags { get; set; } = new();
}

public sealed class AdditiveDef : IContentDef
{
    public string Id { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public int Cost { get; set; }
    public string UnlockId { get; set; } = string.Empty;
    public string BaseEffectId { get; set; } = string.Empty;
    public List<EffectReplacementRuleDef> ReplacementRules { get; set; } = new();
    public List<string> Tags { get; set; } = new();
}

public sealed class EffectReplacementRuleDef
{
    public string FromEffectId { get; set; } = string.Empty;
    public string ToEffectId { get; set; } = string.Empty;
}

public sealed class ProductDef : IContentDef
{
    public string Id { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string Family { get; set; } = string.Empty;
    public int BaseValue { get; set; }
    public string DefaultQuality { get; set; } = string.Empty;
    public string UnlockId { get; set; } = string.Empty;
    public List<string> StartingEffectIds { get; set; } = new();
}

public sealed class PackageDef : IContentDef
{
    public string Id { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public int UnitCapacity { get; set; }
    public int StackLimit { get; set; }
    public string UnlockId { get; set; } = string.Empty;
}

public sealed class CustomerDef : IContentDef
{
    public string Id { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string DistrictId { get; set; } = string.Empty;
    public string MinQuality { get; set; } = string.Empty;
    public string Standard { get; set; } = string.Empty;
    public List<string> FavoriteEffectIds { get; set; } = new();
    public List<string> FavoriteEffects { get; set; } = new();
    public List<string> ProductAffinityIds { get; set; } = new();
    public Dictionary<string, double> ProductAffinities { get; set; } = new();
    public int BaseBudget { get; set; }
    public int MinOrdersPerWeek { get; set; }
    public int MaxOrdersPerWeek { get; set; }
    public string OrderTime { get; set; } = string.Empty;
    public string PreferredDay { get; set; } = string.Empty;
    public double PoliceCallChance { get; set; }
    public double CallPoliceChance { get; set; }
    public double Relationship { get; set; }
    public double Dependence { get; set; }
}

public sealed class BrokerDef : IContentDef
{
    public string Id { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string DistrictId { get; set; } = string.Empty;
    public int HireCost { get; set; }
    public double RevenueCut { get; set; }
    public int InventorySlots { get; set; }
    public int CustomerCap { get; set; }
}

public sealed class SupplierDef : IContentDef
{
    public string Id { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string DistrictId { get; set; } = string.Empty;
    public int MaxItemsPerOrder { get; set; }
    public List<SupplierCatalogEntryDef> Catalog { get; set; } = new();
}

public sealed class SupplierCatalogEntryDef
{
    public string DefinitionType { get; set; } = string.Empty;
    public string DefinitionId { get; set; } = string.Empty;
    public int Price { get; set; }
}

public sealed class EmployeeRoleDef : IContentDef
{
    public string Id { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string RoleKey { get; set; } = string.Empty;
    public int BaseDailyWage { get; set; }
    public List<string> SupportedStationTags { get; set; } = new();
}

public sealed class VehicleDef : IContentDef
{
    public string Id { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public int Price { get; set; }
    public int CargoSlots { get; set; }
    public int SpeedRating { get; set; }
    public double TopSpeed { get; set; }
    public double Acceleration { get; set; }
    public string SpawnLocationId { get; set; } = string.Empty;
    public string DefaultParkingLocationId { get; set; } = string.Empty;
}

public sealed class PropertyDef : IContentDef
{
    public string Id { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string DistrictId { get; set; } = string.Empty;
    public int Price { get; set; }
    public int BuildableWidth { get; set; }
    public int BuildableDepth { get; set; }
    public int LoadingBays { get; set; }
    public int EmployeeCap { get; set; }
    public double BaseTemperature { get; set; }
    public bool HasWater { get; set; }
    public bool HasPower { get; set; }
    public List<string> SupportedFeatures { get; set; } = new();
}

public sealed class BusinessDef : IContentDef
{
    public string Id { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string DistrictId { get; set; } = string.Empty;
    public int Price { get; set; }
    public int BuildableWidth { get; set; }
    public int BuildableDepth { get; set; }
    public int MaxLaunderingAmount { get; set; }
    public int ProcessingMinutes { get; set; } = 24 * 60;
    public int EmployeeCap { get; set; }
    public int EmployeeCapacity { get; set; }
}

public sealed class DistrictDef : IContentDef
{
    public string Id { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string UnlockId { get; set; } = string.Empty;
    public string PoliceRuleId { get; set; } = string.Empty;
    public int StartingRivalInfluence { get; set; }
    public List<string> WeatherProfileIds { get; set; } = new();
}

public sealed class PoliceRuleDef : IContentDef
{
    public string Id { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public double PatrolDensity { get; set; }
    public int CurfewStartHour { get; set; }
    public int CurfewEndHour { get; set; }
    public List<string> CheckpointScheduleIds { get; set; } = new();
}

public sealed class WeatherDef : IContentDef
{
    public string Id { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public double VisibilityMultiplier { get; set; } = 1;
    public double SalesModifier { get; set; } = 1;
    public double PoliceVisibilityModifier { get; set; } = 1;
}

public sealed class RivalEventDef : IContentDef
{
    public string Id { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string EventType { get; set; } = string.Empty;
    public string DistrictId { get; set; } = string.Empty;
    public string MinRivalState { get; set; } = string.Empty;
    public int Weight { get; set; }
}
