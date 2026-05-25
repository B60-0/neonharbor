using System;
using NeonHarbor.Gameplay.Player;

namespace NeonHarbor.Gameplay.Interaction.Placeholders
{
    public sealed class NpcInteractable : PlaceholderInteractableBase
    {
        public NpcInteractable(string stableId, string displayName, Action<PlayerContext>? onTalk = null)
            : base(stableId, displayName, "Talk to", 25, 2.8f, onTalk)
        {
        }
    }
}
