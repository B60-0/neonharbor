using System;

namespace NeonHarbor.Gameplay.Combat
{
    public sealed class NonLethalPoliceToolService
    {
        private readonly NonLethalPoliceToolRegistry registry;
        private readonly HealthService healthService;

        public NonLethalPoliceToolService(NonLethalPoliceToolRegistry registry, HealthService healthService)
        {
            this.registry = registry ?? throw new ArgumentNullException(nameof(registry));
            this.healthService = healthService ?? throw new ArgumentNullException(nameof(healthService));
        }

        public DamageResult ApplyTool(
            string toolId,
            string officerEntityId,
            HealthState target,
            int currentDay,
            long worldMinute)
        {
            NonLethalPoliceToolDefinition tool = registry.GetRequired(toolId);
            var request = new DamageRequest(
                officerEntityId,
                target.EntityId,
                tool.DamageAmount,
                DamageKind.NonLethalPoliceTool,
                tool.ToolId);

            return healthService.ApplyDamage(target, request, currentDay, worldMinute);
        }
    }
}
