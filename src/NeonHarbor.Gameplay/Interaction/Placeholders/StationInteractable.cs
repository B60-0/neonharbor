using System;
using NeonHarbor.Gameplay.Player;

namespace NeonHarbor.Gameplay.Interaction.Placeholders
{
    public sealed class StationInteractable : PlaceholderInteractableBase
    {
        public StationInteractable(string stableId, string displayName, Action<PlayerContext>? onUse = null)
            : base(stableId, displayName, "Use", 15, 3.0f, onUse)
        {
        }
    }
}
