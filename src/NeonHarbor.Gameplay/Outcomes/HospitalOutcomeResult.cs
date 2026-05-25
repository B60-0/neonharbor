namespace NeonHarbor.Gameplay.Outcomes
{
    public sealed class HospitalOutcomeResult
    {
        public HospitalOutcomeResult(string outcomeId, int billAssessed, int billPaid, RespawnPointDefinition respawnPoint)
        {
            OutcomeId = outcomeId;
            BillAssessed = billAssessed;
            BillPaid = billPaid;
            RespawnPoint = respawnPoint;
        }

        public string OutcomeId { get; }

        public int BillAssessed { get; }

        public int BillPaid { get; }

        public int OutstandingBill
        {
            get { return BillAssessed - BillPaid; }
        }

        public RespawnPointDefinition RespawnPoint { get; }
    }
}
