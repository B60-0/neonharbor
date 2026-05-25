using System;
using System.Collections.Generic;

namespace NeonHarbor.Gameplay.Interaction
{
    public sealed class InteractionDefinitionRegistry
    {
        private readonly Dictionary<string, InteractionDefinition> _definitions;

        public InteractionDefinitionRegistry(IEnumerable<InteractionDefinition> definitions)
        {
            if (definitions == null)
            {
                throw new ArgumentNullException(nameof(definitions));
            }

            _definitions = new Dictionary<string, InteractionDefinition>(StringComparer.Ordinal);
            foreach (InteractionDefinition definition in definitions)
            {
                _definitions.Add(definition.Id, definition);
            }
        }

        public IReadOnlyDictionary<string, InteractionDefinition> Definitions
        {
            get { return _definitions; }
        }

        public bool TryGet(string id, out InteractionDefinition? definition)
        {
            return _definitions.TryGetValue(id, out definition);
        }
    }
}
