using System;
using NeonHarbor.Core.Contracts;
using NeonHarbor.Gameplay.Player;

namespace NeonHarbor.Gameplay.Interaction.Placeholders
{
    public abstract class PlaceholderInteractableBase : IInteractable, IInspectable, IInteractionMetadata
    {
        private readonly Action<PlayerContext>? _onInteract;

        protected PlaceholderInteractableBase(
            string stableId,
            string displayName,
            string interactionVerb,
            int priority,
            float range,
            Action<PlayerContext>? onInteract = null)
        {
            StableId = new StableId(stableId).Value;
            DisplayName = string.IsNullOrWhiteSpace(displayName) ? stableId : displayName;
            InteractionVerb = string.IsNullOrWhiteSpace(interactionVerb) ? "Use" : interactionVerb;
            InteractionPriority = priority;
            InteractionRange = range;
            _onInteract = onInteract;
        }

        public string StableId { get; }
        public string DisplayName { get; }
        public string InteractionVerb { get; }
        public int InteractionPriority { get; }
        public float InteractionRange { get; }

        public virtual string InteractionLabel
        {
            get { return InteractionVerb + " " + DisplayName; }
        }

        public virtual string InspectLabel
        {
            get { return DisplayName; }
        }

        public virtual bool CanInteract(PlayerContext player)
        {
            return player != null;
        }

        public virtual void Interact(PlayerContext player)
        {
            _onInteract?.Invoke(player);
        }

        public virtual string Inspect(PlayerContext player)
        {
            return InspectLabel;
        }
    }
}
