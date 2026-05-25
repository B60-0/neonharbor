namespace NeonHarbor.Gameplay.Feedback;

public static class PlaceholderFeedbackCatalog
{
    public static FeedbackCueRegistry CreateCueRegistry()
    {
        return new FeedbackCueRegistry(new[]
        {
            Cue(FeedbackEventIds.ItemPickup, FeedbackEventKind.ItemPickup, "ui.feedback.item_pickup", 20),
            Cue(FeedbackEventIds.SaleSucceeded, FeedbackEventKind.SaleSucceeded, "ui.feedback.sale.succeeded", 40),
            Cue(FeedbackEventIds.SaleFailed, FeedbackEventKind.SaleFailed, "ui.feedback.sale.failed", 50),
            Cue(FeedbackEventIds.RankUp, FeedbackEventKind.RankUp, "ui.feedback.rank_up", 80),
            Cue(FeedbackEventIds.OrderReceived, FeedbackEventKind.OrderReceived, "ui.feedback.order_received", 35),
            Cue(FeedbackEventIds.StationComplete, FeedbackEventKind.StationComplete, "ui.feedback.station_complete", 45),
            Cue(FeedbackEventIds.PoliceSuspicion, FeedbackEventKind.PoliceSuspicion, "ui.feedback.police_suspicion", 70),
            Cue(FeedbackEventIds.WantedLevelChanged, FeedbackEventKind.WantedLevelChanged, "ui.feedback.wanted_level_changed", 90),
            Cue(FeedbackEventIds.WeatherTransition, FeedbackEventKind.WeatherTransition, "ui.feedback.weather_transition", 15),
            Cue(FeedbackEventIds.VehicleEntered, FeedbackEventKind.VehicleEntered, "ui.feedback.vehicle_entered", 20),
            Cue(FeedbackEventIds.VehicleExited, FeedbackEventKind.VehicleExited, "ui.feedback.vehicle_exited", 20),
            Cue(FeedbackEventIds.BrokerSale, FeedbackEventKind.BrokerSale, "ui.feedback.broker_sale", 35),
            Cue(FeedbackEventIds.SupplierDropReady, FeedbackEventKind.SupplierDropReady, "ui.feedback.supplier_drop_ready", 40),
            Cue(FeedbackEventIds.RivalEvent, FeedbackEventKind.RivalEvent, "ui.feedback.rival_event", 75)
        });
    }

    public static PlaceholderFeedbackAssetRegistry CreateAssetRegistry()
    {
        FeedbackCueRegistry cues = CreateCueRegistry();
        return new PlaceholderFeedbackAssetRegistry(
            cues.Definitions.Values.Select(cue => new PlaceholderSoundCue(cue.SoundCueId)),
            cues.Definitions.Values.Select(cue => new PlaceholderVfxCue(cue.VfxCueId)));
    }

    private static FeedbackCueDefinition Cue(
        string eventId,
        FeedbackEventKind kind,
        string uiToken,
        int priority)
    {
        string suffix = eventId.Substring("feedback.".Length);
        return new FeedbackCueDefinition(
            eventId,
            kind,
            "sound." + suffix,
            "vfx." + suffix,
            uiToken,
            priority);
    }
}
