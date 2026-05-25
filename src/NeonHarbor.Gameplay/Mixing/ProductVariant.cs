using System.Collections.Generic;

namespace NeonHarbor.Gameplay.Mixing
{
    public sealed class ProductVariant
    {
        public const int CurrentSchemaVersion = 1;

        public int SchemaVersion { get; set; } = CurrentSchemaVersion;

        public string ProductDefinitionId { get; set; } = string.Empty;

        public string VariantId { get; set; } = string.Empty;

        public string VariantName { get; set; } = string.Empty;

        public int BaseValue { get; set; }

        public int BaseRisk { get; set; }

        public float QualityValueMultiplier { get; set; } = 1.0f;

        public int MaxEffects { get; set; } = 4;

        public List<string> Effects { get; set; } = new List<string>();

        public List<string> AdditiveHistory { get; set; } = new List<string>();

        public int CalculatedValue { get; set; }

        public int RiskScore { get; set; }

        public ProductVariant Clone()
        {
            return new ProductVariant
            {
                SchemaVersion = SchemaVersion,
                ProductDefinitionId = ProductDefinitionId,
                VariantId = VariantId,
                VariantName = VariantName,
                BaseValue = BaseValue,
                BaseRisk = BaseRisk,
                QualityValueMultiplier = QualityValueMultiplier,
                MaxEffects = MaxEffects,
                Effects = Effects == null ? new List<string>() : new List<string>(Effects),
                AdditiveHistory = AdditiveHistory == null ? new List<string>() : new List<string>(AdditiveHistory),
                CalculatedValue = CalculatedValue,
                RiskScore = RiskScore
            };
        }
    }
}
