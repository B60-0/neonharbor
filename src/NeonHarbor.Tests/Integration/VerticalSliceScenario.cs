using System;
using System.Collections.Generic;
using System.Linq;
using NeonHarbor.Core.Contracts;
using NeonHarbor.Core.Save;
using NeonHarbor.Gameplay.Brokers;
using NeonHarbor.Gameplay.Customers;
using NeonHarbor.Gameplay.Economy;
using NeonHarbor.Gameplay.Mixing;
using NeonHarbor.Gameplay.Products;
using NeonHarbor.Gameplay.Properties;
using NeonHarbor.Gameplay.Recipes;
using NeonHarbor.Gameplay.Sales;
using NeonHarbor.Gameplay.Stations;

namespace NeonHarbor.Tests.Integration;

internal static class VerticalSliceScenario
{
    private const string DistrictId = "district.rust_quay";
    private const string ProductId = "product.neon_wafer";
    private const string AdditiveId = "additive.lumen_salt";
    private const string PackageId = "package.pouch";
    private const string CustomerId = "customer.mira_quay";
    private const string PropertyId = "property.tide_motel_room";
    private const string SupplierId = "supplier.tide_kiosk";
    private const string BrokerId = "broker.joss_signal";

    public static void RunsNewGameToBrokerSaleSaveLoad()
    {
        var events = new List<string>();
        SaveGame save = CreateNewGameSave();
        events.Add("new_game");

        CustomerDefinition customer = CreateCustomer();
        CustomerState customerState = customer.CreateInitialState();
        var unlocks = new CustomerUnlockService();
        unlocks.RecordContact(customerState);
        bool tutorialUnlockedCustomer = unlocks.GiveFreeSample(customerState, ProductId);
        TestAssert.True(tutorialUnlockedCustomer, "Tutorial contact plus fictional sample should unlock the starter customer.");
        events.Add("tutorial_customer_unlocked");

        var demandService = new CustomerDemandService();
        long orderMinute = CustomerDemandService.MinutesPerDay + customer.OrderTimeMinute;
        CustomerOrderGenerationResult orderResult = demandService.TryGenerateOrder(customer, customerState, orderMinute, playerRankBudgetMultiplier: 1.0);
        TestAssert.True(orderResult.Generated, "Unlocked customer should generate a deterministic first order.");
        TestAssert.NotNull(orderResult.Order, "Generated order should be present.");
        events.Add("first_order");

        ProductionStation productStation = CreateStation("station.grow_pod", "recipe.slice.first_product");
        TestAssert.True(productStation.AddInput("input.tray", "item.tutorial_starter_kit", 1), "Tutorial starter kit should load into the first station.");
        TestAssert.True(productStation.StartProcessing().Success, "First product station should start.");
        productStation.Tick(10);
        TestAssert.Equal(3, OutputQuantity(productStation, "item.neon_wafer_base"), "First product station should produce three fictional base units.");
        events.Add("first_product");

        ProductVariant mixed = new MixingService(CreateMixingRegistry()).ApplyAdditive(CreateBaseVariant(), AdditiveId);
        TestAssert.Equal(ProductId, mixed.ProductDefinitionId, "Mixed variant should keep the product stable ID.");
        TestAssert.True(mixed.Effects.Contains("effect.glow"), "Mix should add the fictional glow effect.");
        TestAssert.True(mixed.AdditiveHistory.SequenceEqual(new[] { AdditiveId }), "Mix should preserve additive history.");
        events.Add("mix");

        ProductionStation packagingStation = CreateStation("station.packaging_bench", "recipe.slice.package_pouch");
        TestAssert.True(packagingStation.AddInput("input.surface", "item.neon_wafer_mixed", 3), "Mixed units should load into the packaging station.");
        TestAssert.True(packagingStation.StartProcessing().Success, "Packaging station should start.");
        packagingStation.Tick(5);
        int packagedUnits = OutputQuantity(packagingStation, "item.neon_wafer_pouch");
        TestAssert.Equal(3, packagedUnits, "Packaging should produce starter pouches.");
        events.Add("package");

        ProductListingService listings = new();
        KnownProductSaveState listing = listings.SetAskingPrice(save, ProductId, mixed.VariantId, orderResult.Order!.Budget, mixed.VariantName);
        listings.SetListed(save, ProductId, mixed.VariantId, true, mixed.VariantName);
        listing.Quality = 0.75f;
        listing.SuggestedPrice = orderResult.Order.Budget;
        listing.Risk = mixed.RiskScore;
        listing.CreatedAtWorldMinute = orderMinute;
        listing.EffectIds.AddRange(mixed.Effects);
        listing.AdditiveHistoryIds.AddRange(mixed.AdditiveHistory);

        var wallet = new MoneyWallet();
        var saleService = new DirectSaleService();
        var offer = new DirectSaleOffer(
            ProductId,
            mixed.Effects,
            CustomerStandard.High,
            suggestedUnitPrice: orderResult.Order.Budget,
            askingUnitPrice: orderResult.Order.Budget,
            currentRisk: mixed.RiskScore / 100.0,
            dependencePotential: 0.2);

        DirectSaleResult directSale = saleService.ResolveOffer(customer, customerState, offer, acceptanceRoll: 0.0, policeRoll: 1.0);
        TestAssert.True(directSale.Accepted, "Direct sale should be accepted with deterministic favorable inputs.");
        TestAssert.True(wallet.AddCash(directSale.CashDelta).Success, "Direct sale cash should enter the wallet.");
        packagedUnits--;
        events.Add("direct_sale_cash");

        TestAssert.True(wallet.DepositAtm(100, currentWeek: 1).Success, "ATM deposit should move cash into account balance.");
        TestAssert.Equal(100, wallet.AccountBalance, "ATM deposit should update account balance before property purchase.");
        events.Add("atm_deposit");

        var propertyCatalog = new PropertyCatalog(new[]
        {
            new PropertyDefinition(
                PropertyId,
                "Tide Motel Room",
                price: 75,
                DistrictId,
                new BuildableSize(4, 5),
                loadingBays: 0,
                employeeCap: 1,
                baseTemperatureCelsius: 20m,
                hasWater: true,
                hasPower: true,
                supportedFeatures: new[] { PropertyFeatures.Storage, PropertyFeatures.Stations })
        });
        var portfolio = new PropertyPortfolio();
        var propertyPurchase = new PropertyPurchaseService(propertyCatalog);
        PropertyPurchaseResult purchaseResult = propertyPurchase.TryPurchase(
            portfolio,
            new StableId(PropertyId),
            new MoneyWalletPropertyPurchaseContext(wallet, new[] { DistrictId }));
        TestAssert.True(purchaseResult.Success, "Deposited account funds should buy the motel room through wallet-backed property glue.");
        TestAssert.True(portfolio.IsOwned(PropertyId), "Property portfolio should own the motel after purchase.");
        events.Add("buy_motel");

        TestAssert.True(wallet.SpendCash(30).Success, "Supplier order should reserve cash for fictional restock supplies.");
        save.Suppliers.Entries.Add(new SupplierSaveState
        {
            SupplierId = SupplierId,
            IsKnown = true,
            IsUnlocked = true,
            Relationship = 5,
            Debt = 0,
            Orders =
            {
                new SupplierOrderSaveState
                {
                    OrderId = "order.slice.001",
                    DeadDropId = "location.drop.rust_quay_newsbox",
                    ReadyAtWorldMinute = orderMinute + 30,
                    IsCollected = false,
                    Items =
                    {
                        new ItemStackSaveState
                        {
                            StackId = "stack.supplier.additive.001",
                            SlotId = "drop.slot.001",
                            ItemId = AdditiveId,
                            Quantity = 2
                        }
                    }
                }
            }
        });
        events.Add("supplier_order");

        var brokerDefinition = new BrokerDefinition(BrokerId, "Joss Signal", DistrictId, hireCost: 500, revenueCutRate: 0.20m, inventorySlots: 4, customerCap: 3);
        var brokerState = new BrokerState(BrokerId);
        var brokerService = new BrokerService();
        BrokerActionResult hireResult = brokerService.Hire(brokerDefinition, brokerState, wallet.Cash);
        TestAssert.True(hireResult.Success, "Broker should be hireable after the direct sale leaves enough cash.");
        TestAssert.True(wallet.SpendCash(brokerDefinition.HireCost).Success, "Broker hire cost should leave the player wallet.");
        TestAssert.True(brokerService.AssignCustomer(brokerDefinition, brokerState, CustomerId).Success, "Broker should accept the unlocked customer assignment.");
        events.Add("broker_hire");

        BrokerActionResult stockResult = brokerService.StockInventory(
            brokerDefinition,
            brokerState,
            new BrokerStockRequest(
                "stack.broker.neon_wafer.001",
                ProductId,
                mixed.VariantId,
                packageCount: 1,
                unitsPerPackage: packagedUnits,
                unitPrice: 100,
                isListed: false,
                effectIds: mixed.Effects));
        TestAssert.True(stockResult.Success, "Broker should accept remaining packaged units.");
        packagedUnits = 0;

        BrokerSalesTickResult brokerTick = brokerService.SimulateSalesTick(
            brokerDefinition,
            brokerState,
            new[]
            {
                new BrokerCustomerDemand(CustomerId, isUnlocked: true, unitsRequested: 1)
                    .AcceptsProduct(ProductId)
                    .PrefersEffect("effect.glow")
            });
        TestAssert.Equal(1, brokerTick.UnitsSold, "Broker should sell one unit on the deterministic tick.");

        BrokerActionResult collectResult = brokerService.CollectCash(brokerDefinition, brokerState);
        TestAssert.True(collectResult.Success, "Broker cash should be collectible.");
        TestAssert.True(wallet.AddCash(collectResult.Amount).Success, "Collected broker earnings should enter the wallet.");
        events.Add("broker_sale");

        PopulateSave(save, wallet, customerState, mixed, portfolio, brokerState, brokerTick, orderMinute);
        SaveGame roundTripped = new SaveGameSerializer().Deserialize(new SaveGameSerializer().Serialize(save));

        TestAssert.Equal(SaveGame.CurrentSchemaVersion, roundTripped.SchemaVersion, "Save schema version should round-trip.");
        TestAssert.Equal(PropertyId, roundTripped.Player.CurrentPropertyId, "Loaded save should keep motel as current property.");
        TestAssert.Equal(wallet.Cash, roundTripped.Money.Cash, "Loaded save should preserve cash after broker collection.");
        TestAssert.Equal(wallet.AccountBalance, roundTripped.Money.AccountBalance, "Loaded save should preserve account balance after motel purchase.");
        TestAssert.Equal(ProductId, roundTripped.KnownProducts.Products.Single().ProductId, "Loaded save should preserve known product stable ID.");
        TestAssert.Equal(SupplierId, roundTripped.Suppliers.Entries.Single().SupplierId, "Loaded save should preserve supplier order stable ID.");
        TestAssert.Equal(BrokerId, roundTripped.Brokers.Entries.Single().BrokerId, "Loaded save should preserve broker stable ID.");
        TestAssert.Equal(1, roundTripped.Inventory.Containers.Single(container => container.ContainerId == "container.broker.joss_signal").Stacks.Single().Quantity, "Loaded save should preserve broker's remaining sale unit.");
        TestAssert.True(events.SequenceEqual(new[]
        {
            "new_game",
            "tutorial_customer_unlocked",
            "first_order",
            "first_product",
            "mix",
            "package",
            "direct_sale_cash",
            "atm_deposit",
            "buy_motel",
            "supplier_order",
            "broker_hire",
            "broker_sale"
        }), "Scenario should execute the MVP vertical slice in order.");
    }

    private static SaveGame CreateNewGameSave()
    {
        return new SaveGame
        {
            Slot = "integration_vertical_slice",
            Player = new PlayerSaveState
            {
                PlayerId = "player.primary",
                CurrentDistrictId = DistrictId
            },
            WorldTime = new WorldTimeSaveState
            {
                WorldMinute = 0,
                Day = 1,
                Week = 1,
                MinuteOfDay = 8 * 60,
                TimeScale = 1f
            },
            Rank = new RankSaveState
            {
                RankBandId = "rank.drifter",
                Tier = 1
            }
        };
    }

    private static CustomerDefinition CreateCustomer()
    {
        return new CustomerDefinition(
            CustomerId,
            "Mira Quay",
            DistrictId,
            CustomerStandard.Low,
            new[] { "effect.calm", "effect.glow" },
            new Dictionary<string, double> { { ProductId, 0.9 } },
            baseBudget: 700,
            minOrdersPerWeek: 1,
            maxOrdersPerWeek: 3,
            orderTimeMinute: (19 * 60) + 30,
            preferredDay: GameWeekDay.Tuesday,
            callPoliceChance: 0.0,
            relationship: 0.75,
            dependence: 0.1);
    }

    private static ProductVariant CreateBaseVariant()
    {
        return new ProductVariant
        {
            ProductDefinitionId = ProductId,
            VariantId = ProductVariantIds.FromName(ProductId, "Calm Wafer"),
            VariantName = "Calm Wafer",
            BaseValue = 35,
            BaseRisk = 1,
            QualityValueMultiplier = 1.1f,
            MaxEffects = 4,
            Effects = new List<string> { "effect.calm" }
        };
    }

    private static MixingRegistry CreateMixingRegistry()
    {
        return new MixingRegistry(
            new[]
            {
                new EffectDefinition("effect.calm", "Calm", 8, 0, "Fictional comfort effect."),
                new EffectDefinition("effect.glow", "Glow", 12, 3, "Fictional visual effect.")
            },
            new[]
            {
                new AdditiveDefinition(AdditiveId, "Lumen Salt", 2, "tutorial", "effect.glow", Array.Empty<EffectReplacementRule>())
            });
    }

    private static ProductionStation CreateStation(string stationTypeId, string recipeId)
    {
        StationTypeCatalog stationTypes = StationTypeCatalog.CreateDefault();
        RecipeCatalog recipes = new(new[]
        {
            new RecipeDefinition
            {
                Id = "recipe.slice.first_product",
                DisplayName = "Tutorial Neon Wafer Base",
                StationTypeId = "station.grow_pod",
                DurationSeconds = 10,
                OperatorRole = "Grower",
                Inputs = { new RecipeItemStack("item.tutorial_starter_kit", 1) },
                Outputs = { new RecipeItemStack("item.neon_wafer_base", 3) }
            },
            new RecipeDefinition
            {
                Id = "recipe.slice.package_pouch",
                DisplayName = "Tutorial Neon Wafer Pouch",
                StationTypeId = "station.packaging_bench",
                DurationSeconds = 5,
                OperatorRole = "Handler",
                Inputs = { new RecipeItemStack("item.neon_wafer_mixed", 3) },
                Outputs = { new RecipeItemStack("item.neon_wafer_pouch", 3) }
            }
        });

        TestAssert.True(stationTypes.TryGet(new StableId(stationTypeId), out StationDefinition? definition) && definition is not null, "Station definition should exist.");
        var station = new ProductionStation("station.instance.vertical_slice", definition!, recipes);
        station.AssignRecipe(new StableId(recipeId));
        return station;
    }

    private static void PopulateSave(
        SaveGame save,
        MoneyWallet wallet,
        CustomerState customerState,
        ProductVariant mixed,
        PropertyPortfolio portfolio,
        BrokerState brokerState,
        BrokerSalesTickResult brokerTick,
        long orderMinute)
    {
        save.Player.CurrentPropertyId = PropertyId;
        save.WorldTime.WorldMinute = orderMinute + 60;
        save.WorldTime.Day = 2;
        save.WorldTime.Week = 1;
        save.WorldTime.MinuteOfDay = (int)((orderMinute + 60) % CustomerDemandService.MinutesPerDay);
        save.Money.Cash = wallet.Cash;
        save.Money.AccountBalance = wallet.AccountBalance;
        save.Money.WeeklyDepositCap = MoneyWallet.DefaultWeeklyAtmDepositCap;
        save.Money.DepositedThisWeek = wallet.AtmDepositedThisWeek;
        save.Rank.UnlockIds.Add("unlock.first_broker");

        save.Customers.Entries.Add(new CustomerSaveState
        {
            CustomerId = CustomerId,
            IsKnown = true,
            IsUnlocked = customerState.IsUnlocked,
            Relationship = (int)Math.Round(customerState.Relationship * 100.0, MidpointRounding.AwayFromZero),
            Dependence = (int)Math.Round(customerState.Dependence * 100.0, MidpointRounding.AwayFromZero),
            NextOrderWorldMinute = orderMinute + CustomerDemandService.MinutesPerDay,
            AssignedBrokerId = BrokerId
        });

        save.Properties.Entries.AddRange(portfolio.OwnedProperties.Keys.Select(propertyId => new PropertySaveState
        {
            PropertyId = propertyId,
            IsOwned = true,
            HasPower = true,
            HasWater = true,
            PlacedObjects =
            {
                new PlacedObjectSaveState
                {
                    ObjectInstanceId = "object.station.packaging_bench.001",
                    DefinitionId = "station.packaging_bench",
                    AnchorId = "tile.001",
                    LinkedStationId = "station.instance.vertical_slice"
                }
            }
        }));

        save.Brokers.Entries.Add(new BrokerSaveState
        {
            BrokerId = BrokerId,
            IsHired = brokerState.IsHired,
            StoredCash = brokerState.StoredCash,
            InventoryContainerId = "container.broker.joss_signal",
            AssignedCustomerIds = { CustomerId }
        });

        save.Inventory.Containers.Add(new InventoryContainerSaveState
        {
            ContainerId = "container.player.pack",
            OwnerStableId = "player.primary",
            LocationStableId = "location.player",
            SlotCount = 12,
            Stacks =
            {
                new ItemStackSaveState
                {
                    StackId = "stack.supplier.pending_marker",
                    SlotId = "pack.slot.001",
                    ItemId = "item.order_receipt",
                    Quantity = 1
                }
            }
        });

        save.Inventory.Containers.Add(new InventoryContainerSaveState
        {
            ContainerId = "container.broker.joss_signal",
            OwnerStableId = BrokerId,
            LocationStableId = PropertyId,
            SlotCount = 4,
            Stacks =
            {
                new ItemStackSaveState
                {
                    StackId = "stack.broker.neon_wafer.remaining",
                    SlotId = "broker.slot.001",
                    ItemId = "item.neon_wafer_pouch",
                    Quantity = brokerState.Inventory.Single().SaleUnitCount,
                    ProductMetadata = new ProductItemMetadataSaveState
                    {
                        ProductId = ProductId,
                        VariantId = mixed.VariantId,
                        VariantName = mixed.VariantName,
                        PackageId = PackageId,
                        Quality = 0.75f,
                        UnitCount = 1,
                        Value = brokerTick.Sales.Single().UnitPrice,
                        Risk = mixed.RiskScore,
                        EffectIds = { mixed.Effects[0], mixed.Effects[1] },
                        AdditiveHistoryIds = { AdditiveId },
                        CreatedAtWorldMinute = orderMinute
                    }
                }
            }
        });
    }

    private static int OutputQuantity(ProductionStation station, string itemId)
    {
        var id = new StableId(itemId);
        return station.OutputSlots
            .SelectMany(slot => slot.Stacks)
            .Where(stack => stack.ItemId == id)
            .Sum(stack => stack.Quantity);
    }
}
