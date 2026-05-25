using System;
using System.Collections.Generic;

namespace NeonHarbor.Gameplay.Products
{
    public sealed class ProductValueConfig
    {
        public ProductValueConfig()
        {
            GlobalValueMultiplier = 1.0m;
            EffectValueMultiplier = 1.0m;
            QualityMultipliers = new Dictionary<QualityTier, decimal>();
            FamilyMultipliers = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
        }

        public decimal GlobalValueMultiplier { get; set; }
        public decimal EffectValueMultiplier { get; set; }
        public Dictionary<QualityTier, decimal> QualityMultipliers { get; private set; }
        public Dictionary<string, decimal> FamilyMultipliers { get; private set; }

        public static ProductValueConfig CreateDefault()
        {
            var config = new ProductValueConfig();
            config.QualityMultipliers[QualityTier.Trash] = 0.60m;
            config.QualityMultipliers[QualityTier.Poor] = 0.80m;
            config.QualityMultipliers[QualityTier.Standard] = 1.00m;
            config.QualityMultipliers[QualityTier.Premium] = 1.25m;
            config.QualityMultipliers[QualityTier.Pristine] = 1.55m;
            return config;
        }

        public decimal GetQualityMultiplier(QualityTier quality)
        {
            decimal multiplier;
            return QualityMultipliers.TryGetValue(quality, out multiplier) ? multiplier : 1.0m;
        }

        public decimal GetFamilyMultiplier(string familyId)
        {
            if (string.IsNullOrWhiteSpace(familyId))
            {
                return 1.0m;
            }

            decimal multiplier;
            return FamilyMultipliers.TryGetValue(familyId, out multiplier) ? multiplier : 1.0m;
        }
    }
}
