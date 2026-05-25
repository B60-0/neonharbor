using System;
using NeonHarbor.Gameplay.Player;

namespace NeonHarbor.Gameplay.Interaction.Placeholders
{
    public sealed class PickupItemInteractable : PlaceholderInteractableBase
    {
        public PickupItemInteractable(string stableId, string displayName, Action<PlayerContext>? onPickup = null)
            : base(stableId, displayName, "Pick up", 30, 2.5f, onPickup)
        {
        }
    }
}
