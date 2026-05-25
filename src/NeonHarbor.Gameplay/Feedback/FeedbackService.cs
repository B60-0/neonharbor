using NeonHarbor.Core.Contracts;

namespace NeonHarbor.Gameplay.Feedback;

public sealed class FeedbackService
{
    private readonly FeedbackCueRegistry cueRegistry;
    private readonly IFeedbackAssetRegistry assetRegistry;
    private readonly IFeedbackAudioSink? audioSink;
    private readonly IFeedbackVfxSink? vfxSink;
    private readonly List<IFeedbackEventSink> eventSinks;
    private long nextSequence;

    public FeedbackService(
        FeedbackCueRegistry cueRegistry,
        IFeedbackAssetRegistry assetRegistry,
        IFeedbackAudioSink? audioSink = null,
        IFeedbackVfxSink? vfxSink = null,
        IEnumerable<IFeedbackEventSink>? eventSinks = null)
    {
        this.cueRegistry = cueRegistry;
        this.assetRegistry = assetRegistry;
        this.audioSink = audioSink;
        this.vfxSink = vfxSink;
        this.eventSinks = new List<IFeedbackEventSink>(eventSinks ?? Array.Empty<IFeedbackEventSink>());
    }

    public FeedbackEvent ItemPickedUp(string itemId, int quantity, string? sourceId = null)
    {
        return Emit(FeedbackEventIds.ItemPickup, new FeedbackEventContext
        {
            SourceId = sourceId,
            DetailId = itemId,
            Quantity = quantity
        });
    }

    public FeedbackEvent SaleSucceeded(string saleId, string customerId, int amount)
    {
        return Emit(FeedbackEventIds.SaleSucceeded, new FeedbackEventContext
        {
            SourceId = saleId,
            TargetId = customerId,
            Amount = amount
        });
    }

    public FeedbackEvent SaleFailed(string saleId, string customerId, string reasonId)
    {
        return Emit(FeedbackEventIds.SaleFailed, new FeedbackEventContext
        {
            SourceId = saleId,
            TargetId = customerId,
            ReasonId = reasonId
        });
    }

    public FeedbackEvent RankedUp(int previousRank, int currentRank)
    {
        return Emit(FeedbackEventIds.RankUp, new FeedbackEventContext
        {
            PreviousValue = previousRank,
            CurrentValue = currentRank
        });
    }

    public FeedbackEvent OrderReceived(string orderId, string customerId)
    {
        return Emit(FeedbackEventIds.OrderReceived, new FeedbackEventContext
        {
            SourceId = orderId,
            TargetId = customerId
        });
    }

    public FeedbackEvent StationCompleted(string stationId, string recipeId)
    {
        return Emit(FeedbackEventIds.StationComplete, new FeedbackEventContext
        {
            SourceId = stationId,
            DetailId = recipeId
        });
    }

    public FeedbackEvent PoliceSuspicionChanged(string sourceId, int suspicionLevel)
    {
        return Emit(FeedbackEventIds.PoliceSuspicion, new FeedbackEventContext
        {
            SourceId = sourceId,
            CurrentValue = suspicionLevel
        });
    }

    public FeedbackEvent WantedLevelChanged(int previousWantedLevel, int currentWantedLevel)
    {
        return Emit(FeedbackEventIds.WantedLevelChanged, new FeedbackEventContext
        {
            PreviousValue = previousWantedLevel,
            CurrentValue = currentWantedLevel
        });
    }

    public FeedbackEvent WeatherTransitioned(string previousWeatherId, string currentWeatherId)
    {
        return Emit(FeedbackEventIds.WeatherTransition, new FeedbackEventContext
        {
            SourceId = previousWeatherId,
            TargetId = currentWeatherId
        });
    }

    public FeedbackEvent VehicleEntered(string vehicleId)
    {
        return Emit(FeedbackEventIds.VehicleEntered, new FeedbackEventContext
        {
            SourceId = vehicleId
        });
    }

    public FeedbackEvent VehicleExited(string vehicleId)
    {
        return Emit(FeedbackEventIds.VehicleExited, new FeedbackEventContext
        {
            SourceId = vehicleId
        });
    }

    public FeedbackEvent BrokerSaleCompleted(string brokerId, string productId, int amount)
    {
        return Emit(FeedbackEventIds.BrokerSale, new FeedbackEventContext
        {
            SourceId = brokerId,
            DetailId = productId,
            Amount = amount
        });
    }

    public FeedbackEvent SupplierDropReady(string supplierId, string dropId)
    {
        return Emit(FeedbackEventIds.SupplierDropReady, new FeedbackEventContext
        {
            SourceId = supplierId,
            DetailId = dropId
        });
    }

    public FeedbackEvent RivalEventRaised(string rivalEventId, string districtId)
    {
        return Emit(FeedbackEventIds.RivalEvent, new FeedbackEventContext
        {
            SourceId = rivalEventId,
            TargetId = districtId
        });
    }

    private FeedbackEvent Emit(string eventId, FeedbackEventContext context)
    {
        context.Validate();
        if (!cueRegistry.TryGet(new StableId(eventId).Value, out FeedbackCueDefinition? cue) || cue is null)
        {
            throw new KeyNotFoundException("Feedback cue is not registered: " + eventId);
        }

        var feedbackEvent = new FeedbackEvent(++nextSequence, cue.EventId, cue.Kind, context);

        foreach (IFeedbackEventSink sink in eventSinks)
        {
            sink.Handle(feedbackEvent);
        }

        if (audioSink is not null && assetRegistry.TryGetSound(cue.SoundCueId, out IFeedbackSoundCue? soundCue) && soundCue is not null)
        {
            audioSink.Play(soundCue, feedbackEvent);
        }

        if (vfxSink is not null && assetRegistry.TryGetVfx(cue.VfxCueId, out IFeedbackVfxCue? vfxCue) && vfxCue is not null)
        {
            vfxSink.Play(vfxCue, feedbackEvent);
        }

        return feedbackEvent;
    }
}
