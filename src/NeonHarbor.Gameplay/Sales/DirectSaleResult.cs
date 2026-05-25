namespace NeonHarbor.Gameplay.Sales
{
    public sealed class DirectSaleResult
    {
        public DirectSaleResult(
            bool accepted,
            double acceptanceScore,
            int cashDelta,
            int xpDelta,
            double relationshipDelta,
            double dependenceDelta,
            bool policeCalled,
            string reason)
        {
            Accepted = accepted;
            AcceptanceScore = acceptanceScore;
            CashDelta = cashDelta;
            XpDelta = xpDelta;
            RelationshipDelta = relationshipDelta;
            DependenceDelta = dependenceDelta;
            PoliceCalled = policeCalled;
            Reason = reason;
        }

        public bool Accepted { get; }
        public double AcceptanceScore { get; }
        public int CashDelta { get; }
        public int XpDelta { get; }
        public double RelationshipDelta { get; }
        public double DependenceDelta { get; }
        public bool PoliceCalled { get; }
        public string Reason { get; }
    }
}
