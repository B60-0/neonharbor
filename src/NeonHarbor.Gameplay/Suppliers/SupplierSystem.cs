using System;
using System.Collections.Generic;
using System.Linq;
using NeonHarbor.Core;
using NeonHarbor.Core.Contracts;

namespace NeonHarbor.Gameplay.Suppliers;

public sealed class SupplierSystem
{
    private readonly Dictionary<StableId, SupplierDefinition> definitions;
    private readonly Dictionary<StableId, SupplierProgress> progressBySupplier = new();
    private readonly List<SupplierOrder> orders = new();
    private readonly HashSet<StableId> markerCreatedForOrders = new();
    private readonly ISupplierDeadDropSelector deadDropSelector;
    private readonly ISupplierMapMarkerSink markerSink;
    private int nextOrderNumber = 1;

    public SupplierSystem(
        IEnumerable<SupplierDefinition> definitions,
        ISupplierDeadDropSelector deadDropSelector,
        ISupplierMapMarkerSink markerSink)
    {
        this.definitions = definitions.ToDictionary(definition => definition.Id);
        this.deadDropSelector = deadDropSelector;
        this.markerSink = markerSink;
    }

    public IReadOnlyList<SupplierOrder> Orders => orders;

    public SupplierProgress GetProgress(StableId supplierId)
    {
        EnsureDefinition(supplierId);

        if (!progressBySupplier.TryGetValue(supplierId, out SupplierProgress? progress))
        {
            progress = new SupplierProgress(supplierId);
            progressBySupplier.Add(supplierId, progress);
        }

        return progress;
    }

    public IReadOnlyList<SupplierCatalogItem> GetCatalog(StableId supplierId)
    {
        SupplierDefinition definition = EnsureDefinition(supplierId);
        SupplierProgress progress = GetProgress(supplierId);

        return progress.IsSupplierUnlocked(definition) ? definition.Catalog : Array.Empty<SupplierCatalogItem>();
    }

    public int GetEffectiveOrderLimit(StableId supplierId)
    {
        SupplierDefinition definition = EnsureDefinition(supplierId);
        return GetProgress(supplierId).EffectiveOrderLimit(definition);
    }

    public void RegisterContact(StableId supplierId)
    {
        SupplierDefinition definition = EnsureDefinition(supplierId);
        GetProgress(supplierId).RegisterContact(definition);
    }

    public void SetRelationship(StableId supplierId, int relationship)
    {
        SupplierDefinition definition = EnsureDefinition(supplierId);
        GetProgress(supplierId).SetRelationship(definition, relationship);
    }

    public int PayDebt(StableId supplierId, int amount)
    {
        return GetProgress(supplierId).PayDebt(amount);
    }

    public SupplierOrderResult SubmitDeadDropOrder(
        StableId supplierId,
        IReadOnlyList<SupplierOrderLine> lines,
        GameTimestamp now)
    {
        SupplierDefinition definition = EnsureDefinition(supplierId);
        SupplierProgress progress = GetProgress(supplierId);

        if (!progress.IsSupplierUnlocked(definition))
        {
            return new SupplierOrderResult(false, FailureReason: "supplier_locked");
        }

        if (!progress.DeliveryAppUnlocked)
        {
            return new SupplierOrderResult(false, FailureReason: "delivery_app_locked");
        }

        string? lineFailure = ValidateLines(definition, lines);
        if (lineFailure is not null)
        {
            return new SupplierOrderResult(false, FailureReason: lineFailure);
        }

        int totalItems = lines.Sum(line => line.Quantity);
        int effectiveLimit = progress.EffectiveOrderLimit(definition);
        if (effectiveLimit <= 0)
        {
            return new SupplierOrderResult(false, FailureReason: "supplier_debt_blocked");
        }

        if (totalItems > effectiveLimit)
        {
            return new SupplierOrderResult(false, FailureReason: "dead_drop_limit_exceeded");
        }

        SupplierDeadDropCandidate? drop = deadDropSelector.SelectDeadDrop(
            new SupplierDeadDropRequest(supplierId, definition.PreferredDistrictId, lines));
        if (drop is null)
        {
            return new SupplierOrderResult(false, FailureReason: "no_dead_drop_available");
        }

        int debtAdded = CalculateDebt(definition, lines);
        var order = new SupplierOrder(
            new StableId($"supplier_order.{nextOrderNumber++}"),
            supplierId,
            lines.ToArray(),
            now,
            now.AddMinutes(totalItems * definition.OrderPolicy.MinutesPerItem),
            drop.DeadDropId,
            drop.DistrictId,
            drop.X,
            drop.Y,
            drop.Z,
            debtAdded);

        orders.Add(order);
        progress.AddDebt(debtAdded);

        return new SupplierOrderResult(true, order);
    }

    public int Tick(GameTimestamp now)
    {
        int readyCount = 0;

        foreach (SupplierOrder order in orders)
        {
            if (order.Status != SupplierOrderStatus.Pending || Compare(order.ReadyAt, now) > 0)
            {
                continue;
            }

            order.MarkReady();
            readyCount++;

            if (markerCreatedForOrders.Add(order.OrderId))
            {
                SupplierDefinition definition = definitions[order.SupplierId];
                markerSink.UpsertSupplierDropMarker(new SupplierDropMapMarker(
                    new StableId($"marker.{order.OrderId}"),
                    order.OrderId,
                    order.DeadDropId,
                    order.SupplierId,
                    order.DeadDropDistrictId,
                    $"{definition.DisplayName} drop ready",
                    order.ReadyAt,
                    order.DeadDropX,
                    order.DeadDropY,
                    order.DeadDropZ));
            }
        }

        return readyCount;
    }

    public SupplierSaveSnapshot CreateSnapshot()
    {
        return new SupplierSaveSnapshot
        {
            Suppliers = progressBySupplier.Values
                .Select(progress => new SupplierProgressSnapshot
                {
                    SupplierId = progress.SupplierId.ToString(),
                    Relationship = progress.Relationship,
                    HasContact = progress.HasContact,
                    MeetupUnlocked = progress.MeetupUnlocked,
                    DeliveryAppUnlocked = progress.DeliveryAppUnlocked,
                    Debt = progress.Debt
                })
                .ToList(),
            Orders = orders.Select(SupplierSnapshotFactory.ToSnapshot).ToList()
        };
    }

    public void RestoreSnapshot(SupplierSaveSnapshot snapshot)
    {
        progressBySupplier.Clear();
        orders.Clear();
        markerCreatedForOrders.Clear();

        foreach (SupplierProgressSnapshot supplierSnapshot in snapshot.Suppliers)
        {
            var supplierId = new StableId(supplierSnapshot.SupplierId);
            SupplierDefinition definition = EnsureDefinition(supplierId);
            var progress = new SupplierProgress(supplierId);
            progress.Restore(
                definition,
                supplierSnapshot.Relationship,
                supplierSnapshot.HasContact,
                supplierSnapshot.MeetupUnlocked,
                supplierSnapshot.DeliveryAppUnlocked,
                supplierSnapshot.Debt);
            progressBySupplier[supplierId] = progress;
        }

        int highestOrderNumber = 0;
        foreach (SupplierOrderSnapshot orderSnapshot in snapshot.Orders)
        {
            SupplierOrder order = SupplierSnapshotFactory.FromSnapshot(orderSnapshot);
            orders.Add(order);
            if (order.Status != SupplierOrderStatus.Pending)
            {
                markerCreatedForOrders.Add(order.OrderId);
            }

            highestOrderNumber = Math.Max(highestOrderNumber, ParseOrderNumber(order.OrderId));
        }

        nextOrderNumber = Math.Max(nextOrderNumber, highestOrderNumber + 1);
    }

    private SupplierDefinition EnsureDefinition(StableId supplierId)
    {
        if (!definitions.TryGetValue(supplierId, out SupplierDefinition? definition))
        {
            throw new ArgumentException($"Unknown supplier '{supplierId}'.", nameof(supplierId));
        }

        return definition;
    }

    private static string? ValidateLines(SupplierDefinition definition, IReadOnlyList<SupplierOrderLine> lines)
    {
        if (lines.Count == 0)
        {
            return "empty_order";
        }

        HashSet<StableId> catalogIds = definition.Catalog.Select(item => item.ItemId).ToHashSet();
        foreach (SupplierOrderLine line in lines)
        {
            if (line.Quantity <= 0)
            {
                return "invalid_quantity";
            }

            if (!catalogIds.Contains(line.ItemId))
            {
                return "catalog_item_locked";
            }
        }

        return null;
    }

    private static int CalculateDebt(SupplierDefinition definition, IReadOnlyList<SupplierOrderLine> lines)
    {
        Dictionary<StableId, int> unitDebtByItem = definition.Catalog.ToDictionary(item => item.ItemId, item => item.UnitDebt);
        int debt = 0;

        foreach (SupplierOrderLine line in lines)
        {
            debt += unitDebtByItem[line.ItemId] * line.Quantity;
        }

        return debt;
    }

    private static int Compare(GameTimestamp left, GameTimestamp right)
    {
        return left.CompareTo(right);
    }

    private static int ParseOrderNumber(StableId orderId)
    {
        const string prefix = "supplier_order.";
        string value = orderId.ToString();
        return value.StartsWith(prefix, StringComparison.Ordinal) &&
            int.TryParse(value[prefix.Length..], out int number)
            ? number
            : 0;
    }
}
