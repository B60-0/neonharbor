using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using NeonHarbor.Core.Contracts;

namespace NeonHarbor.Gameplay.Suppliers;

public sealed class SupplierDefinitionLoader
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Skip
    };

    public IReadOnlyList<SupplierDefinition> Load(string json)
    {
        SupplierDefinitionDocument document = JsonSerializer.Deserialize<SupplierDefinitionDocument>(json, Options)
            ?? throw new InvalidOperationException("Supplier registry document was empty.");

        if (document.SchemaVersion != 1)
        {
            throw new InvalidOperationException("Supplier registry must be schemaVersion 1.");
        }

        var definitions = new List<SupplierDefinition>();
        var ids = new HashSet<StableId>();

        IReadOnlyList<SupplierDefinitionItem> items = document.Items.Count > 0
            ? document.Items
            : document.Suppliers;
        if (items.Count == 0 || (!string.IsNullOrWhiteSpace(document.Kind) && document.Kind != "suppliers"))
        {
            throw new InvalidOperationException("Supplier registry must contain supplier items.");
        }

        foreach (SupplierDefinitionItem item in items)
        {
            var supplierId = new StableId(item.Id);
            if (!ids.Add(supplierId))
            {
                throw new InvalidOperationException($"Duplicate supplier ID '{supplierId}'.");
            }

            IReadOnlyList<SupplierCatalogItem> catalog = item.Catalog
                .Select(catalogItem =>
                {
                    string itemId = !string.IsNullOrWhiteSpace(catalogItem.ItemId)
                        ? catalogItem.ItemId
                        : catalogItem.DefinitionId;
                    string displayName = !string.IsNullOrWhiteSpace(catalogItem.DisplayName)
                        ? catalogItem.DisplayName
                        : itemId;
                    int unitDebt = catalogItem.UnitDebt > 0 ? catalogItem.UnitDebt : catalogItem.Price;

                    return new SupplierCatalogItem(
                        new StableId(itemId),
                        displayName,
                        Math.Max(0, unitDebt));
                })
                .ToArray();

            StableId? preferredDistrictId = string.IsNullOrWhiteSpace(item.PreferredDistrictId)
                ? string.IsNullOrWhiteSpace(item.DistrictId) ? null : new StableId(item.DistrictId)
                : new StableId(item.PreferredDistrictId);
            int maxItems = item.OrderPolicy.MaxDeadDropItems > 0
                ? item.OrderPolicy.MaxDeadDropItems
                : item.MaxItemsPerOrder;

            definitions.Add(new SupplierDefinition(
                supplierId,
                item.DisplayName,
                new SupplierUnlockRequirements(
                    item.Unlock.RequiresContact,
                    item.Unlock.MinimumRelationship,
                    item.Unlock.MeetupRelationship,
                    item.Unlock.DeliveryAppRelationship),
                catalog,
                new SupplierOrderPolicy(
                    maxItems <= 0 ? SupplierOrderPolicy.DefaultMaxDeadDropItems : maxItems,
                    item.OrderPolicy.MinutesPerItem <= 0 ? SupplierOrderPolicy.DefaultMinutesPerItem : item.OrderPolicy.MinutesPerItem),
                new SupplierDebtPolicy(
                    item.DebtPolicy.DebtPerLimitReduction <= 0 ? SupplierDebtPolicy.Default.DebtPerLimitReduction : item.DebtPolicy.DebtPerLimitReduction,
                    item.DebtPolicy.ItemsReducedPerStep <= 0 ? SupplierDebtPolicy.Default.ItemsReducedPerStep : item.DebtPolicy.ItemsReducedPerStep,
                    item.DebtPolicy.BlockDebtThreshold <= 0 ? SupplierDebtPolicy.Default.BlockDebtThreshold : item.DebtPolicy.BlockDebtThreshold),
                preferredDistrictId));
        }

        return definitions;
    }

    private sealed class SupplierDefinitionDocument
    {
        public int SchemaVersion { get; set; }

        public string Kind { get; set; } = string.Empty;

        public List<SupplierDefinitionItem> Items { get; set; } = new();

        public List<SupplierDefinitionItem> Suppliers { get; set; } = new();
    }

    private sealed class SupplierDefinitionItem
    {
        public string Id { get; set; } = string.Empty;

        public string DisplayName { get; set; } = string.Empty;

        public string? PreferredDistrictId { get; set; }

        public string DistrictId { get; set; } = string.Empty;

        public int MaxItemsPerOrder { get; set; }

        public SupplierUnlockItem Unlock { get; set; } = new();

        public SupplierOrderPolicyItem OrderPolicy { get; set; } = new();

        public SupplierDebtPolicyItem DebtPolicy { get; set; } = new();

        public List<SupplierCatalogItemData> Catalog { get; set; } = new();
    }

    private sealed class SupplierUnlockItem
    {
        public bool RequiresContact { get; set; } = true;

        public int MinimumRelationship { get; set; }

        public int MeetupRelationship { get; set; } = 10;

        public int DeliveryAppRelationship { get; set; } = 25;
    }

    private sealed class SupplierOrderPolicyItem
    {
        public int MaxDeadDropItems { get; set; } = SupplierOrderPolicy.DefaultMaxDeadDropItems;

        public int MinutesPerItem { get; set; } = SupplierOrderPolicy.DefaultMinutesPerItem;
    }

    private sealed class SupplierDebtPolicyItem
    {
        public int DebtPerLimitReduction { get; set; } = SupplierDebtPolicy.Default.DebtPerLimitReduction;

        public int ItemsReducedPerStep { get; set; } = SupplierDebtPolicy.Default.ItemsReducedPerStep;

        public int BlockDebtThreshold { get; set; } = SupplierDebtPolicy.Default.BlockDebtThreshold;
    }

    private sealed class SupplierCatalogItemData
    {
        public string ItemId { get; set; } = string.Empty;

        public string DisplayName { get; set; } = string.Empty;

        public int UnitDebt { get; set; }

        public string DefinitionId { get; set; } = string.Empty;

        public int Price { get; set; }
    }
}
