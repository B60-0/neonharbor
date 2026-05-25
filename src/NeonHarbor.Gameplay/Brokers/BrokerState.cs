using System.Collections.Generic;
using NeonHarbor.Gameplay.Shared;

namespace NeonHarbor.Gameplay.Brokers
{
    public sealed class BrokerState
    {
        public BrokerState(string brokerId)
        {
            BrokerId = StableId.Require(brokerId, nameof(brokerId));
        }

        public string BrokerId { get; }

        public bool IsHired { get; set; }

        public int StoredCash { get; set; }

        public List<string> AssignedCustomerIds { get; } = new List<string>();

        public List<BrokerInventoryStack> Inventory { get; } = new List<BrokerInventoryStack>();
    }
}
