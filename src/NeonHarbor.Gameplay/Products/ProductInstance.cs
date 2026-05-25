using System;
using System.Collections.Generic;

namespace NeonHarbor.Gameplay.Products
{
    public sealed class ProductInstance
    {
        public ProductInstance(
            string productId,
            string variantName,
            QualityTier quality,
            IEnumerable<string> effectIds,
            IEnumerable<string> additiveHistory,
            IEnumerable<string> craftingHistory,
            int baseValue,
            int calculatedValue,
            int riskScore,
            int quantity,
            DateTimeOffset createdAtUtc)
        {
            if (string.IsNullOrWhiteSpace(productId))
            {
                throw new ArgumentException("Product id is required.", "productId");
            }

            if (string.IsNullOrWhiteSpace(variantName))
            {
                throw new ArgumentException("Variant name is required.", "variantName");
            }

            if (baseValue < 0)
            {
                throw new ArgumentOutOfRangeException("baseValue", "Base value cannot be negative.");
            }

            if (calculatedValue < 0)
            {
                throw new ArgumentOutOfRangeException("calculatedValue", "Calculated value cannot be negative.");
            }

            if (riskScore < 0)
            {
                throw new ArgumentOutOfRangeException("riskScore", "Risk score cannot be negative.");
            }

            if (quantity <= 0)
            {
                throw new ArgumentOutOfRangeException("quantity", "Quantity must be positive.");
            }

            ProductId = productId;
            VariantName = variantName;
            Quality = quality;
            EffectIds = CopyList(effectIds);
            AdditiveHistory = CopyList(additiveHistory);
            CraftingHistory = CopyList(craftingHistory);
            BaseValue = baseValue;
            CalculatedValue = calculatedValue;
            RiskScore = riskScore;
            Quantity = quantity;
            CreatedAtUtc = createdAtUtc;
        }

        public string ProductId { get; private set; }
        public string VariantName { get; private set; }
        public QualityTier Quality { get; private set; }
        public IReadOnlyList<string> EffectIds { get; private set; }
        public IReadOnlyList<string> AdditiveHistory { get; private set; }
        public IReadOnlyList<string> CraftingHistory { get; private set; }
        public int BaseValue { get; private set; }
        public int CalculatedValue { get; private set; }
        public int RiskScore { get; private set; }
        public int Quantity { get; private set; }
        public DateTimeOffset CreatedAtUtc { get; private set; }

        public ProductInstance CloneWithQuantity(int quantity)
        {
            return new ProductInstance(
                ProductId,
                VariantName,
                Quality,
                EffectIds,
                AdditiveHistory,
                CraftingHistory,
                BaseValue,
                CalculatedValue,
                RiskScore,
                quantity,
                CreatedAtUtc);
        }

        public bool HasSameMetadata(ProductInstance other)
        {
            if (other == null)
            {
                return false;
            }

            return ProductId == other.ProductId
                && VariantName == other.VariantName
                && Quality == other.Quality
                && BaseValue == other.BaseValue
                && CalculatedValue == other.CalculatedValue
                && RiskScore == other.RiskScore
                && CreatedAtUtc.Equals(other.CreatedAtUtc)
                && SequenceEqual(EffectIds, other.EffectIds)
                && SequenceEqual(AdditiveHistory, other.AdditiveHistory)
                && SequenceEqual(CraftingHistory, other.CraftingHistory);
        }

        public ProductMetadataSnapshot ToSnapshot(string packageDefinitionId, int containedUnits)
        {
            return ProductMetadataSnapshot.FromInstance(this, packageDefinitionId, containedUnits);
        }

        private static IReadOnlyList<string> CopyList(IEnumerable<string> values)
        {
            var copy = new List<string>();
            if (values == null)
            {
                return copy;
            }

            foreach (var value in values)
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    copy.Add(value);
                }
            }

            return copy;
        }

        private static bool SequenceEqual(IReadOnlyList<string> left, IReadOnlyList<string> right)
        {
            if (left.Count != right.Count)
            {
                return false;
            }

            for (var index = 0; index < left.Count; index++)
            {
                if (!string.Equals(left[index], right[index], StringComparison.Ordinal))
                {
                    return false;
                }
            }

            return true;
        }
    }
}
