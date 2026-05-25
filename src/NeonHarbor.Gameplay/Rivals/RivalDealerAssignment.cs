using NeonHarbor.Gameplay.Shared;

namespace NeonHarbor.Gameplay.Rivals
{
    public sealed class RivalDealerAssignment
    {
        public RivalDealerAssignment(string dealerId, string districtId, string customerId, int influence)
        {
            DealerId = StableId.Require(dealerId, "dealerId");
            DistrictId = StableId.Require(districtId, "districtId");
            CustomerId = StableId.Require(customerId, "customerId");
            Influence = influence;
        }

        public string DealerId { get; private set; }

        public string DistrictId { get; private set; }

        public string CustomerId { get; private set; }

        public int Influence { get; private set; }
    }
}
