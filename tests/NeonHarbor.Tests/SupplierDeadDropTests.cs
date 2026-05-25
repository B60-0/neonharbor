using System.Collections.Generic;
using System.Linq;
using NeonHarbor.Core;
using NeonHarbor.Core.Contracts;
using NeonHarbor.Gameplay.Messages;
using NeonHarbor.Gameplay.Suppliers;
using NeonHarbor.World.DeadDrops;
using NeonHarbor.World.Districts;
using NeonHarbor.World.Markers;

namespace NeonHarbor.Tests;

internal static class SupplierDeadDropTests
{
    public static void UnlockThresholdsExposeMeetupsAndDeliveryApp()
    {
        SupplierSystem suppliers = CreateHarness().Suppliers;
        var supplierId = new StableId("supplier.blue_dock_vendors");

        suppliers.SetRelationship(supplierId, 30);
        TestAssert.Equal(0, suppliers.GetCatalog(supplierId).Count, "Relationship alone should not unlock a contact-gated supplier.");

        suppliers.RegisterContact(supplierId);
        suppliers.SetRelationship(supplierId, 5);
        SupplierProgress progress = suppliers.GetProgress(supplierId);
        TestAssert.Equal(1, suppliers.GetCatalog(supplierId).Count, "Catalog should unlock after contact and minimum relationship.");
        TestAssert.False(progress.MeetupUnlocked, "Meetup should remain locked below threshold.");
        TestAssert.False(progress.DeliveryAppUnlocked, "Delivery app should remain locked below threshold.");

        suppliers.SetRelationship(supplierId, 10);
        TestAssert.True(progress.MeetupUnlocked, "Meetup should unlock at its relationship threshold.");
        TestAssert.False(progress.DeliveryAppUnlocked, "Delivery app should still be locked below its threshold.");

        suppliers.SetRelationship(supplierId, 25);
        TestAssert.True(progress.DeliveryAppUnlocked, "Delivery app should unlock at its relationship threshold.");
    }

    public static void MessageOrdersEnforceDefaultDeadDropLimit()
    {
        SupplierHarness harness = CreateUnlockedHarness();
        var messages = new SupplierMessageService(harness.Suppliers);
        var supplierId = new StableId("supplier.blue_dock_vendors");
        var itemId = new StableId("supply.prism_wrap");

        SupplierOrderResult accepted = messages.SendOrder(
            new SupplierOrderMessageCommand(supplierId, new[] { new SupplierOrderLine(itemId, 10) }),
            new GameTimestamp(60));
        TestAssert.True(accepted.Accepted, "Default 10-item dead-drop order should be accepted.");

        SupplierOrderResult rejected = messages.SendOrder(
            new SupplierOrderMessageCommand(supplierId, new[] { new SupplierOrderLine(itemId, 11) }),
            new GameTimestamp(61));
        TestAssert.False(rejected.Accepted, "Order over default dead-drop limit should be rejected.");
        TestAssert.Equal("dead_drop_limit_exceeded", rejected.FailureReason, "Limit rejection reason should be explicit.");
        TestAssert.Equal(2, messages.Inbox.Count, "Each order attempt should receive a message response.");
    }

    public static void OrderTimerUsesThirtyMinutesPerItem()
    {
        SupplierHarness harness = CreateUnlockedHarness();
        var supplierId = new StableId("supplier.blue_dock_vendors");
        var itemId = new StableId("supply.prism_wrap");
        var now = new GameTimestamp(120);

        SupplierOrderResult result = harness.Suppliers.SubmitDeadDropOrder(
            supplierId,
            new[] { new SupplierOrderLine(itemId, 3) },
            now);

        TestAssert.True(result.Accepted, "Supplier order should be accepted.");
        TestAssert.Equal(new GameTimestamp(210), result.Order!.ReadyAt, "Three items should take 90 in-game minutes.");

        TestAssert.Equal(0, harness.Suppliers.Tick(new GameTimestamp(209)), "Order should not be ready before its timer.");
        TestAssert.Equal(SupplierOrderStatus.Pending, result.Order.Status, "Order should remain pending before ready time.");

        TestAssert.Equal(1, harness.Suppliers.Tick(new GameTimestamp(210)), "Order should become ready exactly at ready time.");
        TestAssert.Equal(SupplierOrderStatus.Ready, result.Order.Status, "Order should be ready after timer.");
    }

    public static void ReadyOrderCreatesMapMarker()
    {
        SupplierHarness harness = CreateUnlockedHarness();
        var supplierId = new StableId("supplier.blue_dock_vendors");
        var itemId = new StableId("supply.prism_wrap");

        SupplierOrderResult result = harness.Suppliers.SubmitDeadDropOrder(
            supplierId,
            new[] { new SupplierOrderLine(itemId, 1) },
            new GameTimestamp(0));
        TestAssert.True(result.Accepted, "Supplier order should be accepted.");

        harness.Suppliers.Tick(new GameTimestamp(30));

        string markerId = $"marker.{result.Order!.OrderId}";
        MapMarker marker = harness.Markers.Markers.Single(marker => marker.Id == markerId);
        TestAssert.Equal(MapMarkerKind.DeadDrop, marker.Kind, "Ready supplier order should create a dead-drop marker.");
        TestAssert.Equal(result.Order.DeadDropId.ToString(), marker.SourceId, "Marker should target the selected dead drop.");
        TestAssert.True(marker.IsActive, "Ready marker should be active.");
        TestAssert.True(marker.IsDiscovered, "Ready marker should be visible on the map.");
    }

    public static void DebtReducesLimitsAndBlocksOrders()
    {
        SupplierHarness harness = CreateUnlockedHarness();
        var supplierId = new StableId("supplier.blue_dock_vendors");
        var itemId = new StableId("supply.prism_wrap");

        SupplierOrderResult first = harness.Suppliers.SubmitDeadDropOrder(
            supplierId,
            new[] { new SupplierOrderLine(itemId, 5) },
            new GameTimestamp(0));
        TestAssert.True(first.Accepted, "Initial order should be accepted.");
        TestAssert.Equal(250, harness.Suppliers.GetProgress(supplierId).Debt, "Supplier debt should track order cost.");
        TestAssert.Equal(9, harness.Suppliers.GetEffectiveOrderLimit(supplierId), "Debt should reduce the order limit.");

        SupplierOrderResult tooLarge = harness.Suppliers.SubmitDeadDropOrder(
            supplierId,
            new[] { new SupplierOrderLine(itemId, 10) },
            new GameTimestamp(1));
        TestAssert.False(tooLarge.Accepted, "Reduced limit should reject oversized orders.");
        TestAssert.Equal("dead_drop_limit_exceeded", tooLarge.FailureReason, "Reduced limit rejection should be explicit.");

        harness.Suppliers.GetProgress(supplierId).AddDebt(750);
        TestAssert.Equal(0, harness.Suppliers.GetEffectiveOrderLimit(supplierId), "Block threshold should set limit to zero.");

        SupplierOrderResult blocked = harness.Suppliers.SubmitDeadDropOrder(
            supplierId,
            new[] { new SupplierOrderLine(itemId, 1) },
            new GameTimestamp(2));
        TestAssert.False(blocked.Accepted, "Debt block should reject future orders.");
        TestAssert.Equal("supplier_debt_blocked", blocked.FailureReason, "Debt block reason should be explicit.");
    }

    public static void OrderSnapshotPreservesDropTimerAndStableIds()
    {
        SupplierHarness harness = CreateUnlockedHarness();
        var supplierId = new StableId("supplier.blue_dock_vendors");
        var itemId = new StableId("supply.prism_wrap");
        SupplierOrderResult result = harness.Suppliers.SubmitDeadDropOrder(
            supplierId,
            new[] { new SupplierOrderLine(itemId, 2) },
            new GameTimestamp(45));
        TestAssert.True(result.Accepted, "Order should be accepted before snapshot.");

        SupplierOrderSnapshot snapshot = SupplierSnapshotFactory.ToSnapshot(result.Order!);
        SupplierOrder restored = SupplierSnapshotFactory.FromSnapshot(snapshot);

        TestAssert.Equal(result.Order!.OrderId, restored.OrderId, "Order stable ID should round trip.");
        TestAssert.Equal(result.Order.SupplierId, restored.SupplierId, "Supplier stable ID should round trip.");
        TestAssert.Equal(result.Order.DeadDropId, restored.DeadDropId, "Dead-drop stable ID should round trip.");
        TestAssert.Equal(result.Order.ReadyAt, restored.ReadyAt, "Ready timer should round trip.");
        TestAssert.Equal(result.Order.Lines.Single().ItemId, restored.Lines.Single().ItemId, "Line item stable ID should round trip.");

        SupplierSaveSnapshot systemSnapshot = harness.Suppliers.CreateSnapshot();
        SupplierHarness restoredHarness = CreateHarness();
        restoredHarness.Suppliers.RestoreSnapshot(systemSnapshot);
        TestAssert.Equal(1, restoredHarness.Suppliers.Orders.Count, "System snapshot should restore orders.");
        TestAssert.Equal(
            harness.Suppliers.GetProgress(supplierId).Debt,
            restoredHarness.Suppliers.GetProgress(supplierId).Debt,
            "System snapshot should restore supplier debt.");
    }

    public static void SupplierLoaderReadsContentPackShape()
    {
        string json = """
        {
          "schemaVersion": 1,
          "suppliers": [
            {
              "id": "supplier_quill_cart",
              "displayName": "Quill Cart",
              "districtId": "rust_quay",
              "maxItemsPerOrder": 10,
              "unlock": { "requiresContact": true, "minimumRelationship": 5, "meetupRelationship": 10, "deliveryAppRelationship": 25 },
              "catalog": [
                { "definitionType": "additive", "definitionId": "zest_cola", "price": 2 }
              ]
            }
          ]
        }
        """;

        SupplierDefinition supplier = new SupplierDefinitionLoader().Load(json).Single();

        TestAssert.Equal(new StableId("supplier_quill_cart"), supplier.Id, "Loader should preserve supplier stable ID.");
        TestAssert.Equal(new StableId("rust_quay"), supplier.PreferredDistrictId!.Value, "Loader should use district as preferred drop district.");
        TestAssert.Equal(10, supplier.OrderPolicy.MaxDeadDropItems, "Loader should preserve max item limit.");
        TestAssert.Equal(new StableId("zest_cola"), supplier.Catalog.Single().ItemId, "Loader should map content catalog IDs.");
    }

    private static SupplierHarness CreateUnlockedHarness()
    {
        SupplierHarness harness = CreateHarness();
        var supplierId = new StableId("supplier.blue_dock_vendors");
        harness.Suppliers.RegisterContact(supplierId);
        harness.Suppliers.SetRelationship(supplierId, 25);
        return harness;
    }

    private static SupplierHarness CreateHarness()
    {
        var supplierId = new StableId("supplier.blue_dock_vendors");
        var districtId = new StableId("district.rainmarket");
        var drop = new DeadDropDefinition(
            new StableId("dead_drop.rainmarket_locker"),
            districtId,
            "Rainmarket Locker",
            new MapCoordinate(12, 0, -4),
            AllowedSupplierIds: new HashSet<StableId> { supplierId });
        var markers = new MapMarkerManager();
        var selector = new DeadDropSelector(new[] { drop });
        var adapter = new SupplierWorldAdapter(selector, markers);
        var supplier = new SupplierDefinition(
            supplierId,
            "Blue Dock Vendors",
            new SupplierUnlockRequirements(
                RequiresContact: true,
                MinimumRelationship: 5,
                MeetupRelationship: 10,
                DeliveryAppRelationship: 25),
            new[]
            {
                new SupplierCatalogItem(new StableId("supply.prism_wrap"), "Prism Wrap", 50)
            },
            PreferredDistrictId: districtId);

        return new SupplierHarness(new SupplierSystem(new[] { supplier }, adapter, adapter), markers);
    }

    private sealed record SupplierHarness(SupplierSystem Suppliers, MapMarkerManager Markers);

    private sealed class SupplierWorldAdapter : ISupplierDeadDropSelector, ISupplierMapMarkerSink
    {
        private readonly DeadDropSelector selector;
        private readonly MapMarkerManager markers;

        public SupplierWorldAdapter(DeadDropSelector selector, MapMarkerManager markers)
        {
            this.selector = selector;
            this.markers = markers;
        }

        public SupplierDeadDropCandidate? SelectDeadDrop(SupplierDeadDropRequest request)
        {
            DeadDropDefinition? drop = selector.SelectCandidate(new DeadDropSelectionRequest(
                request.SupplierId,
                request.PreferredDistrictId,
                request.RequiredDeadDropId));

            return drop is null
                ? null
                : new SupplierDeadDropCandidate(
                    drop.Id,
                    drop.DistrictId,
                    drop.Coordinate.X,
                    drop.Coordinate.Y,
                    drop.Coordinate.Z);
        }

        public void UpsertSupplierDropMarker(SupplierDropMapMarker marker)
        {
            markers.Register(new MapMarker
            {
                Id = marker.MarkerId.ToString(),
                Kind = MapMarkerKind.DeadDrop,
                DistrictId = marker.DistrictId.ToString(),
                DisplayName = marker.Label,
                Coordinate = new MapCoordinate(marker.X, marker.Y, marker.Z),
                IsActive = true,
                IsDiscovered = true,
                RequiresUnlockedDistrict = true,
                SourceId = marker.DeadDropId.ToString(),
                Tags = new[] { "supplier", marker.SupplierId.ToString(), marker.OrderId.ToString() }
            });
        }
    }
}
