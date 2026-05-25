using System;

namespace NeonHarbor.Gameplay.Rivals
{
    public sealed class RivalTuning
    {
        public const int MaxInfluence = 100;

        public int WatchingInfluenceThreshold { get; set; } = 1;
        public int OfferInfluenceThreshold { get; set; } = 35;
        public int HostileInfluenceThreshold { get; set; } = 65;
        public int RivalDealerInfluenceGain { get; set; } = 3;
        public int CustomerUnlockInfluenceReduction { get; set; } = 8;
        public int GraffitiInfluenceReduction { get; set; } = 12;
        public int GoonDefeatInfluenceReduction { get; set; } = 15;
        public int MissedTributeInfluenceGain { get; set; } = 10;
        public int DefaultTributeAmount { get; set; } = 500;
        public int TruceOfferWindowMinutes { get; set; } = 12 * 60;
        public int TributePeriodMinutes { get; set; } = 3 * 24 * 60;
        public int GoonAmbushInfluenceThreshold { get; set; } = 50;
        public int BrokerAttackInfluenceThreshold { get; set; } = 60;
        public int StolenDeadDropInfluenceThreshold { get; set; } = 45;

        public void Validate()
        {
            RequireRange(WatchingInfluenceThreshold, 0, MaxInfluence, "WatchingInfluenceThreshold");
            RequireRange(OfferInfluenceThreshold, 0, MaxInfluence, "OfferInfluenceThreshold");
            RequireRange(HostileInfluenceThreshold, 0, MaxInfluence, "HostileInfluenceThreshold");
            RequirePositive(DefaultTributeAmount, "DefaultTributeAmount");
            RequirePositive(TruceOfferWindowMinutes, "TruceOfferWindowMinutes");
            RequirePositive(TributePeriodMinutes, "TributePeriodMinutes");
        }

        private static void RequireRange(int value, int min, int max, string name)
        {
            if (value < min || value > max)
            {
                throw new ArgumentOutOfRangeException(name);
            }
        }

        private static void RequirePositive(int value, string name)
        {
            if (value <= 0)
            {
                throw new ArgumentOutOfRangeException(name);
            }
        }
    }
}
