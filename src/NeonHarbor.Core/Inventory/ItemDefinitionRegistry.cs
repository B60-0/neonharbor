using System;
using System.Collections.Generic;
using NeonHarbor.Core.Contracts;

namespace NeonHarbor.Core.Inventory;

public sealed class ItemDefinitionRegistry
{
    private readonly Dictionary<string, ItemDefinition> definitions = new(StringComparer.Ordinal);

    public ItemDefinitionRegistry(IEnumerable<ItemDefinition> definitions)
    {
        if (definitions == null)
        {
            throw new ArgumentNullException(nameof(definitions));
        }

        foreach (ItemDefinition definition in definitions)
        {
            Register(definition);
        }
    }

    public void Register(ItemDefinition definition)
    {
        if (definition == null)
        {
            throw new ArgumentNullException(nameof(definition));
        }

        if (definitions.ContainsKey(definition.Id))
        {
            throw new InvalidOperationException($"Duplicate item definition ID '{definition.Id}'.");
        }

        definitions.Add(definition.Id, definition);
    }

    public ItemDefinition GetRequired(string itemId)
    {
        if (!StableId.IsValid(itemId))
        {
            throw new ArgumentException("Item ID must be a stable ID.", nameof(itemId));
        }

        if (!definitions.TryGetValue(itemId, out ItemDefinition? definition))
        {
            throw new KeyNotFoundException($"Unknown item definition ID '{itemId}'.");
        }

        return definition;
    }

    public bool TryGet(string itemId, out ItemDefinition? definition)
    {
        if (!StableId.IsValid(itemId))
        {
            definition = null;
            return false;
        }

        return definitions.TryGetValue(itemId, out definition);
    }
}
