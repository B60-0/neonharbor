using System;
using System.Collections.Generic;

namespace NeonHarbor.Gameplay.Products
{
    public sealed class ProductValueCalculator
    {
        private readonly ProductValueConfig config;

        public ProductValueCalculator(ProductValueConfig config)
        {
            this.config = config ?? ProductValueConfig.CreateDefault();
        }

        public ProductValueBreakdown Calculate(
            ProductDefinition product,
            QualityTier quality,
            IEnumerable<ProductEffectDefinition> effects)
        {
            if (product == null)
            {
                throw new ArgumentNullException("product");
            }

            var effectValue = 0;
            if (effects != null)
            {
                foreach (var effect in effects)
                {
                    if (effect != null)
                    {
                        effectValue += effect.ValueModifier;
                    }
                }
            }

            var scaledEffectValue = decimal.Round(effectValue * config.EffectValueMultiplier, 0, MidpointRounding.AwayFromZero);
            var qualityMultiplier = config.GetQualityMultiplier(quality);
            var familyMultiplier = config.GetFamilyMultiplier(product.FamilyId);
            var rawValue =
                (product.BaseValue + scaledEffectValue)
                * qualityMultiplier
                * familyMultiplier
                * config.GlobalValueMultiplier;

            var finalValue = (int)decimal.Round(rawValue, 0, MidpointRounding.AwayFromZero);
            return new ProductValueBreakdown(
                product.BaseValue,
                (int)scaledEffectValue,
                qualityMultiplier,
                familyMultiplier,
                config.GlobalValueMultiplier,
                Math.Max(0, finalValue));
        }

        public int CalculateRisk(IEnumerable<ProductEffectDefinition> effects)
        {
            var risk = 0;
            if (effects == null)
            {
                return risk;
            }

            foreach (var effect in effects)
            {
                if (effect != null)
                {
                    risk += effect.RiskModifier;
                }
            }

            return Math.Max(0, risk);
        }
    }
}
