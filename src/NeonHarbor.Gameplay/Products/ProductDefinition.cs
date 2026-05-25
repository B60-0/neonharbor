using System;

namespace NeonHarbor.Gameplay.Products
{
    public sealed class ProductDefinition
    {
        public ProductDefinition(
            string productId,
            string displayName,
            string family,
            int baseValue)
            : this(productId, displayName, family, baseValue, QualityTier.Standard, string.Empty, 4)
        {
        }

        public ProductDefinition(
            string id,
            string displayName,
            string familyId,
            int baseValue,
            QualityTier defaultQuality,
            string unlockRankId,
            int maxEffects)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                throw new ArgumentException("Product definition id is required.", "id");
            }

            if (string.IsNullOrWhiteSpace(displayName))
            {
                throw new ArgumentException("Product display name is required.", "displayName");
            }

            if (string.IsNullOrWhiteSpace(familyId))
            {
                throw new ArgumentException("Product family id is required.", "familyId");
            }

            if (baseValue < 0)
            {
                throw new ArgumentOutOfRangeException("baseValue", "Base value cannot be negative.");
            }

            if (maxEffects < 0)
            {
                throw new ArgumentOutOfRangeException("maxEffects", "Max effects cannot be negative.");
            }

            Id = id;
            DisplayName = displayName;
            FamilyId = familyId;
            BaseValue = baseValue;
            DefaultQuality = defaultQuality;
            UnlockRankId = unlockRankId ?? string.Empty;
            MaxEffects = maxEffects;
        }

        public string ProductId { get { return Id; } }
        public string Id { get; private set; }
        public string DisplayName { get; private set; }
        public string Family { get { return FamilyId; } }
        public string FamilyId { get; private set; }
        public int BaseValue { get; private set; }
        public QualityTier DefaultQuality { get; private set; }
        public string UnlockRankId { get; private set; }
        public int MaxEffects { get; private set; }
    }
}
