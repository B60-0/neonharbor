using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace NeonHarbor.Core.Save;

public interface ISaveGameSerializer
{
    string Serialize(SaveGame saveGame);
    SaveGame Deserialize(string json);
}

public sealed class SaveGameSerializer : ISaveGameSerializer
{
    private readonly JsonSerializerOptions _options;

    public SaveGameSerializer()
        : this(CreateDefaultOptions())
    {
    }

    public SaveGameSerializer(JsonSerializerOptions options)
    {
        _options = options;
    }

    public string Serialize(SaveGame saveGame)
    {
        if (saveGame is null)
        {
            throw new ArgumentNullException(nameof(saveGame));
        }

        return JsonSerializer.Serialize(saveGame, _options);
    }

    public SaveGame Deserialize(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            throw new SaveSerializationException("Save payload is empty.");
        }

        try
        {
            return JsonSerializer.Deserialize<SaveGame>(json, _options)
                ?? throw new SaveSerializationException("Save payload did not contain a SaveGame.");
        }
        catch (JsonException ex)
        {
            throw new SaveSerializationException("Save payload is not valid Neon Harbor save JSON.", ex);
        }
    }

    public static JsonSerializerOptions CreateDefaultOptions()
    {
        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            ReadCommentHandling = JsonCommentHandling.Skip,
            AllowTrailingCommas = true
        };

        options.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase));
        return options;
    }
}

public sealed class SaveSerializationException : Exception
{
    public SaveSerializationException(string message)
        : base(message)
    {
    }

    public SaveSerializationException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
