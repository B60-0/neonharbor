namespace NeonHarbor.Gameplay.Economy
{
    public sealed class MoneySnapshot
    {
        public const int CurrentVersion = 1;

        public MoneySnapshot()
        {
            Version = CurrentVersion;
        }

        public int Version { get; set; }

        public int Cash { get; set; }

        public int AccountBalance { get; set; }

        public int AtmDepositedThisWeek { get; set; }

        public int AtmDepositWeek { get; set; }
    }
}
