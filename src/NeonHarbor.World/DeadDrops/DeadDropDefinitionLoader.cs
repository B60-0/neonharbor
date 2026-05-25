using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using NeonHarbor.Core.Contracts;
using NeonHarbor.World.Districts;

namespace NeonHarbor.World.DeadDrops;

public sealed class DeadDropDefinitionLoader
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Skip
    };

    public IReadOnlyList<DeadDropDefinition> Load(string json)
    {
        DeadDropDocument document = JsonSerializer.Deserialize<DeadDropDocument>(json, Options)
            ?? throw new InvalidOperationException("Dead drop registry document was empty.");

        if (document.SchemaVersion != 1 || document.Kind != "dead_drops")
        {
            throw new InvalidOperationException("Dead drop registry must be schemaVersion 1 with kind 'dead_drops'.");
        }

        return document.Items.Select(item => new DeadDropDefinition(
            new StableId(item.Id),
            new StableId(item.DistrictId),
            item.DisplayName,
            new MapCoordinate(item.Position.X, item.Position.Y, item.Position.Z),
            item.Enabled,
            item.AllowedSupplierIds.Select(id => new StableId(id)).ToHashSet())).ToArray();
    }

    private sealed class DeadDropDocument
    {
        public int SchemaVersion { get; set; }

        public string Kind { get; set; } = string.Empty;

        public List<DeadDropItem> Items { get; set; } = new();
    }

    private sealed class DeadDropItem
    {
        public string Id { get; set; } = string.Empty;

        public string DistrictId { get; set; } = string.Empty;

        public string DisplayName { get; set; } = string.Empty;

        public bool Enabled { get; set; } = true;

        public DeadDropPositionItem Position { get; set; } = new();

        public List<string> AllowedSupplierIds { get; set; } = new();
    }

    private sealed class DeadDropPositionItem
    {
        public float X { get; set; }

        public float Y { get; set; }

        public float Z { get; set; }
    }
}
