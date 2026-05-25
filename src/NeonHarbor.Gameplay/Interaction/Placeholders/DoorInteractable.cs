using System;
using NeonHarbor.Gameplay.Player;

namespace NeonHarbor.Gameplay.Interaction.Placeholders
{
    public sealed class DoorInteractable : PlaceholderInteractableBase
    {
        public DoorInteractable(string stableId, string displayName, Action<PlayerContext>? onToggle = null)
            : base(stableId, displayName, "Open", 10, 3.2f, onToggle)
        {
        }
    }
}
