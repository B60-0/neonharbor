using System;
using System.Collections.Generic;
using NeonHarbor.Gameplay.Player;

namespace NeonHarbor.Gameplay.Interaction
{
    public sealed class InteractionResolver
    {
        public const float DefaultRange = 3.0f;
        public const float DefaultMinimumAlignment = 0.72f;

        private readonly float _minimumAlignment;

        public InteractionResolver(float minimumAlignment = DefaultMinimumAlignment)
        {
            _minimumAlignment = minimumAlignment;
        }

        public InteractionCandidate? Resolve(PlayerContext player, IEnumerable<InteractionCandidate> candidates)
        {
            if (player == null)
            {
                throw new ArgumentNullException(nameof(player));
            }

            if (candidates == null)
            {
                throw new ArgumentNullException(nameof(candidates));
            }

            InteractionCandidate? best = null;
            foreach (InteractionCandidate candidate in candidates)
            {
                if (!IsCandidateUsable(player, candidate))
                {
                    continue;
                }

                if (best == null || Compare(candidate, best) < 0)
                {
                    best = candidate;
                }
            }

            return best;
        }

        private bool IsCandidateUsable(PlayerContext player, InteractionCandidate candidate)
        {
            if (candidate.Distance < 0.0f || candidate.Distance > candidate.Range)
            {
                return false;
            }

            if (candidate.Alignment < _minimumAlignment)
            {
                return false;
            }

            return candidate.Target.CanInteract(player);
        }

        private static int Compare(InteractionCandidate left, InteractionCandidate right)
        {
            int priority = right.Priority.CompareTo(left.Priority);
            if (priority != 0)
            {
                return priority;
            }

            int distance = left.Distance.CompareTo(right.Distance);
            if (distance != 0)
            {
                return distance;
            }

            return right.Alignment.CompareTo(left.Alignment);
        }
    }
}
