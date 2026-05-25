using NeonHarbor.Gameplay.Player;

namespace NeonHarbor.Gameplay.Interaction
{
    public interface IInteractable
    {
        string InteractionLabel { get; }
        bool CanInteract(PlayerContext player);
        void Interact(PlayerContext player);
    }

    public interface IInspectable
    {
        string InspectLabel { get; }
        string Inspect(PlayerContext player);
    }

    public interface IHoldInteractable : IInteractable
    {
        float HoldDurationSeconds { get; }
        void BeginHold(PlayerContext player);
        void CancelHold(PlayerContext player);
        void CompleteHold(PlayerContext player);
    }
}
