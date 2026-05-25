using System;
using System.Collections.Generic;
using NeonHarbor.Gameplay.Shared;

namespace NeonHarbor.Gameplay.Interaction
{
    public sealed class InteractionRaycaster
    {
        public IEnumerable<InteractionCandidate> GatherCandidates(
            Vector3f origin,
            Vector3f direction,
            IEnumerable<InteractionRaycastTarget> targets)
        {
            if (targets == null)
            {
                throw new ArgumentNullException(nameof(targets));
            }

            Vector3f normalizedDirection = direction.Normalized;
            foreach (InteractionRaycastTarget target in targets)
            {
                Vector3f toTarget = target.Position - origin;
                float distance = toTarget.Magnitude;
                float alignment = distance <= 0.0f
                    ? 1.0f
                    : Vector3f.Dot(normalizedDirection, toTarget / distance);

                yield return new InteractionCandidate(target.Target, distance, alignment);
            }
        }
    }
}
