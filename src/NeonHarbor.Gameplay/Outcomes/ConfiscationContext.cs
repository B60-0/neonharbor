using NeonHarbor.Gameplay.Shared;

namespace NeonHarbor.Gameplay.Outcomes
{
    public sealed class ConfiscationContext
    {
        public ConfiscationContext(string outcomeId, string subjectEntityId, string reasonId)
        {
            OutcomeId = StableId.Require(outcomeId, nameof(outcomeId));
            SubjectEntityId = StableId.Require(subjectEntityId, nameof(subjectEntityId));
            ReasonId = StableId.Require(reasonId, nameof(reasonId));
        }

        public string OutcomeId { get; }

        public string SubjectEntityId { get; }

        public string ReasonId { get; }
    }
}
