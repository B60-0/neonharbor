using System;
using System.Collections.Generic;

namespace NeonHarbor.Gameplay.Products
{
    public sealed class ProductFactory
    {
        private readonly ProductValueCalculator valueCalculator;

        public ProductFactory(ProductValueCalculator valueCalculator)
        {
            this.valueCalculator = valueCalculator ?? new ProductValueCalculator(ProductValueConfig.CreateDefault());
        }

        public ProductInstance Create(
            ProductDefinition definition,
            QualityTier quality,
            IEnumerable<ProductEffectDefinition> effects,
            IEnumerable<string> additiveHistory,
            IEnumerable<string> craftingHistory,
            int quantity,
            string variantName,
            DateTimeOffset createdAtUtc)
        {
            if (definition == null)
            {
                throw new ArgumentNullException("definition");
            }

            var effectList = new List<ProductEffectDefinition>();
            var effectIds = new List<string>();
            if (effects != null)
            {
                foreach (var effect in effects)
                {
                    if (effect == null)
                    {
                        continue;
                    }

                    if (!effectIds.Contains(effect.Id))
                    {
                        effectIds.Add(effect.Id);
                        effectList.Add(effect);
                    }
                }
            }

            if (effectIds.Count > definition.MaxEffects)
            {
                throw new InvalidOperationException(
                    "Product '" + definition.Id + "' supports " + definition.MaxEffects + " effects, but "
                    + effectIds.Count + " were provided.");
            }

            var value = valueCalculator.Calculate(definition, quality, effectList);
            var risk = valueCalculator.CalculateRisk(effectList);
            return new ProductInstance(
                definition.Id,
                string.IsNullOrWhiteSpace(variantName) ? definition.DisplayName : variantName,
                quality,
                effectIds,
                additiveHistory,
                craftingHistory,
                definition.BaseValue,
                value.FinalValue,
                risk,
                quantity,
                createdAtUtc);
        }
    }
}
