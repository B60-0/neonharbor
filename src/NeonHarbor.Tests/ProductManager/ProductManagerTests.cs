using System;
using System.Collections.Generic;
using System.Linq;
using NeonHarbor.Core.Save;
using NeonHarbor.Gameplay.Products;
using NeonHarbor.UI.ProductManager;

namespace NeonHarbor.Tests.ProductManager;

internal static class ProductManagerTests
{
    public static void PricePersistsThroughSaveRoundTrip()
    {
        SaveGame save = CreateSaveWithKnownProducts();
        ProductManagerViewModel viewModel = CreateViewModel();

        viewModel.SetAskingPrice(save, "product.bloom_seafoam", "variant.calm_glow", 77);
        SaveGameSerializer serializer = new();
        SaveGame restored = serializer.Deserialize(serializer.Serialize(save));

        ProductManagerVariantRow row = CreateViewModel()
            .BuildRows(restored)
            .Single(product => product.VariantId == "variant.calm_glow");

        TestAssert.Equal(77, row.AskingPrice, "Edited asking price should survive save/load.");
    }

    public static void ListingTogglePersistsAndNotifiesSalesSinks()
    {
        SaveGame save = CreateSaveWithKnownProducts();
        RecordingListingSink sink = new();
        ProductManagerViewModel viewModel = CreateViewModel(sink);

        viewModel.SetListed(save, "product.bloom_seafoam", "variant.calm_glow", true);

        ProductManagerVariantRow row = viewModel
            .BuildRows(save)
            .Single(product => product.VariantId == "variant.calm_glow");

        TestAssert.True(row.IsListed, "Listing toggle should be visible in the Product Manager row.");
        TestAssert.Equal(1, sink.Listings.Count, "Direct sales or broker adapters should receive listing updates.");
        TestAssert.True(sink.Listings[0].IsListed, "Listing update should carry the listed state.");
        TestAssert.Equal("variant.calm_glow", sink.Listings[0].VariantId, "Listing update should identify the variant.");
    }

    public static void FavoriteSortingPinsFavoritesFirst()
    {
        SaveGame save = CreateSaveWithKnownProducts();
        ProductManagerViewModel viewModel = CreateViewModel();

        viewModel.SetFavorite(save, "product.spark_bluecoil", "variant.static_pop", true);

        IReadOnlyList<ProductManagerVariantRow> rows = viewModel.BuildRows(save, ProductManagerSortMode.Favorite);

        TestAssert.Equal("variant.static_pop", rows[0].VariantId, "Favorite sorting should place pinned variants first.");
        TestAssert.True(rows[0].IsFavorite, "Pinned row should expose favorite state.");
    }

    public static void InventoryAggregationCountsUnitsByLocation()
    {
        SaveGame save = CreateSaveWithKnownProducts();
        save.Inventory.Containers.Add(CreateContainer(
            containerId: "container.safehouse_locker",
            locationId: "location.tide_motel",
            stackQuantity: 2,
            unitCount: 5));
        save.Inventory.Containers.Add(CreateContainer(
            containerId: "container.broker_cache",
            locationId: "location.broker_nia",
            stackQuantity: 3,
            unitCount: 1));

        ProductManagerVariantRow row = CreateViewModel()
            .BuildRows(save)
            .Single(product => product.VariantId == "variant.calm_glow");

        TestAssert.Equal(13, row.TotalInventoryCount, "Inventory aggregation should count contained units, not just stacks.");
        TestAssert.Equal(10, CountAt(row, "location.tide_motel"), "Safehouse location should aggregate jar units.");
        TestAssert.Equal(3, CountAt(row, "location.broker_nia"), "Broker location should aggregate loose units.");
        TestAssert.Equal("additive.moon_banana", row.AdditiveHistory[0], "Additive history should be displayed from product metadata.");
    }

    private static SaveGame CreateSaveWithKnownProducts()
    {
        SaveGame save = new();
        save.KnownProducts.Products.Add(new KnownProductSaveState
        {
            ProductId = "product.bloom_seafoam",
            VariantId = "variant.calm_glow",
            DisplayName = "Seafoam Calm Glow",
            Quality = 0.75f,
            SuggestedPrice = 62,
            AskingPrice = 65,
            Risk = 7,
            IsListed = false,
            IsFavorite = false,
            CreatedAtWorldMinute = 120,
            EffectIds = { "effect.calm", "effect.glow" },
            AdditiveHistoryIds = { "additive.moon_banana" }
        });

        save.KnownProducts.Products.Add(new KnownProductSaveState
        {
            ProductId = "product.spark_bluecoil",
            VariantId = "variant.static_pop",
            DisplayName = "Bluecoil Static Pop",
            Quality = 0.5f,
            SuggestedPrice = 91,
            AskingPrice = 95,
            Risk = 11,
            CreatedAtWorldMinute = 240,
            EffectIds = { "effect.static" }
        });

        return save;
    }

    private static ProductManagerViewModel CreateViewModel(params IProductListingSink[] sinks)
    {
        ProductDefinitionCatalog catalog = new(new[]
        {
            new ProductDefinition("product.bloom_seafoam", "Seafoam Bloom", "Bloom", 35, QualityTier.Standard, "drifter_ii", 3),
            new ProductDefinition("product.spark_bluecoil", "Bluecoil Spark", "Spark", 80, QualityTier.Standard, "mixer_i", 4)
        });

        return new ProductManagerViewModel(catalog, new ProductListingService(sinks));
    }

    private static InventoryContainerSaveState CreateContainer(
        string containerId,
        string locationId,
        int stackQuantity,
        int unitCount)
    {
        return new InventoryContainerSaveState
        {
            ContainerId = containerId,
            LocationStableId = locationId,
            SlotCount = 4,
            Stacks =
            {
                new ItemStackSaveState
                {
                    SlotId = "slot.0",
                    ItemId = "item.packaged_neon_good",
                    Quantity = stackQuantity,
                    ProductMetadata = new ProductItemMetadataSaveState
                    {
                        ProductId = "product.bloom_seafoam",
                        VariantId = "variant.calm_glow",
                        VariantName = "Seafoam Calm Glow",
                        PackageId = "package.jar",
                        Quality = 0.75f,
                        UnitCount = unitCount,
                        Value = 62,
                        Risk = 7,
                        CreatedAtWorldMinute = 125,
                        EffectIds = { "effect.calm", "effect.glow" },
                        AdditiveHistoryIds = { "additive.moon_banana", "additive.blue_rinse" }
                    }
                }
            }
        };
    }

    private static int CountAt(ProductManagerVariantRow row, string locationId)
    {
        return row.InventoryByLocation.Single(location => location.LocationId == locationId).Count;
    }

    private sealed class RecordingListingSink : IDirectSalesProductListingSink, IBrokerProductListingSink
    {
        public List<ProductSalesListing> Listings { get; } = new();

        public void UpsertListing(ProductSalesListing listing)
        {
            Listings.Add(listing);
        }
    }
}
