using System;
using NeonHarbor.Gameplay.Player;

namespace NeonHarbor.Gameplay.Interaction.Placeholders
{
    public sealed class VehicleInteractable : PlaceholderInteractableBase
    {
        public VehicleInteractable(string stableId, string displayName, Action<PlayerContext>? onEnter = null)
            : base(stableId, displayName, "Enter", 12, 3.5f, onEnter)
        {
        }

        public override void Interact(PlayerContext player)
        {
            player.EnterVehicle(StableId);
            base.Interact(player);
        }
    }
}
