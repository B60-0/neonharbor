using System.Collections.Generic;

namespace NeonHarbor.Gameplay.Products
{
    public static class ProductCatalog
    {
        public static IReadOnlyList<ProductDefinition> CreateDefaultProducts()
        {
            return new List<ProductDefinition>
            {
                new ProductDefinition("bloom_seafoam", "Seafoam Bloom", "bloom", 35, QualityTier.Standard, "drifter_ii", 3),
                new ProductDefinition("bloom_emberleaf", "Emberleaf Bloom", "bloom", 45, QualityTier.Standard, "drifter_v", 3),
                new ProductDefinition("bloom_nightmint", "Nightmint Bloom", "bloom", 60, QualityTier.Standard, "runner_iii", 3),
                new ProductDefinition("spark_bluecoil", "Bluecoil Spark", "spark", 80, QualityTier.Standard, "mixer_i", 4),
                new ProductDefinition("spark_staticglass", "Staticglass Spark", "spark", 110, QualityTier.Standard, "fixer_iii", 4),
                new ProductDefinition("spore_mooncap", "Mooncap Spore", "spore", 95, QualityTier.Standard, "operator_i", 4),
                new ProductDefinition("spore_wisp", "Wisp Spore", "spore", 130, QualityTier.Standard, "captain_i", 4),
                new ProductDefinition("velvet_tide", "Tide Velvet", "velvet", 175, QualityTier.Standard, "baron_i", 5)
            };
        }

        public static IReadOnlyList<ProductEffectDefinition> CreateDefaultEffects()
        {
            return new List<ProductEffectDefinition>
            {
                new ProductEffectDefinition("rush", "Rush", 8, 1),
                new ProductEffectDefinition("calm", "Calm", 8, 0),
                new ProductEffectDefinition("focus", "Focus", 10, 0),
                new ProductEffectDefinition("munch", "Snacky", 6, 0),
                new ProductEffectDefinition("fog", "Foggy", 7, 2),
                new ProductEffectDefinition("glow", "Glow", 12, 2),
                new ProductEffectDefinition("float", "Floaty", 14, 1),
                new ProductEffectDefinition("tiny", "Tiny", 14, 1),
                new ProductEffectDefinition("spark", "Electric", 12, 2),
                new ProductEffectDefinition("mirror", "Mirrorface", 16, 2),
                new ProductEffectDefinition("slip", "Slippery", 9, 1),
                new ProductEffectDefinition("spice", "Spicy", 11, 1),
                new ProductEffectDefinition("zen", "Zen", 13, 0),
                new ProductEffectDefinition("eerie", "Eerie", 15, 3),
                new ProductEffectDefinition("bounce", "Bouncy", 12, 1),
                new ProductEffectDefinition("static", "Static", 10, 2)
            };
        }

        public static Dictionary<string, ProductDefinition> CreateProductLookup()
        {
            var lookup = new Dictionary<string, ProductDefinition>();
            foreach (var product in CreateDefaultProducts())
            {
                lookup.Add(product.Id, product);
            }

            return lookup;
        }

        public static Dictionary<string, ProductEffectDefinition> CreateEffectLookup()
        {
            var lookup = new Dictionary<string, ProductEffectDefinition>();
            foreach (var effect in CreateDefaultEffects())
            {
                lookup.Add(effect.Id, effect);
            }

            return lookup;
        }
    }
}
