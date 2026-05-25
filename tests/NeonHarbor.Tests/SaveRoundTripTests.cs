using System;
using System.Linq;
using NeonHarbor.Core.Save;

namespace NeonHarbor.Tests;

internal static class SaveRoundTripTests
{
    public static void SerializationRoundTripPreservesAllSectionsAndStableIds()
    {
        var serializer = new SaveGameSerializer();
        var original = SaveGameTestFactory.CreatePopulatedSave();

        var json = serializer.Serialize(original);
        var roundTripped = serializer.Deserialize(json);

        TestAssert.Equal(SaveGame.CurrentSchemaVersion, roundTripped.SchemaVersion, "Schema version should survive round trip.");
        TestAssert.Equal("player_primary", roundTripped.Player.PlayerId, "Player stable ID should survive round trip.");
        TestAssert.Equal("item_bloom_pouch", roundTripped.Inventory.Containers.Single().Stacks.Single().ItemId, "Inventory item stable ID should survive round trip.");
        TestAssert.Equal(500, roundTripped.Money.Cash, "Cash should survive round trip.");
        TestAssert.Equal("rank_drifter", roundTripped.Rank.RankBandId, "Rank stable ID should survive round trip.");
        TestAssert.Equal("product_bloom_amber", roundTripped.KnownProducts.Products.Single().ProductId, "Known product stable ID should survive round trip.");
        TestAssert.Equal("cust_rust_001", roundTripped.Customers.Entries.Single().CustomerId, "Customer stable ID should survive round trip.");
        TestAssert.Equal("broker_lantern_001", roundTripped.Brokers.Entries.Single().BrokerId, "Broker stable ID should survive round trip.");
        TestAssert.Equal("supplier_quay_kits", roundTripped.Suppliers.Entries.Single().SupplierId, "Supplier stable ID should survive round trip.");
        TestAssert.Equal("property_tide_motel_room", roundTripped.Properties.Entries.Single().PropertyId, "Property stable ID should survive round trip.");
        TestAssert.Equal("quest.tutorial.raincheck", roundTripped.Quests.Entries.Single().QuestId, "Quest stable ID should survive round trip.");
        TestAssert.True(roundTripped.Quests.Entries.Single().CompletedStepIds.Contains("step.tutorial.collect_cash"), "Quest completed step stable IDs should survive round trip.");
        TestAssert.Equal("business_glass_laundry", roundTripped.Businesses.Entries.Single().BusinessId, "Business stable ID should survive round trip.");
        TestAssert.Equal("vehicle_rust_van", roundTripped.Vehicles.Entries.Single().VehicleId, "Vehicle stable ID should survive round trip.");
        TestAssert.Equal("suspicious", roundTripped.Police.State, "Police state should survive round trip.");
        TestAssert.Equal("weather_light_rain", roundTripped.Weather.WeatherId, "Weather stable ID should survive round trip.");
        TestAssert.Equal("rival_blacklight_syndicate", roundTripped.RivalFaction.FactionId, "Rival faction stable ID should survive round trip.");
        TestAssert.Equal(840L, roundTripped.WorldTime.WorldMinute, "World time should survive round trip.");
    }

    public static void SerializedSaveUsesStableIdFieldsInsteadOfIndexFields()
    {
        var serializer = new SaveGameSerializer();
        var json = serializer.Serialize(SaveGameTestFactory.CreatePopulatedSave());

        TestAssert.True(json.Contains("\"customerId\""), "Save should contain customer stable ID field.");
        TestAssert.True(json.Contains("\"brokerId\""), "Save should contain broker stable ID field.");
        TestAssert.True(json.Contains("\"supplierId\""), "Save should contain supplier stable ID field.");
        TestAssert.True(json.Contains("\"propertyId\""), "Save should contain property stable ID field.");
        TestAssert.True(json.Contains("\"questId\""), "Save should contain quest stable ID field.");
        TestAssert.True(json.Contains("\"businessId\""), "Save should contain business stable ID field.");
        TestAssert.True(json.Contains("\"vehicleId\""), "Save should contain vehicle stable ID field.");
        TestAssert.True(json.IndexOf("\"customerIndex\"", StringComparison.OrdinalIgnoreCase) < 0, "Save must not store customer indexes.");
        TestAssert.True(json.IndexOf("\"brokerIndex\"", StringComparison.OrdinalIgnoreCase) < 0, "Save must not store broker indexes.");
        TestAssert.True(json.IndexOf("\"supplierIndex\"", StringComparison.OrdinalIgnoreCase) < 0, "Save must not store supplier indexes.");
        TestAssert.True(json.IndexOf("\"propertyIndex\"", StringComparison.OrdinalIgnoreCase) < 0, "Save must not store property indexes.");
        TestAssert.True(json.IndexOf("\"questIndex\"", StringComparison.OrdinalIgnoreCase) < 0, "Save must not store quest indexes.");
        TestAssert.True(json.IndexOf("\"businessIndex\"", StringComparison.OrdinalIgnoreCase) < 0, "Save must not store business indexes.");
        TestAssert.True(json.IndexOf("\"vehicleIndex\"", StringComparison.OrdinalIgnoreCase) < 0, "Save must not store vehicle indexes.");
    }
}
