using System.Text.Json;
using System.Text.Json.Serialization;
using NeonHarbor.Core.Contracts;
using NeonHarbor.Core.Validation;

namespace NeonHarbor.Core.Registry;

public sealed class JsonRegistryLoader
{
    public const int CurrentSchemaVersion = 1;

    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Skip
    };

    public RegistryLoadResult LoadCategory(string json, string sourceName)
    {
        var validation = new ValidationReport();
        RegistryDocument? document;

        try
        {
            document = JsonSerializer.Deserialize<RegistryDocument>(json, Options);
        }
        catch (JsonException ex)
        {
            validation.AddError("registry.invalid_json", ex.Message, source: sourceName);
            return new RegistryLoadResult(null, validation);
        }

        if (document is null)
        {
            validation.AddError("registry.empty_document", "Registry document was empty.", source: sourceName);
            return new RegistryLoadResult(null, validation);
        }

        if (document.SchemaVersion != CurrentSchemaVersion)
        {
            validation.AddError(
                "registry.schema_version",
                $"Expected schema version {CurrentSchemaVersion}, found {document.SchemaVersion}.",
                source: sourceName);
        }

        if (string.IsNullOrWhiteSpace(document.Kind))
        {
            validation.AddError("registry.missing_kind", "Registry document is missing kind.", source: sourceName);
        }

        var records = new Dictionary<StableId, RegistryRecord>();
        foreach (RegistryRecord item in document.Items)
        {
            if (!StableId.TryCreate(item.Id, out StableId id))
            {
                validation.AddError("registry.invalid_id", $"Invalid stable ID '{item.Id}'.", item.Id, sourceName);
                continue;
            }

            if (string.IsNullOrWhiteSpace(item.DisplayName))
            {
                validation.AddError("registry.missing_display_name", $"Entry '{item.Id}' is missing displayName.", item.Id, sourceName);
            }

            if (records.ContainsKey(id))
            {
                validation.AddError("registry.duplicate_id", $"Duplicate stable ID '{id}'.", item.Id, sourceName);
                continue;
            }

            records.Add(id, item);
        }

        if (validation.HasErrors)
        {
            return new RegistryLoadResult(null, validation);
        }

        return new RegistryLoadResult(new RegistryCategory(document.Kind, records), validation);
    }
}
