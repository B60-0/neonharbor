using System;
using System.Collections.Generic;
using NeonHarbor.Gameplay.Customers;
using NeonHarbor.Gameplay.Shared;

namespace NeonHarbor.Gameplay.Sales
{
    public sealed class DirectSaleOffer
    {
        public DirectSaleOffer(
            string productId,
            IEnumerable<string> effectIds,
            CustomerStandard quality,
            int suggestedUnitPrice,
            int askingUnitPrice,
            double currentRisk,
            double dependencePotential = 0.1)
        {
            if (suggestedUnitPrice <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(suggestedUnitPrice));
            }

            if (askingUnitPrice < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(askingUnitPrice));
            }

            ProductId = StableId.Require(productId, nameof(productId));
            EffectIds = ValidateEffectIds(effectIds);
            Quality = quality;
            SuggestedUnitPrice = suggestedUnitPrice;
            AskingUnitPrice = askingUnitPrice;
            CurrentRisk = CustomerMath.Clamp01(currentRisk);
            DependencePotential = CustomerMath.Clamp01(dependencePotential);
        }

        public string ProductId { get; }
        public IReadOnlyList<string> EffectIds { get; }
        public CustomerStandard Quality { get; }
        public int SuggestedUnitPrice { get; }
        public int AskingUnitPrice { get; }
        public double CurrentRisk { get; }
        public double DependencePotential { get; }

        private static IReadOnlyList<string> ValidateEffectIds(IEnumerable<string> effectIds)
        {
            if (effectIds == null)
            {
                throw new ArgumentNullException(nameof(effectIds));
            }

            var validated = new List<string>();
            foreach (string effectId in effectIds)
            {
                validated.Add(StableId.Require(effectId, nameof(effectIds)));
            }

            return validated;
        }
    }
}
