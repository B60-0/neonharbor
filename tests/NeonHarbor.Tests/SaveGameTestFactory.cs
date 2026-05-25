using NeonHarbor.Core.Save;

namespace NeonHarbor.Tests;

internal static class SaveGameTestFactory
{
    public static SaveGame CreatePopulatedSave(string slot = "slot_one")
    {
        return new SaveGame
        {
            Slot = slot,
            Player = new PlayerSaveState
            {
                PlayerId = "player_primary",
                CurrentDistrictId = "district_rust_quay",
                CurrentPropertyId = "property_tide_motel_room",
                ActiveVehicleInstanceId = "vehinst_001",
                Position = new SerializableVector3 { X = 1, Y = 2, Z = 3 }
            },
            Inventory = new InventorySaveState
            {
                Containers =
                {
                    new InventoryContainerSaveState
                    {
                        ContainerId = "container_player_pack",
                        OwnerStableId = "player_primary",
                        LocationStableId = "location_player",
                        SlotCount = 12,
                        Stacks =
                        {
                            new ItemStackSaveState
                            {
                                StackId = "stack_001",
                                SlotId = "pack_slot_a",
                                ItemId = "item_bloom_pouch",
                                Quantity = 3,
                                ProductMetadata = new ProductItemMetadataSaveState
                                {
                                    ProductId = "product_bloom_amber",
                                    VariantId = "variant_bloom_calm_glow",
                                    VariantName = "Calm Glow Bloom",
                                    PackageId = "package_pouch",
                                    Quality = 0.75f,
                                    UnitCount = 1,
                                    Value = 120,
                                    Risk = 8,
                                    EffectIds = { "effect_calm", "effect_glow" },
                                    AdditiveHistoryIds = { "additive_lumen_salt" },
                                    CreatedAtWorldMinute = 480
                                }
                            }
                        }
                    }
                }
            },
            Money = new MoneySaveState
            {
                Cash = 500,
                AccountBalance = 1000,
                WeeklyDepositCap = 10000,
                DepositedThisWeek = 250,
                LaunderingInProcess = 100
            },
            Rank = new RankSaveState
            {
                RankBandId = "rank_drifter",
                Tier = 2,
                Xp = 150,
                UnlockIds = { "unlock_first_broker" }
            },
            KnownProducts = new KnownProductsSaveState
            {
                Products =
                {
                    new KnownProductSaveState
                    {
                        ProductId = "product_bloom_amber",
                        VariantId = "variant_bloom_calm_glow",
                        DisplayName = "Calm Glow Bloom",
                        AskingPrice = 140,
                        IsListed = true,
                        IsFavorite = true,
                        EffectIds = { "effect_calm", "effect_glow" },
                        AdditiveHistoryIds = { "additive_lumen_salt" }
                    }
                }
            },
            Customers = new CustomersSaveState
            {
                Entries =
                {
                    new CustomerSaveState
                    {
                        CustomerId = "cust_rust_001",
                        IsKnown = true,
                        IsUnlocked = true,
                        Relationship = 20,
                        Dependence = 5,
                        NextOrderWorldMinute = 900,
                        AssignedBrokerId = "broker_lantern_001"
                    }
                }
            },
            Brokers = new BrokersSaveState
            {
                Entries =
                {
                    new BrokerSaveState
                    {
                        BrokerId = "broker_lantern_001",
                        IsHired = true,
                        StoredCash = 75,
                        InventoryContainerId = "container_broker_lantern_001",
                        AssignedCustomerIds = { "cust_rust_001" }
                    }
                }
            },
            Suppliers = new SuppliersSaveState
            {
                Entries =
                {
                    new SupplierSaveState
                    {
                        SupplierId = "supplier_quay_kits",
                        IsKnown = true,
                        IsUnlocked = true,
                        Relationship = 10,
                        Debt = 0,
                        Orders =
                        {
                            new SupplierOrderSaveState
                            {
                                OrderId = "order_001",
                                DeadDropId = "drop_rust_quay_001",
                                ReadyAtWorldMinute = 960,
                                IsCollected = false,
                                Items =
                                {
                                    new ItemStackSaveState
                                    {
                                        StackId = "stack_order_001",
                                        SlotId = "drop_slot_a",
                                        ItemId = "item_seed_kit",
                                        Quantity = 2
                                    }
                                }
                            }
                        }
                    }
                }
            },
            Properties = new PropertiesSaveState
            {
                Entries =
                {
                    new PropertySaveState
                    {
                        PropertyId = "property_tide_motel_room",
                        IsOwned = true,
                        HasPower = true,
                        HasWater = true,
                        PlacedObjects =
                        {
                            new PlacedObjectSaveState
                            {
                                ObjectInstanceId = "object_001",
                                DefinitionId = "station_mixing_bench_mk1",
                                AnchorId = "tile_a1",
                                LinkedContainerId = "container_station_001",
                                LinkedStationId = "station_001"
                            }
                        }
                    }
                }
            },
            Quests = new QuestsSaveState
            {
                Entries =
                {
                    new QuestEntrySaveState
                    {
                        QuestId = "quest.tutorial.raincheck",
                        IsStarted = true,
                        CurrentStepIndex = 3,
                        CompletedStepIds =
                        {
                            "step.tutorial.move",
                            "step.tutorial.phone",
                            "step.tutorial.collect_cash"
                        },
                        SignalCounts =
                        {
                            new QuestSignalCountSaveState
                            {
                                SignalId = "tutorial.starting_cash_collected",
                                Count = 1
                            }
                        },
                        GrantedRewardIds = { "reward.tutorial.starting_cash" }
                    }
                }
            },
            Businesses = new BusinessesSaveState
            {
                Entries =
                {
                    new BusinessSaveState
                    {
                        BusinessId = "business_glass_laundry",
                        IsOwned = true,
                        PendingLaunderingAmount = 300,
                        LaunderingReadyAtWorldMinute = 2000,
                        StorageContainerId = "container_business_glass_laundry"
                    }
                }
            },
            Vehicles = new VehiclesSaveState
            {
                Entries =
                {
                    new VehicleSaveState
                    {
                        VehicleInstanceId = "vehinst_001",
                        VehicleId = "vehicle_rust_van",
                        IsOwned = true,
                        ParkingLocationId = "parking_tide_motel",
                        TrunkContainerId = "container_vehicle_trunk_001"
                    }
                }
            },
            Police = new PoliceSaveState
            {
                State = "suspicious",
                WantedLevel = 1,
                Suspicion = 30,
                EvasionEndsAtWorldMinute = 1200,
                ActiveCheckpointIds = { "checkpoint_rust_quay_bridge" }
            },
            Weather = new WeatherSaveState
            {
                WeatherId = "weather_light_rain",
                StartedAtWorldMinute = 700,
                NextTransitionWorldMinute = 1300,
                Seed = 42
            },
            RivalFaction = new RivalFactionSaveState
            {
                FactionId = "rival_blacklight_syndicate",
                State = "watching",
                TributeDueWorldMinute = 3000,
                DistrictInfluence =
                {
                    new DistrictInfluenceSaveState
                    {
                        DistrictId = "district_rust_quay",
                        Influence = 15
                    }
                },
                PendingEvents =
                {
                    new RivalEventSaveState
                    {
                        EventId = "rival_event_001",
                        EventDefId = "rival_event_warning_call",
                        DistrictId = "district_rust_quay",
                        ScheduledWorldMinute = 1800
                    }
                }
            },
            WorldTime = new WorldTimeSaveState
            {
                WorldMinute = 840,
                Day = 1,
                Week = 1,
                MinuteOfDay = 840,
                TimeScale = 1f
            }
        };
    }

    public static SetSaveContentCatalog CreateCompleteCatalog()
    {
        return new SetSaveContentCatalog(new[]
        {
            (SaveContentKind.District, "district_rust_quay"),
            (SaveContentKind.Property, "property_tide_motel_room"),
            (SaveContentKind.RankBand, "rank_drifter"),
            (SaveContentKind.Location, "location_player"),
            (SaveContentKind.Item, "item_bloom_pouch"),
            (SaveContentKind.Item, "item_seed_kit"),
            (SaveContentKind.Product, "product_bloom_amber"),
            (SaveContentKind.Package, "package_pouch"),
            (SaveContentKind.Effect, "effect_calm"),
            (SaveContentKind.Effect, "effect_glow"),
            (SaveContentKind.Additive, "additive_lumen_salt"),
            (SaveContentKind.Customer, "cust_rust_001"),
            (SaveContentKind.Broker, "broker_lantern_001"),
            (SaveContentKind.Supplier, "supplier_quay_kits"),
            (SaveContentKind.Location, "drop_rust_quay_001"),
            (SaveContentKind.PlacedObject, "station_mixing_bench_mk1"),
            (SaveContentKind.Business, "business_glass_laundry"),
            (SaveContentKind.Vehicle, "vehicle_rust_van"),
            (SaveContentKind.Location, "parking_tide_motel"),
            (SaveContentKind.Checkpoint, "checkpoint_rust_quay_bridge"),
            (SaveContentKind.Weather, "weather_light_rain"),
            (SaveContentKind.RivalFaction, "rival_blacklight_syndicate"),
            (SaveContentKind.RivalEvent, "rival_event_warning_call")
        });
    }
}
