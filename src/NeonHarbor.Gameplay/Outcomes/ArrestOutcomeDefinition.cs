using System;
using NeonHarbor.Gameplay.Shared;

namespace NeonHarbor.Gameplay.Outcomes
{
    public sealed class ArrestOutcomeDefinition
    {
        public ArrestOutcomeDefinition(
            string outcomeId,
            int fineAmount,
            string respawnPointId,
            string confiscationReasonId)
        {
            OutcomeId = StableId.Require(outcomeId, nameof(outcomeId));

            if (fineAmount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(fineAmount), "Fine cannot be negative.");
            }

            FineAmount = fineAmount;
            RespawnPointId = StableId.Require(respawnPointId, nameof(respawnPointId));
            ConfiscationReasonId = StableId.Require(confiscationReasonId, nameof(confiscationReasonId));
        }

        public string OutcomeId { get; }

        public int FineAmount { get; }

        public string RespawnPointId { get; }

        public string ConfiscationReasonId { get; }
    }
}
