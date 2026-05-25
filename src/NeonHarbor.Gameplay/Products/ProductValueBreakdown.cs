namespace NeonHarbor.Gameplay.Products
{
    public sealed class ProductValueBreakdown
    {
        public ProductValueBreakdown(
            int baseValue,
            int effectValue,
            decimal qualityMultiplier,
            decimal familyMultiplier,
            decimal globalMultiplier,
            int finalValue)
        {
            BaseValue = baseValue;
            EffectValue = effectValue;
            QualityMultiplier = qualityMultiplier;
            FamilyMultiplier = familyMultiplier;
            GlobalMultiplier = globalMultiplier;
            FinalValue = finalValue;
        }

        public int BaseValue { get; private set; }
        public int EffectValue { get; private set; }
        public decimal QualityMultiplier { get; private set; }
        public decimal FamilyMultiplier { get; private set; }
        public decimal GlobalMultiplier { get; private set; }
        public int FinalValue { get; private set; }
    }
}
