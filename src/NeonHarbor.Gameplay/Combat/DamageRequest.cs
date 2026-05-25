using System;
using NeonHarbor.Gameplay.Shared;

namespace NeonHarbor.Gameplay.Combat
{
    public sealed class DamageRequest
    {
        public DamageRequest(
            string sourceEntityId,
            string targetEntityId,
            int amount,
            DamageKind kind,
            string sourceToolId = "")
        {
            SourceEntityId = StableId.Require(sourceEntityId, nameof(sourceEntityId));
            TargetEntityId = StableId.Require(targetEntityId, nameof(targetEntityId));

            if (amount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), "Damage amount must be positive.");
            }

            Amount = amount;
            Kind = kind;
            SourceToolId = string.IsNullOrWhiteSpace(sourceToolId)
                ? string.Empty
                : StableId.Require(sourceToolId, nameof(sourceToolId));
        }

        public string SourceEntityId { get; }

        public string TargetEntityId { get; }

        public int Amount { get; }

        public DamageKind Kind { get; }

        public string SourceToolId { get; }
    }
}
