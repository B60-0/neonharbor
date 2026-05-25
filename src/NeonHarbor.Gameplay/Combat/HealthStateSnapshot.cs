namespace NeonHarbor.Gameplay.Combat
{
    public sealed class HealthStateSnapshot
    {
        public int SchemaVersion { get; set; } = 1;

        public string EntityId { get; set; } = string.Empty;

        public string Kind { get; set; } = string.Empty;

        public int MaxHealth { get; set; }

        public int CurrentHealth { get; set; }

        public string KnockoutState { get; set; } = "active";

        public long KnockedOutAtWorldMinute { get; set; } = -1L;

        public int UnavailableDay { get; set; } = -1;
    }
}
