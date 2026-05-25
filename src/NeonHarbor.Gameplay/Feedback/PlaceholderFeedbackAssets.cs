using NeonHarbor.Core.Contracts;

namespace NeonHarbor.Gameplay.Feedback;

public sealed record PlaceholderSoundCue(string Id, string PlaceholderAssetKey) : IFeedbackSoundCue
{
    public PlaceholderSoundCue(string id)
        : this(new StableId(id).Value, id + ".placeholder")
    {
    }
}

public sealed record PlaceholderVfxCue(string Id, string PlaceholderAssetKey) : IFeedbackVfxCue
{
    public PlaceholderVfxCue(string id)
        : this(new StableId(id).Value, id + ".placeholder")
    {
    }
}

public sealed class PlaceholderFeedbackAssetRegistry : IFeedbackAssetRegistry
{
    private readonly Dictionary<string, IFeedbackSoundCue> sounds;
    private readonly Dictionary<string, IFeedbackVfxCue> vfx;

    public PlaceholderFeedbackAssetRegistry(
        IEnumerable<IFeedbackSoundCue> sounds,
        IEnumerable<IFeedbackVfxCue> vfx)
    {
        this.sounds = sounds.ToDictionary(sound => sound.Id, StringComparer.Ordinal);
        this.vfx = vfx.ToDictionary(effect => effect.Id, StringComparer.Ordinal);
    }

    public bool TryGetSound(string soundCueId, out IFeedbackSoundCue? cue)
    {
        return sounds.TryGetValue(soundCueId, out cue);
    }

    public bool TryGetVfx(string vfxCueId, out IFeedbackVfxCue? cue)
    {
        return vfx.TryGetValue(vfxCueId, out cue);
    }
}
