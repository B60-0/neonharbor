using System;
using NeonHarbor.Gameplay.Player;

namespace NeonHarbor.Gameplay.Interaction.Placeholders
{
    public sealed class HidingSpotInteractable : PlaceholderInteractableBase, IHoldInteractable
    {
        public HidingSpotInteractable(
            string stableId,
            string displayName,
            float holdDurationSeconds = 1.25f,
            Action<PlayerContext>? onHide = null)
            : base(stableId, displayName, "Hide in", 18, 2.6f, onHide)
        {
            HoldDurationSeconds = holdDurationSeconds;
        }

        public float HoldDurationSeconds { get; }
        public bool IsHolding { get; private set; }

        public void BeginHold(PlayerContext player)
        {
            IsHolding = true;
        }

        public void CancelHold(PlayerContext player)
        {
            IsHolding = false;
        }

        public void CompleteHold(PlayerContext player)
        {
            IsHolding = false;
            player.EnterHidingSpot(StableId);
            Interact(player);
        }
    }
}
