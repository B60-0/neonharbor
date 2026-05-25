namespace NeonHarbor.Gameplay.Feedback;

public sealed class FeedbackDebugLogSink : IFeedbackEventSink, IFeedbackAudioSink, IFeedbackVfxSink
{
    private readonly List<string> entries = new();

    public IReadOnlyList<string> Entries => entries;

    public void Handle(FeedbackEvent feedbackEvent)
    {
        entries.Add("event:" + feedbackEvent.Sequence + ":" + feedbackEvent.EventId);
    }

    public void Play(IFeedbackSoundCue cue, FeedbackEvent feedbackEvent)
    {
        entries.Add("sound:" + feedbackEvent.Sequence + ":" + cue.Id);
    }

    public void Play(IFeedbackVfxCue cue, FeedbackEvent feedbackEvent)
    {
        entries.Add("vfx:" + feedbackEvent.Sequence + ":" + cue.Id);
    }
}
