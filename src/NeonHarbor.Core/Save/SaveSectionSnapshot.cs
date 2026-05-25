using System.Text.Json;

namespace NeonHarbor.Core.Save;

public sealed class SaveSectionSnapshot
{
    public int SchemaVersion { get; init; } = 1;

    public string SectionId { get; init; } = string.Empty;

    public JsonElement Payload { get; init; }
}
