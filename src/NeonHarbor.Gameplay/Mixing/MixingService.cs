using System;
using System.Collections.Generic;

namespace NeonHarbor.Gameplay.Mixing
{
    public sealed class MixingService
    {
        private readonly MixingRegistry _registry;
        private readonly ProductValuationSettings _valuationSettings;

        public MixingService(MixingRegistry registry)
            : this(registry, ProductValuationSettings.Default)
        {
        }

        public MixingService(MixingRegistry registry, ProductValuationSettings valuationSettings)
        {
            if (registry == null)
            {
                throw new ArgumentNullException("registry");
            }

            _registry = registry;
            _valuationSettings = valuationSettings ?? ProductValuationSettings.Default;
        }

        public ProductVariant ApplyAdditive(ProductVariant product, string additiveId)
        {
            return ApplyAdditive(product, _registry.GetAdditive(additiveId));
        }

        public ProductVariant ApplyAdditive(ProductVariant product, AdditiveDefinition additive)
        {
            if (product == null)
            {
                throw new ArgumentNullException("product");
            }

            if (additive == null)
            {
                throw new ArgumentNullException("additive");
            }

            ProductVariant mixed = product.Clone();
            EnsureLists(mixed);
            NormalizeEffects(mixed);

            foreach (EffectReplacementRule rule in additive.ReplacementRules)
            {
                ApplyRule(mixed.Effects, rule);
            }

            if (!ContainsEffect(mixed.Effects, additive.BaseEffectId) && mixed.Effects.Count < mixed.MaxEffects)
            {
                mixed.Effects.Add(additive.BaseEffectId);
            }

            mixed.AdditiveHistory.Add(additive.Id);
            RecalculateValueAndRisk(mixed);
            return mixed;
        }

        public ProductVariant ApplyAdditives(ProductVariant product, IEnumerable<string> additiveIds)
        {
            if (product == null)
            {
                throw new ArgumentNullException("product");
            }

            if (additiveIds == null)
            {
                throw new ArgumentNullException("additiveIds");
            }

            ProductVariant mixed = product;
            foreach (string additiveId in additiveIds)
            {
                mixed = ApplyAdditive(mixed, additiveId);
            }

            return mixed;
        }

        public void RecalculateValueAndRisk(ProductVariant product)
        {
            if (product == null)
            {
                throw new ArgumentNullException("product");
            }

            EnsureLists(product);
            NormalizeEffects(product);

            float value = product.BaseValue * product.QualityValueMultiplier;
            float risk = product.BaseRisk;

            foreach (string effectId in product.Effects)
            {
                EffectDefinition effect = _registry.GetEffect(effectId);
                value += effect.ValueModifier * _valuationSettings.EffectValueMultiplier;
                risk += effect.RiskModifier * _valuationSettings.EffectRiskMultiplier;
            }

            product.CalculatedValue = Math.Max(0, (int)Math.Round(value, MidpointRounding.AwayFromZero));
            product.RiskScore = Math.Max(0, (int)Math.Round(risk, MidpointRounding.AwayFromZero));
        }

        private static void EnsureLists(ProductVariant product)
        {
            if (product.Effects == null)
            {
                product.Effects = new List<string>();
            }

            if (product.AdditiveHistory == null)
            {
                product.AdditiveHistory = new List<string>();
            }

            if (product.MaxEffects < 0)
            {
                product.MaxEffects = 0;
            }
        }

        private static void NormalizeEffects(ProductVariant product)
        {
            List<string> normalized = new List<string>();
            foreach (string effectId in product.Effects)
            {
                if (string.IsNullOrEmpty(effectId) || ContainsEffect(normalized, effectId))
                {
                    continue;
                }

                if (normalized.Count >= product.MaxEffects)
                {
                    break;
                }

                normalized.Add(effectId);
            }

            product.Effects = normalized;
        }

        private static void ApplyRule(List<string> effects, EffectReplacementRule rule)
        {
            if (string.Equals(rule.FromEffectId, rule.ToEffectId, StringComparison.Ordinal))
            {
                return;
            }

            for (int i = 0; i < effects.Count; i++)
            {
                if (!string.Equals(effects[i], rule.FromEffectId, StringComparison.Ordinal))
                {
                    continue;
                }

                if (ContainsEffect(effects, rule.ToEffectId))
                {
                    effects.RemoveAt(i);
                    i--;
                    continue;
                }

                effects[i] = rule.ToEffectId;
            }
        }

        private static bool ContainsEffect(List<string> effects, string effectId)
        {
            for (int i = 0; i < effects.Count; i++)
            {
                if (string.Equals(effects[i], effectId, StringComparison.Ordinal))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
