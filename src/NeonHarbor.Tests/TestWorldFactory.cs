using System;
using NeonHarbor.World.Districts;

namespace NeonHarbor.Tests;

internal static class TestWorldFactory
{
    public static DistrictDefinition RustQuay()
    {
        return new DistrictDefinition
        {
            Id = "rust_quay",
            DisplayName = "Rust Quay",
            UnlockStage = "Tutorial",
            CustomerStandardRange = "Very Low to Low",
            Identity = "Motel row and first safehouse.",
            BasePolicePressure = 0.15f,
            RivalInfluence = 0.05f,
            UnlockCondition = new DistrictUnlockCondition { AlwaysUnlocked = true },
            CustomerIds = new[] { "cust_nia", "cust_ollie" },
            SupplierIds = new[] { "vendor_mara" },
            DeadDropCandidates = new[]
            {
                Location("dd_rust_quay_drain", "Drain Locker", 8f, 4f, "cool", "hidden")
            },
            Checkpoints = new[]
            {
                new CheckpointLocationDefinition
                {
                    Id = "checkpoint_rust_quay_bridge",
                    DisplayName = "Quay Bridge Checkpoint",
                    Coordinate = new MapCoordinate(20f, 0f),
                    Schedule = new CheckpointSchedule { StartHour = 20, EndHour = 2 }
                }
            },
            Vendors = new[] { Location("vendor_quaystop", "Quaystop Counter", 2f, 1f, "legal") },
            Properties = new[] { Location("prop_tide_motel_room", "Tide Motel Room", 4f, 3f, "safehouse") },
            DiscoveryLocations = new[] { Location("graffiti_rust_quay_01", "Motel Back Wall", 5f, 2f, "graffiti") }
        };
    }

    public static DistrictDefinition LanternRow()
    {
        return new DistrictDefinition
        {
            Id = "lantern_row",
            DisplayName = "Lantern Row",
            UnlockStage = "Early",
            CustomerStandardRange = "Low",
            Identity = "Apartments, diners, old retail, and broker expansion.",
            BasePolicePressure = 0.28f,
            RivalInfluence = 0.18f,
            UnlockCondition = new DistrictUnlockCondition
            {
                RequiredRankBand = "Drifter",
                RequiredRankTier = 3,
                RequiredContactIds = new[] { "contact_mara" }
            },
            CustomerIds = new[] { "cust_joss", "cust_lumi" },
            DeadDropCandidates = new[] { Location("dd_lantern_newsbox", "Lantern Newsbox", 42f, 6f, "street") },
            Checkpoints = Array.Empty<CheckpointLocationDefinition>(),
            Vendors = new[] { Location("vendor_lantern_parts", "Lantern Parts Desk", 44f, 10f, "tools") },
            Properties = new[] { Location("prop_orchid_flat", "Orchid Flat", 46f, 12f, "apartment") },
            DiscoveryLocations = new[] { Location("graffiti_lantern_01", "Diner Alley Wall", 48f, 9f, "graffiti") }
        };
    }

    public static DistrictDefinition StormDrains()
    {
        return new DistrictDefinition
        {
            Id = "storm_drains",
            DisplayName = "Storm Drains",
            UnlockStage = "Special",
            CustomerStandardRange = "Contextual",
            Identity = "Hidden cool-temperature traversal and property spaces.",
            BasePolicePressure = 0.08f,
            RivalInfluence = 0.12f,
            UnlockCondition = new DistrictUnlockCondition
            {
                RequiredStoryFlagIds = new[] { "story_found_drain_key" }
            },
            CustomerIds = Array.Empty<string>(),
            SupplierIds = new[] { "vendor_sable" },
            DeadDropCandidates = new[] { Location("dd_drain_cistern", "Cistern Cache", -10f, -12f, "underground") },
            Checkpoints = Array.Empty<CheckpointLocationDefinition>(),
            Vendors = Array.Empty<DistrictLocationDefinition>(),
            Properties = new[] { Location("prop_cool_vault", "Cool Vault", -14f, -15f, "cool") },
            DiscoveryLocations = new[] { Location("discovery_drain_mural", "Floodgate Mural", -12f, -11f, "discovery") }
        };
    }

    private static DistrictLocationDefinition Location(string id, string name, float x, float y, params string[] tags)
    {
        return new DistrictLocationDefinition
        {
            Id = id,
            DisplayName = name,
            Coordinate = new MapCoordinate(x, y),
            Tags = tags
        };
    }
}
