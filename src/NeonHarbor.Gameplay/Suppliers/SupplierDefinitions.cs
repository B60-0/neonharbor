using System.Collections.Generic;
using NeonHarbor.Core.Contracts;

namespace NeonHarbor.Gameplay.Suppliers;

public sealed class SupplierDefinition
{
    public SupplierDefinition(
        StableId id,
        string displayName,
        SupplierUnlockRequirements unlockRequirements,
        IReadOnlyList<SupplierCatalogItem> catalog,
        SupplierOrderPolicy? orderPolicy = null,
        SupplierDebtPolicy? debtPolicy = null,
        StableId? preferredDistrictId = null)
    {
        Id = id;
        DisplayName = displayName;
        UnlockRequirements = unlockRequirements;
        Catalog = catalog;
        OrderPolicy = orderPolicy ?? SupplierOrderPolicy.Default;
        DebtPolicy = debtPolicy ?? SupplierDebtPolicy.Default;
        PreferredDistrictId = preferredDistrictId;
    }

    public StableId Id { get; }

    public string DisplayName { get; }

    public SupplierUnlockRequirements UnlockRequirements { get; }

    public IReadOnlyList<SupplierCatalogItem> Catalog { get; }

    public SupplierOrderPolicy OrderPolicy { get; }

    public SupplierDebtPolicy DebtPolicy { get; }

    public StableId? PreferredDistrictId { get; }
}

public sealed record SupplierCatalogItem(
    StableId ItemId,
    string DisplayName,
    int UnitDebt);

public sealed record SupplierUnlockRequirements(
    bool RequiresContact = true,
    int MinimumRelationship = 0,
    int MeetupRelationship = 10,
    int DeliveryAppRelationship = 25);

public sealed record SupplierOrderPolicy(
    int MaxDeadDropItems = SupplierOrderPolicy.DefaultMaxDeadDropItems,
    int MinutesPerItem = SupplierOrderPolicy.DefaultMinutesPerItem)
{
    public const int DefaultMaxDeadDropItems = 10;
    public const int DefaultMinutesPerItem = 30;

    public static SupplierOrderPolicy Default { get; } = new();
}

public sealed record SupplierDebtPolicy(
    int DebtPerLimitReduction = 250,
    int ItemsReducedPerStep = 1,
    int BlockDebtThreshold = 1000)
{
    public static SupplierDebtPolicy Default { get; } = new();
}
