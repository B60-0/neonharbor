using System;
using NeonHarbor.Gameplay.Shared;

namespace NeonHarbor.Gameplay.Rivals
{
    public sealed class RivalFactionDefinition
    {
        public RivalFactionDefinition(string rivalId, string displayName, RivalTuning? tuning = null)
        {
            RivalId = StableId.Require(rivalId, "rivalId");

            if (string.IsNullOrWhiteSpace(displayName))
            {
                throw new ArgumentException("Display name is required.", "displayName");
            }

            DisplayName = displayName;
            Tuning = tuning ?? new RivalTuning();
            Tuning.Validate();
        }

        public string RivalId { get; private set; }

        public string DisplayName { get; private set; }

        public RivalTuning Tuning { get; private set; }

        public static RivalFactionDefinition BlacklightSyndicate()
        {
            return new RivalFactionDefinition("rival.blacklight_syndicate", "Blacklight Syndicate");
        }
    }
}
