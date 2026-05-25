# Feedback Hooks

Neon Harbor routes gameplay feedback through stable event IDs and placeholder cue definitions. Gameplay systems call `FeedbackService` hook methods; Unity-facing adapters can implement `IFeedbackAudioSink`, `IFeedbackVfxSink`, and `IFeedbackEventSink` to play real assets later.

No final audio or VFX files are included. `PlaceholderFeedbackCatalog` provides deterministic placeholder sound and VFX cue IDs so systems can be wired and tested before art/audio production.

## Hook IDs

- `feedback.item_pickup`
- `feedback.sale.succeeded`
- `feedback.sale.failed`
- `feedback.rank_up`
- `feedback.order_received`
- `feedback.station_complete`
- `feedback.police_suspicion`
- `feedback.wanted_level_changed`
- `feedback.weather_transition`
- `feedback.vehicle_entered`
- `feedback.vehicle_exited`
- `feedback.broker_sale`
- `feedback.supplier_drop_ready`
- `feedback.rival_event`

Each hook emits exactly one `FeedbackEvent` with an increasing sequence number. Placeholder assets use matching cue IDs such as `sound.item_pickup` and `vfx.item_pickup`.

## UI

`FeedbackToastPresenter` converts feedback events into placeholder toast view models with a text token, icon key, priority, event ID, and sequence. It does not prescribe final copy, animation, or Unity presentation.

## Verification

The deterministic harness `FeedbackSimulationHarness.EmitsEachFeedbackHookOnceInOrder` fires every hook and verifies:

- one gameplay event per hook
- event sequence order matches hook order
- placeholder audio plays after the event sink
- placeholder VFX plays after audio
