using System;

namespace NeonHarbor.Gameplay.Interaction
{
    public sealed class InteractionCandidate
    {
        public InteractionCandidate(IInteractable target, float distance, float alignment = 1.0f)
        {
            Target = target ?? throw new ArgumentNullException(nameof(target));
            Distance = distance;
            Alignment = alignment;
        }

        public IInteractable Target { get; }
        public float Distance { get; }
        public float Alignment { get; }

        public int Priority
        {
            get
            {
                IInteractionMetadata? metadata = Target as IInteractionMetadata;
                return metadata == null ? 0 : metadata.InteractionPriority;
            }
        }

        public float Range
        {
            get
            {
                IInteractionMetadata? metadata = Target as IInteractionMetadata;
                return metadata == null ? InteractionResolver.DefaultRange : metadata.InteractionRange;
            }
        }
    }
}
