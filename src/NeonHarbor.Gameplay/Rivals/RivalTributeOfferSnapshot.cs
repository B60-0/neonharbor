using System;
using NeonHarbor.Gameplay.Shared;

namespace NeonHarbor.Gameplay.Rivals
{
    public sealed class RivalTributeOfferSnapshot
    {
        private string _districtId = string.Empty;

        public string DistrictId
        {
            get { return _districtId; }
            set { _districtId = StableId.Require(value, "DistrictId"); }
        }

        public int TributeAmount { get; set; }

        public int OfferDeadlineMinute { get; set; }

        public void Validate()
        {
            StableId.Require(DistrictId, "DistrictId");

            if (TributeAmount <= 0)
            {
                throw new InvalidOperationException("Tribute amount must be positive.");
            }

            if (OfferDeadlineMinute < 0)
            {
                throw new InvalidOperationException("Offer deadline must not be negative.");
            }
        }
    }
}
