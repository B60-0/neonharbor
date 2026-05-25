using System.Collections.Generic;
using NeonHarbor.Gameplay.Shared;

namespace NeonHarbor.Gameplay.Brokers
{
    public sealed class BrokerCustomerDemand
    {
        public BrokerCustomerDemand(string customerId, bool isUnlocked, int unitsRequested)
        {
            CustomerId = StableId.Require(customerId, nameof(customerId));
            IsUnlocked = isUnlocked;
            UnitsRequested = unitsRequested < 0 ? 0 : unitsRequested;
        }

        public string CustomerId { get; }

        public bool IsUnlocked { get; }

        public int UnitsRequested { get; }

        public List<string> AcceptedProductIds { get; } = new List<string>();

        public List<string> FavoriteEffectIds { get; } = new List<string>();

        public BrokerCustomerDemand AcceptsProduct(string productId)
        {
            AcceptedProductIds.Add(StableId.Require(productId, nameof(productId)));
            return this;
        }

        public BrokerCustomerDemand PrefersEffect(string effectId)
        {
            FavoriteEffectIds.Add(StableId.Require(effectId, nameof(effectId)));
            return this;
        }
    }
}
