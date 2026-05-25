using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace NeonHarbor.Core.Save;

public sealed class SaveGame
{
    public const int CurrentSchemaVersion = 1;

    public int SchemaVersion { get; set; } = CurrentSchemaVersion;
    public string SaveId { get; set; } = Guid.NewGuid().ToString("N");
    public string Slot { get; set; } = "autosave";
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset SavedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public PlayerSaveState Player { get; set; } = new();
    public InventorySaveState Inventory { get; set; } = new();
    public MoneySaveState Money { get; set; } = new();
    public RankSaveState Rank { get; set; } = new();
    public KnownProductsSaveState KnownProducts { get; set; } = new();
    public CustomersSaveState Customers { get; set; } = new();
    public BrokersSaveState Brokers { get; set; } = new();
    public EmployeesSaveState Employees { get; set; } = new();
    public SuppliersSaveState Suppliers { get; set; } = new();
    public PropertiesSaveState Properties { get; set; } = new();
    public QuestsSaveState Quests { get; set; } = new();
    public BusinessesSaveState Businesses { get; set; } = new();
    public VehiclesSaveState Vehicles { get; set; } = new();
    public PoliceSaveState Police { get; set; } = new();
    public WeatherSaveState Weather { get; set; } = new();
    public RivalFactionSaveState RivalFaction { get; set; } = new();
    public WorldTimeSaveState WorldTime { get; set; } = new();
    public List<SaveMigrationRecord> MigrationHistory { get; set; } = new();
    public List<MissingContentReference> MissingContent { get; set; } = new();
}

public sealed class PlayerSaveState
{
    public string PlayerId { get; set; } = "player_primary";
    public string CurrentDistrictId { get; set; } = "district_rust_quay";
    public string CurrentPropertyId { get; set; } = string.Empty;
    public SerializableVector3 Position { get; set; } = new();
    public SerializableVector3 RotationEuler { get; set; } = new();
    public string ActiveVehicleInstanceId { get; set; } = string.Empty;
}

public sealed class SerializableVector3
{
    public float X { get; set; }
    public float Y { get; set; }
    public float Z { get; set; }
}

public sealed class InventorySaveState
{
    public List<InventoryContainerSaveState> Containers { get; set; } = new();
}

public sealed class InventoryContainerSaveState
{
    public string ContainerId { get; set; } = string.Empty;
    public string OwnerStableId { get; set; } = string.Empty;
    public string LocationStableId { get; set; } = string.Empty;
    public int SlotCount { get; set; }
    public List<ItemStackSaveState> Stacks { get; set; } = new();
}

public sealed class ItemStackSaveState
{
    public string StackId { get; set; } = Guid.NewGuid().ToString("N");
    public string SlotId { get; set; } = string.Empty;
    public string ItemId { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public ProductItemMetadataSaveState? ProductMetadata { get; set; }
    public Dictionary<string, string> CustomMetadata { get; set; } = new();
}

public sealed class ProductItemMetadataSaveState
{
    public string ProductId { get; set; } = string.Empty;
    public string VariantId { get; set; } = string.Empty;
    public string VariantName { get; set; } = string.Empty;
    public string PackageId { get; set; } = string.Empty;
    public float Quality { get; set; }
    public int UnitCount { get; set; }
    public int Value { get; set; }
    public int Risk { get; set; }
    public List<string> EffectIds { get; set; } = new();
    public List<string> AdditiveHistoryIds { get; set; } = new();
    public long CreatedAtWorldMinute { get; set; }
}

public sealed class MoneySaveState
{
    public int Cash { get; set; }
    public int AccountBalance { get; set; }
    public int WeeklyDepositCap { get; set; }
    public int DepositedThisWeek { get; set; }
    public int LaunderingInProcess { get; set; }
}

public sealed class RankSaveState
{
    public string RankBandId { get; set; } = "rank_drifter";
    public int Tier { get; set; } = 1;
    public int Xp { get; set; }
    public List<string> UnlockIds { get; set; } = new();
}

public sealed class KnownProductsSaveState
{
    public List<KnownProductSaveState> Products { get; set; } = new();
}

public sealed class KnownProductSaveState
{
    public string ProductId { get; set; } = string.Empty;
    public string VariantId { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public float Quality { get; set; }
    public int SuggestedPrice { get; set; }
    public int AskingPrice { get; set; }
    public int Risk { get; set; }
    public bool IsListed { get; set; }
    public bool IsFavorite { get; set; }
    public long CreatedAtWorldMinute { get; set; }
    public List<string> EffectIds { get; set; } = new();
    public List<string> AdditiveHistoryIds { get; set; } = new();
}

public sealed class CustomersSaveState
{
    public List<CustomerSaveState> Entries { get; set; } = new();
}

public sealed class CustomerSaveState
{
    public string CustomerId { get; set; } = string.Empty;
    public bool IsKnown { get; set; }
    public bool IsUnlocked { get; set; }
    public int Relationship { get; set; }
    public int Dependence { get; set; }
    public long NextOrderWorldMinute { get; set; }
    public string AssignedBrokerId { get; set; } = string.Empty;
}

public sealed class BrokersSaveState
{
    public List<BrokerSaveState> Entries { get; set; } = new();
}

public sealed class BrokerSaveState
{
    public string BrokerId { get; set; } = string.Empty;
    public bool IsHired { get; set; }
    public int StoredCash { get; set; }
    public string InventoryContainerId { get; set; } = string.Empty;
    public List<string> AssignedCustomerIds { get; set; } = new();
}

public sealed class EmployeesSaveState
{
    public List<EmployeeSaveState> Entries { get; set; } = new();
}

public sealed class EmployeeSaveState
{
    public string EmployeeId { get; set; } = string.Empty;
    public string RoleId { get; set; } = string.Empty;
    public string PropertyId { get; set; } = string.Empty;
    public int DailyWage { get; set; }
    public int PaidThroughDay { get; set; }
    public List<string> AssignedStationIds { get; set; } = new();
    public List<EmployeeRouteSaveState> AssignedRoutes { get; set; } = new();
    public string VisibleErrorReason { get; set; } = string.Empty;
}

public sealed class EmployeeRouteSaveState
{
    public string RouteId { get; set; } = string.Empty;
    public string PropertyId { get; set; } = string.Empty;
    public string SourceEndpointId { get; set; } = string.Empty;
    public string SourceEndpointKind { get; set; } = string.Empty;
    public string DestinationEndpointId { get; set; } = string.Empty;
    public string DestinationEndpointKind { get; set; } = string.Empty;
    public int Priority { get; set; }
    public string ItemId { get; set; } = string.Empty;
    public int MaxQuantity { get; set; }
}

public sealed class SuppliersSaveState
{
    public List<SupplierSaveState> Entries { get; set; } = new();
}

public sealed class SupplierSaveState
{
    public string SupplierId { get; set; } = string.Empty;
    public bool IsKnown { get; set; }
    public bool IsUnlocked { get; set; }
    public int Relationship { get; set; }
    public int Debt { get; set; }
    public List<SupplierOrderSaveState> Orders { get; set; } = new();
}

public sealed class SupplierOrderSaveState
{
    public string OrderId { get; set; } = Guid.NewGuid().ToString("N");
    public string DeadDropId { get; set; } = string.Empty;
    public long ReadyAtWorldMinute { get; set; }
    public bool IsCollected { get; set; }
    public List<ItemStackSaveState> Items { get; set; } = new();
}

public sealed class PropertiesSaveState
{
    public List<PropertySaveState> Entries { get; set; } = new();
}

public sealed class QuestsSaveState
{
    public int SchemaVersion { get; set; } = 1;
    public List<QuestEntrySaveState> Entries { get; set; } = new();
}

public sealed class QuestEntrySaveState
{
    public string QuestId { get; set; } = string.Empty;
    public bool IsStarted { get; set; }
    public bool IsCompleted { get; set; }
    public int CurrentStepIndex { get; set; }
    public List<string> CompletedStepIds { get; set; } = new();
    public List<QuestSignalCountSaveState> SignalCounts { get; set; } = new();
    public List<string> GrantedRewardIds { get; set; } = new();
}

public sealed class QuestSignalCountSaveState
{
    public string SignalId { get; set; } = string.Empty;
    public int Count { get; set; }
}

public sealed class PropertySaveState
{
    public string PropertyId { get; set; } = string.Empty;
    public bool IsOwned { get; set; }
    public bool HasPower { get; set; }
    public bool HasWater { get; set; }
    public List<PlacedObjectSaveState> PlacedObjects { get; set; } = new();
}

public sealed class PlacedObjectSaveState
{
    public string ObjectInstanceId { get; set; } = Guid.NewGuid().ToString("N");
    public string DefinitionId { get; set; } = string.Empty;
    public string AnchorId { get; set; } = string.Empty;
    public SerializableVector3 Position { get; set; } = new();
    public SerializableVector3 RotationEuler { get; set; } = new();
    public string LinkedContainerId { get; set; } = string.Empty;
    public string LinkedStationId { get; set; } = string.Empty;
}

public sealed class BusinessesSaveState
{
    public List<BusinessSaveState> Entries { get; set; } = new();
}

public sealed class BusinessSaveState
{
    public string BusinessId { get; set; } = string.Empty;
    public bool IsOwned { get; set; }
    public int PendingLaunderingAmount { get; set; }
    public long LaunderingReadyAtWorldMinute { get; set; }
    public string StorageContainerId { get; set; } = string.Empty;
    public List<LaunderingBatchSaveState> LaunderingQueue { get; set; } = new();
}

public sealed class LaunderingBatchSaveState
{
    public string BatchId { get; set; } = string.Empty;
    public int Amount { get; set; }
    public long StartedAtWorldMinute { get; set; }
    public long CompletesAtWorldMinute { get; set; }
}

public sealed class VehiclesSaveState
{
    public List<VehicleSaveState> Entries { get; set; } = new();
}

public sealed class VehicleSaveState
{
    public string VehicleInstanceId { get; set; } = Guid.NewGuid().ToString("N");
    public string VehicleId { get; set; } = string.Empty;
    public bool IsOwned { get; set; }
    public string ParkingLocationId { get; set; } = string.Empty;
    public SerializableVector3 Position { get; set; } = new();
    public SerializableVector3 RotationEuler { get; set; } = new();
    public string TrunkContainerId { get; set; } = string.Empty;
}

public sealed class PoliceSaveState
{
    public string State { get; set; } = "none";
    public int WantedLevel { get; set; }
    public int Suspicion { get; set; }
    public long EvasionEndsAtWorldMinute { get; set; }
    public List<string> ActiveCheckpointIds { get; set; } = new();
}

public sealed class WeatherSaveState
{
    public string WeatherId { get; set; } = "weather_clear";
    public long StartedAtWorldMinute { get; set; }
    public long NextTransitionWorldMinute { get; set; }
    public int Seed { get; set; }
    public int TransitionCount { get; set; }
}

public sealed class RivalFactionSaveState
{
    public string FactionId { get; set; } = "rival_blacklight_syndicate";
    public string State { get; set; } = "dormant";
    public long TributeDueWorldMinute { get; set; }
    public List<DistrictInfluenceSaveState> DistrictInfluence { get; set; } = new();
    public List<RivalEventSaveState> PendingEvents { get; set; } = new();
}

public sealed class DistrictInfluenceSaveState
{
    public string DistrictId { get; set; } = string.Empty;
    public int Influence { get; set; }
}

public sealed class RivalEventSaveState
{
    public string EventId { get; set; } = Guid.NewGuid().ToString("N");
    public string EventDefId { get; set; } = string.Empty;
    public string DistrictId { get; set; } = string.Empty;
    public long ScheduledWorldMinute { get; set; }
}

public sealed class WorldTimeSaveState
{
    public long WorldMinute { get; set; }
    public int Day { get; set; } = 1;
    public int Week { get; set; } = 1;
    public int MinuteOfDay { get; set; } = 8 * 60;
    public float TimeScale { get; set; } = 1f;
}

public sealed class SaveMigrationRecord
{
    public int FromVersion { get; set; }
    public int ToVersion { get; set; }
    public DateTimeOffset MigratedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public string MigrationId { get; set; } = string.Empty;
}

public enum SaveContentKind
{
    Item,
    Product,
    Package,
    Effect,
    Additive,
    Customer,
    Broker,
    Supplier,
    Property,
    PlacedObject,
    Business,
    Vehicle,
    Weather,
    Checkpoint,
    RivalFaction,
    RivalEvent,
    District,
    RankBand,
    Container,
    Location,
    Employee
}

public sealed class MissingContentReference
{
    public SaveContentKind Kind { get; set; }
    public string StableId { get; set; } = string.Empty;
    public string Path { get; set; } = string.Empty;
}
