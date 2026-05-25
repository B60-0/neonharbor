using System;
using NeonHarbor.Gameplay.Shared;

namespace NeonHarbor.Gameplay.Rivals
{
    public sealed class RivalDistrictInfluenceSnapshot
    {
        private string _districtId = string.Empty;
        private int _influence;

        public RivalDistrictInfluenceSnapshot()
        {
        }

        public RivalDistrictInfluenceSnapshot(string districtId, int influence)
        {
            DistrictId = districtId;
            Influence = influence;
        }

        public string DistrictId
        {
            get { return _districtId; }
            set { _districtId = StableId.Require(value, "DistrictId"); }
        }

        public int Influence
        {
            get { return _influence; }
            set { _influence = Math.Max(0, Math.Min(RivalTuning.MaxInfluence, value)); }
        }
    }
}
