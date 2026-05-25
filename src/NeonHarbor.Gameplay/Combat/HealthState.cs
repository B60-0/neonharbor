using System;
using NeonHarbor.Gameplay.Shared;

namespace NeonHarbor.Gameplay.Combat
{
    public abstract class HealthState
    {
        protected HealthState(string entityId, CombatantKind kind, int maxHealth)
        {
            EntityId = StableId.Require(entityId, nameof(entityId));

            if (maxHealth <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(maxHealth), "Max health must be positive.");
            }

            Kind = kind;
            MaxHealth = maxHealth;
            CurrentHealth = maxHealth;
            KnockoutState = KnockoutState.Active;
        }

        public string EntityId { get; }

        public CombatantKind Kind { get; }

        public int MaxHealth { get; }

        public int CurrentHealth { get; private set; }

        public KnockoutState KnockoutState { get; private set; }

        public long KnockedOutAtWorldMinute { get; private set; } = -1L;

        public bool IsKnockedOut
        {
            get { return KnockoutState == KnockoutState.KnockedOut; }
        }

        public int ApplyDamage(int amount, long worldMinute)
        {
            if (amount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), "Damage amount must be positive.");
            }

            if (IsKnockedOut)
            {
                return 0;
            }

            int before = CurrentHealth;
            CurrentHealth = Math.Max(0, CurrentHealth - amount);
            if (CurrentHealth == 0)
            {
                MarkKnockedOut(worldMinute);
            }

            return before - CurrentHealth;
        }

        public void RestoreToMax()
        {
            CurrentHealth = MaxHealth;
            KnockoutState = KnockoutState.Active;
            KnockedOutAtWorldMinute = -1L;
        }

        protected virtual void OnKnockedOut()
        {
        }

        private void MarkKnockedOut(long worldMinute)
        {
            KnockoutState = KnockoutState.KnockedOut;
            KnockedOutAtWorldMinute = Math.Max(0, worldMinute);
            OnKnockedOut();
        }
    }
}
