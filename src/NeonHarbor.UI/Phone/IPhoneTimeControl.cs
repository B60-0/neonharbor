namespace NeonHarbor.UI.Phone;

public interface IPhoneTimeControl
{
    bool IsPaused { get; }

    void SetPaused(bool paused);
}
