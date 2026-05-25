using System;
using NeonHarbor.Gameplay.Shared;

namespace NeonHarbor.Gameplay.Outcomes
{
    public sealed class HospitalOutcomeDefinition
    {
        public HospitalOutcomeDefinition(string outcomeId, int billAmount, string respawnPointId)
        {
            OutcomeId = StableId.Require(outcomeId, nameof(outcomeId));

            if (billAmount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(billAmount), "Hospital bill cannot be negative.");
            }

            BillAmount = billAmount;
            RespawnPointId = StableId.Require(respawnPointId, nameof(respawnPointId));
        }

        public string OutcomeId { get; }

        public int BillAmount { get; }

        public string RespawnPointId { get; }
    }
}
