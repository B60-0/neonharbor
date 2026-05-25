using System;

namespace NeonHarbor.Gameplay.Products
{
    public sealed class ProductEffectDefinition
    {
        public ProductEffectDefinition(string id, string displayName, int valueModifier, int riskModifier)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                throw new ArgumentException("Effect id is required.", "id");
            }

            if (string.IsNullOrWhiteSpace(displayName))
            {
                throw new ArgumentException("Effect display name is required.", "displayName");
            }

            Id = id;
            DisplayName = displayName;
            ValueModifier = valueModifier;
            RiskModifier = riskModifier;
        }

        public string Id { get; private set; }
        public string DisplayName { get; private set; }
        public int ValueModifier { get; private set; }
        public int RiskModifier { get; private set; }
    }
}
