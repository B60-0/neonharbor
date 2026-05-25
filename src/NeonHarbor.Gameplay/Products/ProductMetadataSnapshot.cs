using System;
using System.Collections.Generic;

namespace NeonHarbor.Gameplay.Products
{
    public sealed class ProductMetadataSnapshot
    {
        public const int CurrentSchemaVersion = 1;

        public ProductMetadataSnapshot()
        {
            SchemaVersion = CurrentSchemaVersion;
            ProductId = string.Empty;
            VariantName = string.Empty;
            QualityId = QualityTier.Standard.ToStableId();
            EffectIds = new List<string>();
            AdditiveHistory = new List<string>();
            CraftingHistory = new List<string>();
            PackageDefinitionId = string.Empty;
            ContainedUnits = 0;
        }

        public int SchemaVersion { get; set; }
        public string ProductId { get; set; }
        public string VariantName { get; set; }
        public string QualityId { get; set; }
        public List<string> EffectIds { get; set; }
        public List<string> AdditiveHistory { get; set; }
        public List<string> CraftingHistory { get; set; }
        public int BaseValue { get; set; }
        public int CalculatedValue { get; set; }
        public int RiskScore { get; set; }
        public string PackageDefinitionId { get; set; }
        public int ContainedUnits { get; set; }
        public long CreatedUnixTimeSeconds { get; set; }

        public static ProductMetadataSnapshot FromInstance(
            ProductInstance product,
            string packageDefinitionId,
            int containedUnits)
        {
            if (product == null)
            {
                throw new ArgumentNullException("product");
            }

            return new ProductMetadataSnapshot
            {
                ProductId = product.ProductId,
                VariantName = product.VariantName,
                QualityId = product.Quality.ToStableId(),
                EffectIds = new List<string>(product.EffectIds),
                AdditiveHistory = new List<string>(product.AdditiveHistory),
                CraftingHistory = new List<string>(product.CraftingHistory),
                BaseValue = product.BaseValue,
                CalculatedValue = product.CalculatedValue,
                RiskScore = product.RiskScore,
                PackageDefinitionId = packageDefinitionId ?? string.Empty,
                ContainedUnits = containedUnits,
                CreatedUnixTimeSeconds = product.CreatedAtUtc.ToUnixTimeSeconds()
            };
        }

        public ProductInstance ToProductInstance()
        {
            return new ProductInstance(
                ProductId,
                VariantName,
                QualityTierExtensions.ParseStableId(QualityId),
                EffectIds,
                AdditiveHistory,
                CraftingHistory,
                BaseValue,
                CalculatedValue,
                RiskScore,
                Math.Max(1, ContainedUnits),
                DateTimeOffset.FromUnixTimeSeconds(CreatedUnixTimeSeconds));
        }
    }
}
