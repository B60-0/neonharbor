namespace NeonHarbor.Gameplay.Combat
{
    public sealed class PlayerHealthState : HealthState
    {
        public PlayerHealthState(string playerId, int maxHealth = 100)
            : base(playerId, CombatantKind.Player, maxHealth)
        {
        }
    }
}
