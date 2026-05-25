using System.Collections.Generic;

namespace NeonHarbor.Gameplay.Mixing
{
    public sealed class AdditiveDefinition
    {
        public AdditiveDefinition(string id, string displayName, int cost, string unlockId, string baseEffectId, IEnumerable<EffectReplacementRule> replacementRules)
        {
            Id = id;
            DisplayName = displayName;
            Cost = cost;
            UnlockId = unlockId;
            BaseEffectId = baseEffectId;
            ReplacementRules = new List<EffectReplacementRule>(replacementRules);
        }

        public string Id { get; }

        public string DisplayName { get; }

        public int Cost { get; }

        public string UnlockId { get; }

        public string BaseEffectId { get; }

        public IReadOnlyList<EffectReplacementRule> ReplacementRules { get; }
    }

    public sealed class EffectReplacementRule
    {
        public EffectReplacementRule(string fromEffectId, string toEffectId)
        {
            FromEffectId = fromEffectId;
            ToEffectId = toEffectId;
        }

        public string FromEffectId { get; }

        public string ToEffectId { get; }
    }
}
