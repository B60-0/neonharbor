namespace NeonHarbor.Gameplay.Combat
{
    public interface IMeleeCombatAction
    {
        DamageRequest CreateDamage(string sourceEntityId, string targetEntityId, int amount);
    }

    public interface IRangedCombatAction
    {
        DamageRequest CreateDamage(string sourceEntityId, string targetEntityId, int amount);
    }

    public sealed class PlaceholderMeleeAction : IMeleeCombatAction
    {
        public DamageRequest CreateDamage(string sourceEntityId, string targetEntityId, int amount)
        {
            return new DamageRequest(sourceEntityId, targetEntityId, amount, DamageKind.PlaceholderMelee);
        }
    }

    public sealed class PlaceholderRangedAction : IRangedCombatAction
    {
        public DamageRequest CreateDamage(string sourceEntityId, string targetEntityId, int amount)
        {
            return new DamageRequest(sourceEntityId, targetEntityId, amount, DamageKind.PlaceholderRanged);
        }
    }
}
