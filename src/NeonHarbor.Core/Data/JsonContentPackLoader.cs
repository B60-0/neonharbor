using System;
using System.IO;
using System.Text.Json;

namespace NeonHarbor.Core.Data;

public sealed class JsonContentPackLoader
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        AllowTrailingCommas = true,
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip
    };

    public ContentDataSet LoadJson(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            throw new ArgumentException("Content JSON cannot be empty.", nameof(json));
        }

        return JsonSerializer.Deserialize<ContentDataSet>(json, JsonOptions)
            ?? throw new InvalidDataException("Content JSON did not produce a data set.");
    }

    public ContentDataSet LoadFile(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            throw new ArgumentException("Content path cannot be empty.", nameof(path));
        }

        return LoadJson(File.ReadAllText(path));
    }

    public ContentDataSet LoadDirectory(string directory)
    {
        if (string.IsNullOrWhiteSpace(directory))
        {
            throw new ArgumentException("Content directory cannot be empty.", nameof(directory));
        }

        var merged = new ContentDataSet();
        foreach (var path in Directory.EnumerateFiles(directory, "*.json", SearchOption.TopDirectoryOnly))
        {
            if (path.EndsWith(".schema.json", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var pack = LoadFile(path);
            if (pack.SchemaVersion != ContentSchema.CurrentVersion)
            {
                merged.SchemaVersion = pack.SchemaVersion;
            }

            merged.MergeFrom(pack);
        }

        return merged;
    }
}
