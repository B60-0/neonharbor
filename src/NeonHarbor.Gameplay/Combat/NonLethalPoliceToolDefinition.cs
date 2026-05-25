using System;
using NeonHarbor.Gameplay.Shared;

namespace NeonHarbor.Gameplay.Combat
{
    public sealed class NonLethalPoliceToolDefinition
    {
        public NonLethalPoliceToolDefinition(string toolId, string displayName, int damageAmount)
        {
            ToolId = StableId.Require(toolId, nameof(toolId));

            if (string.IsNullOrWhiteSpace(displayName))
            {
                throw new ArgumentException("Display name is required.", nameof(displayName));
            }

            if (damageAmount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(damageAmount), "Damage amount must be positive.");
            }

            DisplayName = displayName;
            DamageAmount = damageAmount;
        }

        public string ToolId { get; }

        public string DisplayName { get; }

        public int DamageAmount { get; }
    }
}
