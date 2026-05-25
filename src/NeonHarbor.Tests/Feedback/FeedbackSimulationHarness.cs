using System;
using System.Collections.Generic;
using System.Linq;
using NeonHarbor.Gameplay.Feedback;
using NeonHarbor.UI.Feedback;

namespace NeonHarbor.Tests.Feedback
{
    internal static class FeedbackSimulationHarness
    {
        public static void EmitsEachFeedbackHookOnceInOrder()
        {
            FeedbackCueRegistry cueRegistry = PlaceholderFeedbackCatalog.CreateCueRegistry();
            PlaceholderFeedbackAssetRegistry assetRegistry = PlaceholderFeedbackCatalog.CreateAssetRegistry();
            var log = new FeedbackDebugLogSink();
            var service = new FeedbackService(cueRegistry, assetRegistry, log, log, new[] { log });

            var events = new List<FeedbackEvent>
            {
                service.ItemPickedUp("item.bloom_pack", 2, "world.pickup_cache"),
                service.SaleSucceeded("sale.direct.001", "customer.mira", 120),
                service.SaleFailed("sale.direct.002", "customer.mira", "sale.failure.no_stock"),
                service.RankedUp(1, 2),
                service.OrderReceived("order.mira.0001", "customer.mira"),
                service.StationCompleted("station.pack_bench", "recipe.bloom_pack"),
                service.PoliceSuspicionChanged("police.line_of_sight", 35),
                service.WantedLevelChanged(0, 1),
                service.WeatherTransitioned("weather.clear", "weather.light_rain"),
                service.VehicleEntered("vehicle.rill_runner"),
                service.VehicleExited("vehicle.rill_runner"),
                service.BrokerSaleCompleted("broker.lantern", "product.bloom", 85),
                service.SupplierDropReady("supplier.tidecache", "drop.tidecache.0001"),
                service.RivalEventRaised("rival_event.blacklight_probe", "district.rainmarket")
            };

            string[] expectedEventIds =
            {
                FeedbackEventIds.ItemPickup,
                FeedbackEventIds.SaleSucceeded,
                FeedbackEventIds.SaleFailed,
                FeedbackEventIds.RankUp,
                FeedbackEventIds.OrderReceived,
                FeedbackEventIds.StationComplete,
                FeedbackEventIds.PoliceSuspicion,
                FeedbackEventIds.WantedLevelChanged,
                FeedbackEventIds.WeatherTransition,
                FeedbackEventIds.VehicleEntered,
                FeedbackEventIds.VehicleExited,
                FeedbackEventIds.BrokerSale,
                FeedbackEventIds.SupplierDropReady,
                FeedbackEventIds.RivalEvent
            };

            AssertEx.Equal(expectedEventIds.Length, events.Count, "Harness should cover every feedback hook.");

            for (int index = 0; index < expectedEventIds.Length; index++)
            {
                long sequence = index + 1;
                AssertEx.Equal(sequence, events[index].Sequence, "Feedback sequence should increase by one.");
                AssertEx.Equal(expectedEventIds[index], events[index].EventId, "Feedback event ID should match hook order.");
            }

            List<string> eventEntries = log.Entries
                .Where(entry => entry.StartsWith("event:", StringComparison.Ordinal))
                .ToList();

            AssertEx.Equal(expectedEventIds.Length, eventEntries.Count, "Each hook should emit exactly one gameplay event.");
            AssertEx.Equal(expectedEventIds.Length * 3, log.Entries.Count, "Each event should produce event, sound, and VFX log entries.");

            var presenter = new FeedbackToastPresenter(cueRegistry);
            FeedbackToastViewModel rankToast = presenter.BuildToast(events[3]);
            AssertEx.Equal(FeedbackEventIds.RankUp, rankToast.EventId, "UI toast should preserve feedback event ID.");
            AssertEx.Equal("ui.feedback.rank_up", rankToast.TextToken, "UI toast should use placeholder text token.");
            AssertEx.Equal("rank", rankToast.IconKey, "UI toast should choose a stable placeholder icon key.");

            for (int index = 0; index < expectedEventIds.Length; index++)
            {
                long sequence = index + 1;
                string eventId = expectedEventIds[index];
                string suffix = eventId.Substring("feedback.".Length);
                int logIndex = index * 3;

                AssertEx.Equal("event:" + sequence + ":" + eventId, log.Entries[logIndex], "Event sink order should match hook order.");
                AssertEx.Equal("sound:" + sequence + ":sound." + suffix, log.Entries[logIndex + 1], "Audio placeholder should play after the event.");
                AssertEx.Equal("vfx:" + sequence + ":vfx." + suffix, log.Entries[logIndex + 2], "VFX placeholder should play after audio.");
            }
        }
    }
}
