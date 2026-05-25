using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using NeonHarbor.Core.Inventory;
using NeonHarbor.Gameplay.Inventory;

namespace NeonHarbor.Tests.Inventory;

internal static class InventoryTests
{
    public static void StackingUsesItemAndContainerLimits()
    {
        ItemDefinitionRegistry registry = CreateRegistry();
        InventoryTransferService service = new(registry);
        InventoryContainer bag = new("player_bag", slotCount: 3, slotStackLimitOverride: 8);

        InventoryOperationResult result = service.Add(bag, new ItemStack("supply_zest_cola", 20));

        TestAssert.True(result.Succeeded, "Add should succeed when total capacity is available.");
        TestAssert.Equal(20, bag.CountItem("supply_zest_cola"), "Container should contain all added items.");
        TestAssert.Equal(8, bag.Slots[0].Stack?.Quantity, "First slot should honor container stack cap.");
        TestAssert.Equal(8, bag.Slots[1].Stack?.Quantity, "Second slot should honor container stack cap.");
        TestAssert.Equal(4, bag.Slots[2].Stack?.Quantity, "Remainder should land in final slot.");

        InventoryOperationResult overflow = service.Add(bag, new ItemStack("supply_zest_cola", 5));

        TestAssert.False(overflow.Succeeded, "Overflow add should fail all-or-nothing.");
        TestAssert.Equal(20, bag.CountItem("supply_zest_cola"), "Failed add must not partially modify the container.");
    }

    public static void TransferFailureRollsBackBothContainers()
    {
        ItemDefinitionRegistry registry = CreateRegistry();
        InventoryTransferService service = new(registry);
        InventoryContainer source = new("player_bag", slotCount: 2);
        InventoryContainer target = new(
            "station_product_only",
            slotCount: 1,
            filter: new ItemCategoryFilter(new[] { ItemCategory.Product }));

        service.Add(source, new ItemStack("supply_zest_cola", 10));

        InventoryOperationResult result = service.TransferSlot(source, target, sourceSlotIndex: 0, quantity: 5);

        TestAssert.False(result.Succeeded, "Transfer should fail target filter.");
        TestAssert.Equal(10, source.CountItem("supply_zest_cola"), "Source quantity must roll back after failed transfer.");
        TestAssert.Equal(0, target.CountItem("supply_zest_cola"), "Target must remain unchanged after failed transfer.");
    }

    public static void ProductMetadataSurvivesStackSplitAndTransfer()
    {
        ItemDefinitionRegistry registry = CreateRegistry();
        InventoryTransferService service = new(registry);
        ProductItemMetadata metadata = CreateProductMetadata("Seafoam Calm", calculatedValue: 52);
        InventoryContainer source = new("player_bag", slotCount: 3);
        InventoryContainer target = new("broker_locker", slotCount: 3);

        service.Add(source, new ItemStack("product_package", 3, metadata));
        bool split = source.TrySplitSlot(0, 1, out ItemStack? splitStack);

        TestAssert.True(split, "Splitting a product stack should produce a stack.");
        TestAssert.NotNull(splitStack, "Split stack should be populated.");
        TestAssert.True(metadata.Equals(splitStack!.ProductMetadata), "Split stack must preserve product metadata.");

        service.Add(source, splitStack);
        InventoryOperationResult transfer = service.TransferSlot(source, target, sourceSlotIndex: 0, quantity: 2);

        TestAssert.True(transfer.Succeeded, "Transfer should succeed.");
        TestAssert.Equal(2, target.CountItem("product_package", metadata), "Target should count product by exact metadata.");
        ProductItemMetadata? movedMetadata = target.Slots[0].Stack?.ProductMetadata;
        TestAssert.NotNull(movedMetadata, "Moved product should retain metadata.");
        TestAssert.Equal("bloom_seafoam", movedMetadata!.ProductDefinitionId, "Product ID should persist.");
        TestAssert.Equal("Seafoam Calm", movedMetadata.VariantName, "Variant name should persist.");
        TestAssert.Equal(QualityTier.Premium, movedMetadata.Quality, "Quality should persist.");
        TestAssert.Equal("calm", movedMetadata.Effects[0], "Effects should persist.");
        TestAssert.Equal("moon_banana", movedMetadata.AdditiveHistory[0], "Additive history should persist.");
        TestAssert.Equal(52, movedMetadata.CalculatedValue, "Value should persist.");
        TestAssert.Equal(7.5f, movedMetadata.Risk, "Risk should persist.");
        TestAssert.Equal("package_jar", movedMetadata.PackageType, "Package type should persist.");
        TestAssert.Equal(5, movedMetadata.UnitCount, "Unit count should persist.");

        ProductItemMetadata differentMetadata = CreateProductMetadata("Seafoam Rush", calculatedValue: 55);
        service.Add(target, new ItemStack("product_package", 1, differentMetadata));
        TestAssert.Equal(2, target.CountItem("product_package", metadata), "Different variants must not merge with existing metadata.");
        TestAssert.Equal(1, target.CountItem("product_package", differentMetadata), "Different metadata should remain independently countable.");
    }

    public static void ConcurrentTransfersDoNotDuplicateItems()
    {
        ItemDefinitionRegistry registry = CreateRegistry();
        InventoryTransferService service = new(registry);
        InventoryContainer source = new("source_cache", slotCount: 1);
        InventoryContainer target = new("target_cache", slotCount: 4);
        service.Add(source, new ItemStack("cash_stack", 100));

        int successCount = 0;
        Task[] workers = Enumerable.Range(0, 10)
            .Select(_ => Task.Run(() =>
            {
                for (int i = 0; i < 20; i++)
                {
                    InventoryOperationResult result = service.TransferSlot(source, target, sourceSlotIndex: 0, quantity: 1);
                    if (result.Succeeded)
                    {
                        Interlocked.Increment(ref successCount);
                    }
                }
            }))
            .ToArray();

        Task.WaitAll(workers);

        TestAssert.Equal(100, successCount, "Exactly the original quantity should transfer successfully.");
        TestAssert.Equal(0, source.CountItem("cash_stack"), "Source should be empty after successful concurrent transfers.");
        TestAssert.Equal(100, target.CountItem("cash_stack"), "Target should receive exactly the original quantity.");
        TestAssert.Equal(100, source.CountItem("cash_stack") + target.CountItem("cash_stack"), "Total item count must remain conserved.");
    }

    public static void HotbarStoresStableContainerSlotAssignment()
    {
        ItemDefinitionRegistry registry = CreateRegistry();
        InventoryTransferService service = new(registry);
        InventoryContainer bag = new("player_bag", slotCount: 2);
        Hotbar hotbar = new(slotCount: 4);
        service.Add(bag, new ItemStack("tool_grabber", 1));

        hotbar.Assign(0, bag, 0);
        HotbarAssignment? assignment = hotbar.Get(0);

        TestAssert.NotNull(assignment, "Hotbar assignment should be stored.");
        TestAssert.Equal("player_bag", assignment!.ContainerId, "Hotbar should store stable container ID.");
        TestAssert.Equal(0, assignment.InventorySlotIndex, "Hotbar should store inventory slot index.");
        TestAssert.Equal("tool_grabber", assignment.ExpectedItemId, "Hotbar should remember expected item ID.");
    }

    private static ItemDefinitionRegistry CreateRegistry()
    {
        return new ItemDefinitionRegistry(new[]
        {
            new ItemDefinition("supply_zest_cola", "Zest Cola", ItemCategory.Supply, 10),
            new ItemDefinition("product_package", "Packaged Neon Good", ItemCategory.Product, 10),
            new ItemDefinition("cash_stack", "Cash Stack", ItemCategory.Currency, 1000),
            new ItemDefinition("tool_grabber", "Grabber", ItemCategory.Tool, 1)
        });
    }

    private static ProductItemMetadata CreateProductMetadata(string variantName, int calculatedValue)
    {
        return new ProductItemMetadata(
            productDefinitionId: "bloom_seafoam",
            variantName: variantName,
            quality: QualityTier.Premium,
            effects: new[] { "calm", "glow" },
            additiveHistory: new[] { "moon_banana", "blue_rinse" },
            baseValue: 35,
            calculatedValue: calculatedValue,
            risk: 7.5f,
            packageType: "package_jar",
            unitCount: 5,
            createdAtUtc: new DateTimeOffset(2026, 5, 25, 12, 0, 0, TimeSpan.Zero));
    }
}
