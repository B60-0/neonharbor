using System;
using System.Collections.Generic;
using NeonHarbor.Gameplay.Shared;

namespace NeonHarbor.Gameplay.Brokers
{
    public sealed class BrokerInventoryStack
    {
        public BrokerInventoryStack(
            string stackId,
            string productId,
            string variantId,
            int saleUnitCount,
            int unitPrice,
            bool isListed,
            IEnumerable<string>? effectIds = null)
        {
            StackId = StableId.Require(stackId, nameof(stackId));
            ProductId = StableId.Require(productId, nameof(productId));
            VariantId = StableId.Require(variantId, nameof(variantId));

            if (saleUnitCount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(saleUnitCount), "Sale unit count must be positive.");
            }

            if (unitPrice < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(unitPrice), "Unit price cannot be negative.");
            }

            SaleUnitCount = saleUnitCount;
            UnitPrice = unitPrice;
            IsListed = isListed;

            if (effectIds != null)
            {
                foreach (string effectId in effectIds)
                {
                    EffectIds.Add(StableId.Require(effectId, nameof(effectIds)));
                }
            }
        }

        public string StackId { get; }

        public string ProductId { get; }

        public string VariantId { get; }

        public int SaleUnitCount { get; set; }

        public int UnitPrice { get; }

        public bool IsListed { get; }

        public List<string> EffectIds { get; } = new List<string>();
    }
}
