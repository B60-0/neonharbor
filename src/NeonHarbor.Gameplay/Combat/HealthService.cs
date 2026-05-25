using System;

namespace NeonHarbor.Gameplay.Combat
{
    public sealed class HealthService
    {
        public DamageResult ApplyDamage(
            HealthState target,
            DamageRequest request,
            int currentDay,
            long worldMinute)
        {
            if (target == null)
            {
                throw new ArgumentNullException(nameof(target));
            }

            if (request == null)
            {
                throw new ArgumentNullException(nameof(request));
            }

            if (!string.Equals(target.EntityId, request.TargetEntityId, StringComparison.Ordinal))
            {
                throw new InvalidOperationException("Damage target does not match health state.");
            }

            bool wasKnockedOut = target.IsKnockedOut;
            int applied = target.ApplyDamage(request.Amount, worldMinute);
            bool causedKnockout = !wasKnockedOut && target.IsKnockedOut;

            if (causedKnockout && target is NpcHealthState npc)
            {
                npc.MarkUnavailableForDay(currentDay);
            }

            return new DamageResult(applied, target.CurrentHealth, causedKnockout);
        }
    }
}
