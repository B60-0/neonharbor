using System;
using System.Collections.Generic;
using NeonHarbor.Core.Data;

namespace NeonHarbor.Core.Registry;

public sealed class RegistryIndex<TDef> where TDef : IContentDef
{
    private readonly Dictionary<string, TDef> byId;

    internal RegistryIndex(Dictionary<string, TDef> byId)
    {
        this.byId = byId;
    }

    public IReadOnlyDictionary<string, TDef> All => byId;

    public bool Contains(string id)
    {
        return !string.IsNullOrWhiteSpace(id) && byId.ContainsKey(id);
    }

    public bool TryGet(string id, out TDef definition)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            definition = default!;
            return false;
        }

        if (byId.TryGetValue(id, out var found))
        {
            definition = found;
            return true;
        }

        definition = default!;
        return false;
    }

    public TDef Get(string id)
    {
        if (TryGet(id, out var definition))
        {
            return definition;
        }

        throw new KeyNotFoundException($"No {typeof(TDef).Name} with id '{id}' is registered.");
    }

    internal static RegistryIndex<TDef> Build(
        IEnumerable<TDef> definitions,
        string collectionPath,
        ContentValidationLog log)
    {
        var dictionary = new Dictionary<string, TDef>(StringComparer.Ordinal);
        var index = 0;
        foreach (var definition in definitions)
        {
            var path = $"{collectionPath}[{index}]";
            if (definition == null)
            {
                log.Error("NHREG002", path, $"Null {typeof(TDef).Name} entry is not allowed.");
                index++;
                continue;
            }

            if (string.IsNullOrWhiteSpace(definition.Id))
            {
                log.Error("NHREG003", $"{path}.id", $"{typeof(TDef).Name} requires a stable non-empty id.");
                index++;
                continue;
            }

            if (string.IsNullOrWhiteSpace(definition.DisplayName))
            {
                log.Error("NHREG004", $"{path}.displayName", $"{typeof(TDef).Name} '{definition.Id}' requires a display name.");
            }

            if (dictionary.ContainsKey(definition.Id))
            {
                log.Error("NHREG005", $"{path}.id", $"Duplicate {typeof(TDef).Name} id '{definition.Id}'. IDs are case-sensitive and must be unique within {collectionPath}.");
                index++;
                continue;
            }

            dictionary.Add(definition.Id, definition);
            index++;
        }

        return new RegistryIndex<TDef>(dictionary);
    }
}
