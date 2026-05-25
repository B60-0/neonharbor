using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using NeonHarbor.World.Districts;
using NeonHarbor.World.Markers;

namespace NeonHarbor.World;

public static class WorldDataLoader
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public static DistrictDataFile LoadDistricts(string json)
    {
        var dataFile = JsonSerializer.Deserialize<DistrictDataFile>(json, JsonOptions)
            ?? throw new InvalidOperationException("District data file was empty.");

        ValidateStableIds(dataFile.Districts.Select(district => district.Id), "district");
        foreach (var district in dataFile.Districts)
        {
            district.Validate();
        }

        return dataFile;
    }

    public static MapMarkerDataFile LoadMarkers(string json)
    {
        var dataFile = JsonSerializer.Deserialize<MapMarkerDataFile>(json, JsonOptions)
            ?? throw new InvalidOperationException("Map marker data file was empty.");

        ValidateStableIds(dataFile.Markers.Select(marker => marker.Id), "marker");
        return dataFile;
    }

    private static void ValidateStableIds(IEnumerable<string> ids, string label)
    {
        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var id in ids)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                throw new InvalidOperationException(label + " id is required.");
            }

            if (!seen.Add(id))
            {
                throw new InvalidOperationException("Duplicate " + label + " id '" + id + "'.");
            }
        }
    }
}
