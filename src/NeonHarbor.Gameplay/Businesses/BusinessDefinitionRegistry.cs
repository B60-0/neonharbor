using System;
using System.Collections.Generic;
using System.Linq;
using NeonHarbor.Core.Data;
using NeonHarbor.Core.Registry;

namespace NeonHarbor.Gameplay.Businesses
{
    public sealed class BusinessDefinitionRegistry
    {
        private readonly Dictionary<string, BusinessDefinition> _definitions;

        public BusinessDefinitionRegistry(IEnumerable<BusinessDefinition> definitions)
        {
            _definitions = (definitions ?? Array.Empty<BusinessDefinition>())
                .Where(definition => definition != null)
                .ToDictionary(definition => definition.Id, StringComparer.Ordinal);
        }

        public IReadOnlyCollection<BusinessDefinition> Definitions
        {
            get { return _definitions.Values; }
        }

        public bool TryGet(string businessId, out BusinessDefinition? definition)
        {
            return _definitions.TryGetValue(businessId, out definition);
        }

        public static BusinessDefinitionRegistry FromCategory(RegistryCategory category)
        {
            if (category == null)
            {
                throw new ArgumentNullException("category");
            }

            if (!string.Equals(category.Kind, "businesses", StringComparison.Ordinal))
            {
                throw new InvalidOperationException("Expected businesses registry category.");
            }

            return new BusinessDefinitionRegistry(category.Records.Values.Select(BusinessDefinition.FromRegistryRecord));
        }

        public static BusinessDefinitionRegistry FromContentDefinitions(IEnumerable<BusinessDef> definitions)
        {
            return new BusinessDefinitionRegistry((definitions ?? Array.Empty<BusinessDef>()).Select(BusinessDefinition.FromContentDef));
        }
    }
}
