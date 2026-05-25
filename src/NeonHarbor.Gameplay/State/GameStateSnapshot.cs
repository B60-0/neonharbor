using NeonHarbor.Core.Save;

namespace NeonHarbor.Gameplay.State;

public sealed class GameStateSnapshot : ISaveGameStateProvider
{
    public GameStateSnapshot()
        : this(new SaveGame())
    {
    }

    public GameStateSnapshot(SaveGame current)
    {
        Current = current;
    }

    public SaveGame Current { get; private set; }

    public SaveGame CaptureSaveGame(string slot)
    {
        Current.Slot = slot;
        return Current;
    }

    public void RestoreSaveGame(SaveGame saveGame)
    {
        Current = saveGame;
    }
}
