using System;
using System.Collections.Generic;
using System.Linq;
using NeonHarbor.Core.Save;
using NeonHarbor.Gameplay.Products;
using NeonHarbor.UI.ProductManager;

namespace NeonHarbor.Tests;

internal static class ProductManagerWorkflowTests
{
    public static void PricePersistsThroughSaveRoundTrip()
    {
        SaveGame save = CreateSave();
        CreateViewModel().SetAskingPrice(save, "product.bloom_seafoam", "variant.calm_glow", 77);

        var serializer = new SaveGameSerializer();
        SaveGame restored = serializer.Deserialize(serializer.Serialize(save));

        ProductManagerVariantRow row = CreateViewModel()
            .BuildRows(restored)
            .Single(product => product.VariantId == "variant.calm_glow");

        Assert(row.AskingPrice == 77, "Expected asking price to survive save/load.");
    }

    public static void ListingTogglePersists()
    {
        SaveGame save = CreateSave();
        var sink = new RecordingListingSink();
        ProductManagerViewModel viewModel = CreateViewModel(sink);

        viewModel.SetListed(save, "product.bloom_seafoam", "variant.calm_glow", true);

        ProductManagerVariantRow row = viewModel.BuildRows(save).Single(product => product.VariantId == "variant.calm_glow");
        Assert(row.IsListed, "Expected listing toggle to update Product Manager row.");
        Assert(sink.Listings.Count == 1 && sink.Listings[0].IsListed, "Expected direct-sales/broker listing sink notification.");
    }

    public static void FavoriteSortingPinsFavoritesFirst()
    {
        SaveGame save = CreateSave();
        ProductManagerViewModel viewModel = CreateViewModel();

        viewModel.SetFavorite(save, "product.spark_bluecoil", "variant.static_pop", true);

        IReadOnlyList<ProductManagerVariantRow> rows = viewModel.BuildRows(save, ProductManagerSortMode.Favorite);
        Assert(rows[0].VariantId == "variant.static_pop", "Expected favorite sort to place pinned products first.");
    }

    public static void InventoryAggregationCountsUnitsByLocation()
    {
        SaveGame save = CreateSave();
        save.Inventory.Containers.Add(CreateContainer("container.safehouse_locker", "location.tide_motel", 2, 5));
        save.Inventory.Containers.Add(CreateContainer("container.broker_cache", "location.broker_nia", 3, 1));

        ProductManagerVariantRow row = CreateViewModel()
            .BuildRows(save)
            .Single(product => product.VariantId == "variant.calm_glow");

        Assert(row.TotalInventoryCount == 13, "Expected packaged unit counts to aggregate across locations.");
        Assert(row.InventoryByLocation.Single(location => location.LocationId == "location.tide_motel").Count == 10, "Expected safehouse count.");
        Assert(row.InventoryByLocation.Single(location => location.LocationId == "location.broker_nia").Count == 3, "Expected broker count.");
    }

    private static ProductManagerViewModel CreateViewModel(params IProductListingSink[] sinks)
    {
        var catalog = new ProductDefinitionCatalog(new[]
        {
            new ProductDefinition("product.bloom_seafoam", "Seafoam Bloom", "Bloom", 35, QualityTier.Standard, "drifter_ii", 3),
            new ProductDefinition("product.spark_bluecoil", "Bluecoil Spark", "Spark", 80, QualityTier.Standard, "mixer_i", 4)
        });

        return new ProductManagerViewModel(catalog, new ProductListingService(sinks));
    }

    private static SaveGame CreateSave()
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
            EffectIds = { "effect.static" }
        });

        return save;
    }

    private static InventoryContainerSaveState CreateContainer(string containerId, string locationId, int stackQuantity, int unitCount)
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

    private static void Assert(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidOperationException(message);
        }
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
