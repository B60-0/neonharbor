namespace NeonHarbor.UI.Phone;

public sealed record PhoneSessionContext(PhoneSessionMode Mode)
{
    public bool CanPauseTime => Mode == PhoneSessionMode.SinglePlayer;
}
