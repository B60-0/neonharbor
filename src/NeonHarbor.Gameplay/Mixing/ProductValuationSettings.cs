namespace NeonHarbor.Gameplay.Mixing
{
    public sealed class ProductValuationSettings
    {
        public float EffectValueMultiplier { get; set; } = 1.0f;

        public float EffectRiskMultiplier { get; set; } = 1.0f;

        public static ProductValuationSettings Default
        {
            get { return new ProductValuationSettings(); }
        }
    }
}
