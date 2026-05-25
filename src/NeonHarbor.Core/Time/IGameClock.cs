namespace NeonHarbor.Core;

public interface IGameClock
{
    GameTimestamp Now { get; }

    void AdvanceMinutes(int minutes);
}
