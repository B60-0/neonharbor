using NeonHarbor.Gameplay.Shared;

namespace NeonHarbor.Gameplay.Rivals
{
    public sealed class RivalCustomerOpportunity
    {
        public RivalCustomerOpportunity(string customerId, string districtId, bool isUnlocked, bool isAssignedToBroker)
        {
            CustomerId = StableId.Require(customerId, "customerId");
            DistrictId = StableId.Require(districtId, "districtId");
            IsUnlocked = isUnlocked;
            IsAssignedToBroker = isAssignedToBroker;
        }

        public string CustomerId { get; private set; }

        public string DistrictId { get; private set; }

        public bool IsUnlocked { get; private set; }

        public bool IsAssignedToBroker { get; private set; }
    }
}
