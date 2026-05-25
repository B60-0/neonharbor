using System;
using NeonHarbor.Core.Contracts;

namespace NeonHarbor.Gameplay.Interaction
{
    public sealed class InteractionDefinition : IStableDefinition
    {
        public InteractionDefinition(
            string id,
            string displayName,
            string kind,
            string verb,
            int priority,
            float range)
        {
            Id = new StableId(id).Value;
            DisplayName = string.IsNullOrWhiteSpace(displayName) ? Id : displayName;
            Kind = new StableId(kind).Value;
            Verb = string.IsNullOrWhiteSpace(verb) ? "Use" : verb;
            Priority = priority;
            Range = range;
        }

        public string Id { get; }
        public string DisplayName { get; }
        public string Kind { get; }
        public string Verb { get; }
        public int Priority { get; }
        public float Range { get; }
    }
}
