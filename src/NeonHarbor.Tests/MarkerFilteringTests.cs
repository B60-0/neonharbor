using System;
using System.Collections.Generic;
using System.Linq;
using NeonHarbor.World.Districts;
using NeonHarbor.World.Markers;

namespace NeonHarbor.Tests;

internal static class MarkerFilteringTests
{
    public static void FiltersMarkers()
    {
        var rustQuay = TestWorldFactory.RustQuay();
        var lanternRow = TestWorldFactory.LanternRow();
        var districtManager = new DistrictManager(new[] { rustQuay, lanternRow });
        districtManager.EvaluateUnlocks(new DistrictProgressionState());

        var markers = new MapMarkerManager();
        markers.RegisterDistrictMarkers(rustQuay);
        markers.RegisterDistrictMarkers(lanternRow);
        markers.Register(new MapMarker
        {
            Id = "marker.vehicle_player_van",
            Kind = MapMarkerKind.Vehicle,
            DistrictId = "rust_quay",
            DisplayName = "Player Van",
            Coordinate = new MapCoordinate(6f, 8f),
            RequiresUnlockedDistrict = true
        });
        markers.Register(new MapMarker
        {
            Id = "marker.objective_first_sale",
            Kind = MapMarkerKind.Objective,
            DistrictId = "lantern_row",
            DisplayName = "Meet Sable",
            Coordinate = new MapCoordinate(40f, 4f),
            RequiresUnlockedDistrict = false
        });

        var visible = markers.GetVisibleMarkers(new MapMarkerFilter
        {
            UnlockedDistrictIds = districtManager.GetUnlockedDistrictIds()
        });

        TestAssert.True(visible.Any(marker => marker.Id == "marker.prop_tide_motel_room"), "Unlocked district property should be visible.");
        TestAssert.True(visible.Any(marker => marker.Id == "marker.vehicle_player_van"), "Unlocked district vehicle should be visible.");
        TestAssert.True(visible.Any(marker => marker.Id == "marker.objective_first_sale"), "Objective markers may opt out of district unlock filtering.");
        TestAssert.False(visible.Any(marker => marker.Id == "marker.dd_rust_quay_drain"), "Undiscovered dead drops should be hidden by default.");
        TestAssert.False(visible.Any(marker => marker.Id == "marker.prop_orchid_flat"), "Locked district property should be hidden.");
        TestAssert.False(visible.Any(marker => marker.Kind == MapMarkerKind.PoliceCheckpoint), "Inactive checkpoints should be hidden by default.");

        var vendorsOnly = markers.GetVisibleMarkers(new MapMarkerFilter
        {
            Kinds = new HashSet<MapMarkerKind>(new[] { MapMarkerKind.Vendor }),
            UnlockedDistrictIds = districtManager.GetUnlockedDistrictIds()
        });
        TestAssert.Equal(1, vendorsOnly.Count, "Only one vendor should be visible in unlocked districts.");
        TestAssert.Equal(MapMarkerKind.Vendor, vendorsOnly[0].Kind, "Kind filtering should only return vendors.");

        var withHidden = markers.GetVisibleMarkers(new MapMarkerFilter
        {
            IncludeUndiscovered = true,
            IncludeInactive = true,
            UnlockedDistrictIds = districtManager.GetUnlockedDistrictIds()
        });
        TestAssert.True(withHidden.Any(marker => marker.Id == "marker.dd_rust_quay_drain"), "Debug filters should reveal undiscovered dead drops.");
        TestAssert.True(withHidden.Any(marker => marker.Kind == MapMarkerKind.PoliceCheckpoint), "Debug filters should reveal inactive checkpoints.");

        var legacyRegistry = new MarkerRegistry();
        legacyRegistry.Upsert(new MapMarker("marker.vehicle.test", "vehicle", "vehicle.test", "Test Van", "parking.test", new MapPosition(1f, 2f, 0f)));
        TestAssert.Equal(1, legacyRegistry.GetByCategory("vehicle").Count, "Legacy category filtering should remain compatible.");
    }

    public static void RefreshesCheckpointActivity()
    {
        var rustQuay = TestWorldFactory.RustQuay();
        var markers = new MapMarkerManager();
        markers.RegisterDistrictMarkers(rustQuay);

        markers.RefreshCheckpointActivity(rustQuay, dayOfWeek: 2, hour: 21);
        var active = markers.GetVisibleMarkers(new MapMarkerFilter
        {
            IncludeInactive = false,
            UnlockedDistrictIds = new HashSet<string>(new[] { "rust_quay" }, StringComparer.Ordinal)
        });
        TestAssert.True(active.Any(marker => marker.Id == "marker.checkpoint_rust_quay_bridge"), "Night checkpoint should be active.");

        markers.RefreshCheckpointActivity(rustQuay, dayOfWeek: 2, hour: 9);
        var daytime = markers.GetVisibleMarkers(new MapMarkerFilter
        {
            IncludeInactive = false,
            UnlockedDistrictIds = new HashSet<string>(new[] { "rust_quay" }, StringComparer.Ordinal)
        });
        TestAssert.False(daytime.Any(marker => marker.Id == "marker.checkpoint_rust_quay_bridge"), "Daytime checkpoint should be inactive.");
    }
}
