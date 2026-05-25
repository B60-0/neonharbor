using System;
using System.Collections.Generic;
using NeonHarbor.Gameplay.Shared;

namespace NeonHarbor.Gameplay.Rivals
{
    public sealed class RivalFactionSnapshot
    {
        private string _rivalId = "rival.blacklight_syndicate";
        private string _state = RivalState.Dormant.ToString();

        public int SchemaVersion { get; set; } = 1;

        public string RivalId
        {
            get { return _rivalId; }
            set { _rivalId = StableId.Require(value, "RivalId"); }
        }

        public string State
        {
            get { return _state; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("State is required.", "State");
                }

                _state = value;
            }
        }

        public List<RivalDistrictInfluenceSnapshot> DistrictInfluence { get; set; } = new List<RivalDistrictInfluenceSnapshot>();

        public RivalTributeOfferSnapshot? ActiveTributeOffer { get; set; }

        public string? TruceDistrictId { get; set; }

        public int? TributeDeadlineMinute { get; set; }

        public int? DefeatedAtMinute { get; set; }

        public RivalState ParseState()
        {
            if (!Enum.TryParse(State, out RivalState parsed))
            {
                return RivalState.Dormant;
            }

            return parsed;
        }
    }
}
