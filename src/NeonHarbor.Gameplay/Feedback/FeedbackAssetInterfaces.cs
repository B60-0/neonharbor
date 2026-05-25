namespace NeonHarbor.Gameplay.Feedback;

public interface IFeedbackSoundCue
{
    string Id { get; }
    string PlaceholderAssetKey { get; }
}

public interface IFeedbackVfxCue
{
    string Id { get; }
    string PlaceholderAssetKey { get; }
}

public interface IFeedbackAssetRegistry
{
    bool TryGetSound(string soundCueId, out IFeedbackSoundCue? cue);
    bool TryGetVfx(string vfxCueId, out IFeedbackVfxCue? cue);
}

public interface IFeedbackAudioSink
{
    void Play(IFeedbackSoundCue cue, FeedbackEvent feedbackEvent);
}

public interface IFeedbackVfxSink
{
    void Play(IFeedbackVfxCue cue, FeedbackEvent feedbackEvent);
}

public interface IFeedbackEventSink
{
    void Handle(FeedbackEvent feedbackEvent);
}
