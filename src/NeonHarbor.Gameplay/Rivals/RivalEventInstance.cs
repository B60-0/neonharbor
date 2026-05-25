using System;
using NeonHarbor.Gameplay.Shared;

namespace NeonHarbor.Gameplay.Rivals
{
    public sealed class RivalEventInstance
    {
        public RivalEventInstance(
            string eventId,
            RivalEventKind kind,
            string districtId,
            string? targetId,
            int scheduledMinute,
            int? deadlineMinute,
            int tributeAmount,
            int influenceAtGeneration,
            int seed,
            string summary)
        {
            EventId = StableId.Require(eventId, "eventId");
            Kind = kind;
            DistrictId = StableId.Require(districtId, "districtId");
            TargetId = string.IsNullOrWhiteSpace(targetId) ? null : StableId.Require(targetId, "targetId");

            if (scheduledMinute < 0)
            {
                throw new ArgumentOutOfRangeException("scheduledMinute");
            }

            if (deadlineMinute.HasValue && deadlineMinute.Value < scheduledMinute)
            {
                throw new ArgumentOutOfRangeException("deadlineMinute");
            }

            if (tributeAmount < 0)
            {
                throw new ArgumentOutOfRangeException("tributeAmount");
            }

            ScheduledMinute = scheduledMinute;
            DeadlineMinute = deadlineMinute;
            TributeAmount = tributeAmount;
            InfluenceAtGeneration = Math.Max(0, Math.Min(RivalTuning.MaxInfluence, influenceAtGeneration));
            Seed = seed;
            Summary = summary ?? string.Empty;
        }

        public string EventId { get; private set; }

        public RivalEventKind Kind { get; private set; }

        public string DistrictId { get; private set; }

        public string? TargetId { get; private set; }

        public int ScheduledMinute { get; private set; }

        public int? DeadlineMinute { get; private set; }

        public int TributeAmount { get; private set; }

        public int InfluenceAtGeneration { get; private set; }

        public int Seed { get; private set; }

        public string Summary { get; private set; }
    }
}
