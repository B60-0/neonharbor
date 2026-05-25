using System.Text.Json;
using System.Text.Json.Serialization;
using NeonHarbor.Core.Contracts;

namespace NeonHarbor.Core.Registry;

public sealed class RegistryRecord : IStableDefinition
{
    public string Id { get; set; } = string.Empty;

    public string DisplayName { get; set; } = string.Empty;

    public string? Summary { get; set; }

    public string[] Tags { get; set; } = Array.Empty<string>();

    [JsonExtensionData]
    public Dictionary<string, JsonElement> Extra { get; set; } = new();
}
