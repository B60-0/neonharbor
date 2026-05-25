using System;
using NeonHarbor.Gameplay.Shared;

namespace NeonHarbor.Gameplay.Interaction
{
    public sealed class InteractionRaycastTarget
    {
        public InteractionRaycastTarget(IInteractable target, Vector3f position)
        {
            Target = target ?? throw new ArgumentNullException(nameof(target));
            Position = position;
        }

        public IInteractable Target { get; }
        public Vector3f Position { get; }
    }
}
