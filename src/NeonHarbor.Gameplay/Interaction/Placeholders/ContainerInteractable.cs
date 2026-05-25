using System;
using NeonHarbor.Gameplay.Player;

namespace NeonHarbor.Gameplay.Interaction.Placeholders
{
    public sealed class ContainerInteractable : PlaceholderInteractableBase
    {
        public ContainerInteractable(string stableId, string displayName, Action<PlayerContext>? onOpen = null)
            : base(stableId, displayName, "Open", 20, 3.0f, onOpen)
        {
        }
    }
}
