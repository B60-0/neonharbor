namespace NeonHarbor.UI.Phone;

public sealed class MemoryPhoneTimeControl : IPhoneTimeControl
{
    public bool IsPaused { get; private set; }

    public void SetPaused(bool paused)
    {
        IsPaused = paused;
    }
}
