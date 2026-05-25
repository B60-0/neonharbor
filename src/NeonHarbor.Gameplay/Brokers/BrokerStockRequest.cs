using System;
using System.Collections.Generic;
using NeonHarbor.Gameplay.Shared;

namespace NeonHarbor.Gameplay.Brokers
{
    public sealed class BrokerStockRequest
    {
        public BrokerStockRequest(
            string stackId,
            string productId,
            string variantId,
            int packageCount,
            int unitsPerPackage,
            int unitPrice,
            bool isListed,
            IEnumerable<string>? effectIds = null)
        {
            StackId = StableId.Require(stackId, nameof(stackId));
            ProductId = StableId.Require(productId, nameof(productId));
            VariantId = StableId.Require(variantId, nameof(variantId));

            if (packageCount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(packageCount), "Package count must be positive.");
            }

            if (unitsPerPackage <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(unitsPerPackage), "Units per package must be positive.");
            }

            if (unitPrice < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(unitPrice), "Unit price cannot be negative.");
            }

            PackageCount = packageCount;
            UnitsPerPackage = unitsPerPackage;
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

        public int PackageCount { get; }

        public int UnitsPerPackage { get; }

        public int UnitPrice { get; }

        public bool IsListed { get; }

        public List<string> EffectIds { get; } = new List<string>();

        public int SaleUnitCount
        {
            get { return checked(PackageCount * UnitsPerPackage); }
        }
    }
}
