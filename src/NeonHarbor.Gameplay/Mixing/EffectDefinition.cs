namespace NeonHarbor.Gameplay.Mixing
{
    public sealed class EffectDefinition
    {
        public EffectDefinition(string id, string displayName, int valueModifier, int riskModifier, string notes)
        {
            Id = id;
            DisplayName = displayName;
            ValueModifier = valueModifier;
            RiskModifier = riskModifier;
            Notes = notes;
        }

        public string Id { get; }

        public string DisplayName { get; }

        public int ValueModifier { get; }

        public int RiskModifier { get; }

        public string Notes { get; }
    }
}
