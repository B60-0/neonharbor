namespace NeonHarbor.Gameplay.Combat
{
    public sealed class DamageResult
    {
        public DamageResult(int damageApplied, int remainingHealth, bool causedKnockout)
        {
            DamageApplied = damageApplied;
            RemainingHealth = remainingHealth;
            CausedKnockout = causedKnockout;
        }

        public int DamageApplied { get; }

        public int RemainingHealth { get; }

        public bool CausedKnockout { get; }
    }
}
