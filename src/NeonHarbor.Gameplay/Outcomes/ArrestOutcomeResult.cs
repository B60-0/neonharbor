using System.Collections.Generic;

namespace NeonHarbor.Gameplay.Outcomes
{
    public sealed class ArrestOutcomeResult
    {
        public ArrestOutcomeResult(
            string outcomeId,
            int fineAssessed,
            int finePaid,
            RespawnPointDefinition respawnPoint,
            IReadOnlyList<ConfiscationResult> confiscationResults)
        {
            OutcomeId = outcomeId;
            FineAssessed = fineAssessed;
            FinePaid = finePaid;
            RespawnPoint = respawnPoint;
            ConfiscationResults = confiscationResults;
        }

        public string OutcomeId { get; }

        public int FineAssessed { get; }

        public int FinePaid { get; }

        public int OutstandingFine
        {
            get { return FineAssessed - FinePaid; }
        }

        public RespawnPointDefinition RespawnPoint { get; }

        public IReadOnlyList<ConfiscationResult> ConfiscationResults { get; }
    }
}
