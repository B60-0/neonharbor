namespace NeonHarbor.Gameplay.Combat
{
    public sealed class NpcHealthState : HealthState
    {
        private int knockoutDay = -1;

        public NpcHealthState(string npcId, int maxHealth = 100)
            : base(npcId, CombatantKind.Npc, maxHealth)
        {
        }

        public bool IsUnavailableForDay { get; private set; }

        public int UnavailableDay
        {
            get { return knockoutDay; }
        }

        public void MarkUnavailableForDay(int currentDay)
        {
            IsUnavailableForDay = true;
            knockoutDay = currentDay < 1 ? 1 : currentDay;
        }

        public bool ResetAvailabilityForDay(int currentDay)
        {
            if (!IsUnavailableForDay || currentDay <= knockoutDay)
            {
                return false;
            }

            IsUnavailableForDay = false;
            knockoutDay = -1;
            RestoreToMax();
            return true;
        }
    }
}
