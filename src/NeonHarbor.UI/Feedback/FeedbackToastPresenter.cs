using NeonHarbor.Gameplay.Feedback;

namespace NeonHarbor.UI.Feedback;

public sealed class FeedbackToastPresenter
{
    private readonly FeedbackCueRegistry cueRegistry;

    public FeedbackToastPresenter(FeedbackCueRegistry cueRegistry)
    {
        this.cueRegistry = cueRegistry;
    }

    public FeedbackToastViewModel BuildToast(FeedbackEvent feedbackEvent)
    {
        if (!cueRegistry.TryGet(feedbackEvent.EventId, out FeedbackCueDefinition? cue) || cue is null)
        {
            return new FeedbackToastViewModel
            {
                Sequence = feedbackEvent.Sequence,
                EventId = feedbackEvent.EventId,
                TextToken = "ui.feedback.generic",
                IconKey = "feedback",
                Priority = 0
            };
        }

        return new FeedbackToastViewModel
        {
            Sequence = feedbackEvent.Sequence,
            EventId = feedbackEvent.EventId,
            TextToken = cue.UiToken,
            IconKey = IconKeyFor(feedbackEvent.Kind),
            Priority = cue.Priority
        };
    }

    private static string IconKeyFor(FeedbackEventKind kind)
    {
        return kind switch
        {
            FeedbackEventKind.ItemPickup => "inventory",
            FeedbackEventKind.SaleSucceeded => "sale_success",
            FeedbackEventKind.SaleFailed => "sale_failed",
            FeedbackEventKind.RankUp => "rank",
            FeedbackEventKind.OrderReceived => "message",
            FeedbackEventKind.StationComplete => "station",
            FeedbackEventKind.PoliceSuspicion => "police",
            FeedbackEventKind.WantedLevelChanged => "wanted",
            FeedbackEventKind.WeatherTransition => "weather",
            FeedbackEventKind.VehicleEntered => "vehicle",
            FeedbackEventKind.VehicleExited => "vehicle",
            FeedbackEventKind.BrokerSale => "broker",
            FeedbackEventKind.SupplierDropReady => "drop",
            FeedbackEventKind.RivalEvent => "rival",
            _ => "feedback"
        };
    }
}
