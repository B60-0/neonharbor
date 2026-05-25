using System;
using System.Collections.Generic;
using NeonHarbor.Gameplay.Mixing;

namespace NeonHarbor.Tests
{
    internal static class MixingSystemTests
    {
        public static void ReplacementRulesApplyInOrder()
        {
            var service = new MixingService(CreateRegistry());
            var product = new ProductVariant
            {
                ProductDefinitionId = "bloom_lanternleaf",
                VariantId = "test_chain",
                VariantName = "Test Chain",
                BaseValue = 20,
                BaseRisk = 1,
                MaxEffects = 3,
                Effects = new List<string> { "rush" }
            };

            var additive = new AdditiveDefinition(
                "test_chain_additive",
                "Test Chain Additive",
                0,
                "debug",
                "calm",
                new[]
                {
                    new EffectReplacementRule("rush", "focus"),
                    new EffectReplacementRule("focus", "zen")
                });

            ProductVariant mixed = service.ApplyAdditive(product, additive);

            AssertSequence("replacement order effects", mixed.Effects, new[] { "zen", "calm" });
            AssertSequence("replacement order history", mixed.AdditiveHistory, new[] { "test_chain_additive" });
        }

        public static void DuplicateEffectsArePrevented()
        {
            var service = new MixingService(CreateRegistry());
            var product = new ProductVariant
            {
                ProductDefinitionId = "spark_bluecoil",
                VariantId = "test_duplicates",
                VariantName = "Test Duplicates",
                BaseValue = 30,
                BaseRisk = 2,
                MaxEffects = 4,
                Effects = new List<string> { "static", "slip", "static" }
            };

            ProductVariant mixed = service.ApplyAdditive(product, "grease_pop");

            AssertSequence("duplicate prevention effects", mixed.Effects, new[] { "static", "fog" });
            AssertSequence("duplicate prevention history", mixed.AdditiveHistory, new[] { "grease_pop" });
        }

        public static void AdditiveHistoryPreservesApplicationOrder()
        {
            var service = new MixingService(CreateRegistry());
            var product = new ProductVariant
            {
                ProductDefinitionId = "bloom_lanternleaf",
                VariantId = "test_history",
                VariantName = "Test History",
                BaseValue = 20,
                BaseRisk = 1,
                MaxEffects = 4,
                Effects = new List<string> { "rush" }
            };

            ProductVariant mixed = service.ApplyAdditives(product, new[] { "moon_banana", "mint_tabs" });

            AssertSequence("additive history order", mixed.AdditiveHistory, new[] { "moon_banana", "mint_tabs" });
        }

        public static void MaxEffectCapPreventsBaseEffect()
        {
            var service = new MixingService(CreateRegistry());
            var product = new ProductVariant
            {
                ProductDefinitionId = "bloom_lanternleaf",
                VariantId = "test_cap",
                VariantName = "Test Cap",
                BaseValue = 20,
                BaseRisk = 1,
                MaxEffects = 2,
                Effects = new List<string> { "rush", "calm" }
            };

            ProductVariant mixed = service.ApplyAdditive(product, "mint_tabs");

            AssertSequence("max cap effects", mixed.Effects, new[] { "eerie", "calm" });
            AssertSequence("max cap history", mixed.AdditiveHistory, new[] { "mint_tabs" });
        }

        public static void ValueAndRiskRecalculate()
        {
            var service = new MixingService(CreateRegistry());
            var product = new ProductVariant
            {
                ProductDefinitionId = "bloom_lanternleaf",
                VariantId = "test_value_risk",
                VariantName = "Test Value Risk",
                BaseValue = 20,
                BaseRisk = 2,
                QualityValueMultiplier = 1.0f,
                MaxEffects = 4,
                Effects = new List<string> { "rush" }
            };

            ProductVariant mixed = service.ApplyAdditive(product, "moon_banana");

            AssertSequence("value risk effects", mixed.Effects, new[] { "focus", "mirror" });
            AssertEx.Equal(46, mixed.CalculatedValue, "Calculated value should include transformed and base effects.");
            AssertEx.Equal(7, mixed.RiskScore, "Risk should include transformed and base effects.");
        }

        private static MixingRegistry CreateRegistry()
        {
            EffectDefinition[] effects =
            {
                new EffectDefinition("rush", "Rush", 8, 2, "Active nightlife preference."),
                new EffectDefinition("calm", "Calm", 8, 0, "Homebody preference."),
                new EffectDefinition("focus", "Focus", 10, 1, "Worker and student preference."),
                new EffectDefinition("munch", "Snacky", 6, 0, "Common comedy preference."),
                new EffectDefinition("fog", "Foggy", 7, 4, "Risky but profitable."),
                new EffectDefinition("glow", "Glow", 12, 3, "Visually obvious."),
                new EffectDefinition("float", "Floaty", 14, 3, "High value surreal effect."),
                new EffectDefinition("tiny", "Tiny", 14, 2, "Rare comedy effect."),
                new EffectDefinition("spark", "Electric", 12, 3, "Movement flavor."),
                new EffectDefinition("mirror", "Mirrorface", 16, 4, "Late game oddity."),
                new EffectDefinition("slip", "Slippery", 9, 2, "Comic physical effect."),
                new EffectDefinition("spice", "Spicy", 11, 2, "Midgame effect."),
                new EffectDefinition("zen", "Zen", 13, 1, "High demand calm variant."),
                new EffectDefinition("eerie", "Eerie", 15, 5, "High value, higher risk."),
                new EffectDefinition("bounce", "Bouncy", 12, 2, "Movement effect."),
                new EffectDefinition("static", "Static", 10, 2, "Visual and audio effect.")
            };

            AdditiveDefinition[] additives =
            {
                Additive("grease_pop", "Grease Pop", 5, "runner_iv", "fog",
                    Rule("rush", "glow"), Rule("munch", "calm"), Rule("slip", "static")),
                Additive("mint_tabs", "Mint Tabs", 3, "drifter_iii", "slip",
                    Rule("rush", "eerie"), Rule("glow", "fog"), Rule("munch", "float")),
                Additive("moon_banana", "Moon Banana", 2, "drifter_ii", "mirror",
                    Rule("rush", "focus"), Rule("fog", "calm"), Rule("eerie", "static"))
            };

            return new MixingRegistry(effects, additives);
        }

        private static AdditiveDefinition Additive(string id, string displayName, int cost, string unlockId, string baseEffectId, params EffectReplacementRule[] rules)
        {
            return new AdditiveDefinition(id, displayName, cost, unlockId, baseEffectId, rules);
        }

        private static EffectReplacementRule Rule(string fromEffectId, string toEffectId)
        {
            return new EffectReplacementRule(fromEffectId, toEffectId);
        }

        private static void AssertSequence(string label, IList<string> actual, IList<string> expected)
        {
            AssertEx.Equal(expected.Count, actual.Count, label + " count");
            for (int i = 0; i < expected.Count; i++)
            {
                if (!string.Equals(expected[i], actual[i], StringComparison.Ordinal))
                {
                    throw new InvalidOperationException(label + " expected " + expected[i] + " at index " + i + " but got " + actual[i]);
                }
            }
        }
    }
}
