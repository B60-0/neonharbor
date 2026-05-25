using System;
using System.Collections.Generic;
using System.Linq;
using NeonHarbor.Core.Data;
using NeonHarbor.Core.Registry;
using NeonHarbor.Gameplay.Shared;

namespace NeonHarbor.Gameplay.Mixing
{
    public sealed class MixingRegistry
    {
        private readonly Dictionary<string, EffectDefinition> _effects = new Dictionary<string, EffectDefinition>(StringComparer.Ordinal);
        private readonly Dictionary<string, AdditiveDefinition> _additives = new Dictionary<string, AdditiveDefinition>(StringComparer.Ordinal);

        public MixingRegistry(IEnumerable<EffectDefinition> effects, IEnumerable<AdditiveDefinition> additives)
        {
            if (effects == null)
            {
                throw new ArgumentNullException("effects");
            }

            if (additives == null)
            {
                throw new ArgumentNullException("additives");
            }

            foreach (EffectDefinition effect in effects)
            {
                AddEffect(effect);
            }

            foreach (AdditiveDefinition additive in additives)
            {
                AddAdditive(additive);
            }
        }

        public static MixingRegistry FromContentDataSet(ContentDataSet dataSet)
        {
            if (dataSet == null)
            {
                throw new ArgumentNullException("dataSet");
            }

            return new MixingRegistry(
                dataSet.Effects.Select(effect => new EffectDefinition(
                    effect.Id,
                    effect.DisplayName,
                    effect.ValueModifier,
                    effect.RiskModifier,
                    string.Empty)),
                dataSet.Additives.Select(additive => new AdditiveDefinition(
                    additive.Id,
                    additive.DisplayName,
                    additive.Cost,
                    additive.UnlockId,
                    additive.BaseEffectId,
                    additive.ReplacementRules.Select(rule => new EffectReplacementRule(
                        rule.FromEffectId,
                        rule.ToEffectId)))));
        }

        public static MixingRegistry FromContentRegistry(ContentRegistry contentRegistry)
        {
            if (contentRegistry == null)
            {
                throw new ArgumentNullException("contentRegistry");
            }

            return new MixingRegistry(
                contentRegistry.Effects.All.Values.Select(effect => new EffectDefinition(
                    effect.Id,
                    effect.DisplayName,
                    effect.ValueModifier,
                    effect.RiskModifier,
                    string.Empty)),
                contentRegistry.Additives.All.Values.Select(additive => new AdditiveDefinition(
                    additive.Id,
                    additive.DisplayName,
                    additive.Cost,
                    additive.UnlockId,
                    additive.BaseEffectId,
                    additive.ReplacementRules.Select(rule => new EffectReplacementRule(
                        rule.FromEffectId,
                        rule.ToEffectId)))));
        }

        public IEnumerable<EffectDefinition> Effects
        {
            get { return _effects.Values; }
        }

        public IEnumerable<AdditiveDefinition> Additives
        {
            get { return _additives.Values; }
        }

        public EffectDefinition GetEffect(string effectId)
        {
            EffectDefinition? effect;
            if (!_effects.TryGetValue(effectId, out effect))
            {
                throw new KeyNotFoundException("Unknown effect id: " + effectId);
            }

            return effect;
        }

        public bool TryGetEffect(string effectId, out EffectDefinition? effect)
        {
            return _effects.TryGetValue(effectId, out effect);
        }

        public AdditiveDefinition GetAdditive(string additiveId)
        {
            AdditiveDefinition? additive;
            if (!_additives.TryGetValue(additiveId, out additive))
            {
                throw new KeyNotFoundException("Unknown additive id: " + additiveId);
            }

            return additive;
        }

        private void AddEffect(EffectDefinition effect)
        {
            if (effect == null)
            {
                throw new ArgumentNullException("effect");
            }

            _ = StableId.Require(effect.Id, "effect.Id");

            if (_effects.ContainsKey(effect.Id))
            {
                throw new ArgumentException("Duplicate effect id: " + effect.Id);
            }

            _effects.Add(effect.Id, effect);
        }

        private void AddAdditive(AdditiveDefinition additive)
        {
            if (additive == null)
            {
                throw new ArgumentNullException("additive");
            }

            _ = StableId.Require(additive.Id, "additive.Id");

            if (string.IsNullOrEmpty(additive.BaseEffectId))
            {
                throw new ArgumentException("Additive " + additive.Id + " requires a base effect id.");
            }

            if (!_effects.ContainsKey(additive.BaseEffectId))
            {
                throw new ArgumentException("Additive " + additive.Id + " references unknown base effect: " + additive.BaseEffectId);
            }

            foreach (EffectReplacementRule rule in additive.ReplacementRules)
            {
                if (rule == null || string.IsNullOrEmpty(rule.FromEffectId) || string.IsNullOrEmpty(rule.ToEffectId))
                {
                    throw new ArgumentException("Additive " + additive.Id + " has an invalid replacement rule.");
                }

                if (!_effects.ContainsKey(rule.FromEffectId))
                {
                    throw new ArgumentException("Additive " + additive.Id + " references unknown replacement source: " + rule.FromEffectId);
                }

                if (!_effects.ContainsKey(rule.ToEffectId))
                {
                    throw new ArgumentException("Additive " + additive.Id + " references unknown replacement target: " + rule.ToEffectId);
                }
            }

            if (_additives.ContainsKey(additive.Id))
            {
                throw new ArgumentException("Duplicate additive id: " + additive.Id);
            }

            _additives.Add(additive.Id, additive);
        }
    }
}
