using System;
using System.Collections.Generic;

namespace NeonHarbor.Gameplay.Combat
{
    public sealed class NonLethalPoliceToolRegistry
    {
        private readonly Dictionary<string, NonLethalPoliceToolDefinition> tools;

        public NonLethalPoliceToolRegistry(IEnumerable<NonLethalPoliceToolDefinition> definitions)
        {
            if (definitions == null)
            {
                throw new ArgumentNullException(nameof(definitions));
            }

            tools = new Dictionary<string, NonLethalPoliceToolDefinition>(StringComparer.Ordinal);
            foreach (NonLethalPoliceToolDefinition definition in definitions)
            {
                if (tools.ContainsKey(definition.ToolId))
                {
                    throw new InvalidOperationException("Duplicate non-lethal police tool ID '" + definition.ToolId + "'.");
                }

                tools.Add(definition.ToolId, definition);
            }
        }

        public NonLethalPoliceToolDefinition GetRequired(string toolId)
        {
            if (!tools.TryGetValue(toolId, out NonLethalPoliceToolDefinition? definition))
            {
                throw new KeyNotFoundException("Unknown non-lethal police tool ID '" + toolId + "'.");
            }

            return definition;
        }
    }
}
