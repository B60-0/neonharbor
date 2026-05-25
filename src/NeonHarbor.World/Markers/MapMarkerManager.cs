using System;
using System.Collections.Generic;
using System.Linq;
using NeonHarbor.World.Districts;

namespace NeonHarbor.World.Markers;

public sealed class MapMarkerManager
{
    private readonly Dictionary<string, MapMarker> _markers = new(StringComparer.Ordinal);

    public IReadOnlyCollection<MapMarker> Markers => _markers.Values;

    public void Register(MapMarker marker)
    {
        if (string.IsNullOrWhiteSpace(marker.Id))
        {
            throw new ArgumentException("Marker id is required.", nameof(marker));
        }

        _markers[marker.Id] = marker;
    }

    public void RegisterDistrictMarkers(DistrictDefinition district)
    {
        foreach (var deadDrop in district.DeadDropCandidates)
        {
            Register(ToMarker(district.Id, deadDrop, MapMarkerKind.DeadDrop, isDiscovered: false));
        }

        foreach (var property in district.Properties)
        {
            Register(ToMarker(district.Id, property, MapMarkerKind.Property, isDiscovered: true));
        }

        foreach (var vendor in district.Vendors)
        {
            Register(ToMarker(district.Id, vendor, MapMarkerKind.Vendor, isDiscovered: true));
        }

        foreach (var checkpoint in district.Checkpoints)
        {
            Register(new MapMarker
            {
                Id = $"marker.{checkpoint.Id}",
                Kind = MapMarkerKind.PoliceCheckpoint,
                DistrictId = district.Id,
                DisplayName = checkpoint.DisplayName,
                Coordinate = checkpoint.Coordinate,
                IsActive = false,
                IsDiscovered = true,
                RequiresUnlockedDistrict = true,
                SourceId = checkpoint.Id,
                Tags = checkpoint.Tags
            });
        }
    }

    public bool Remove(string markerId)
    {
        return _markers.Remove(markerId);
    }

    public void SetMarkerState(string markerId, bool? isActive = null, bool? isDiscovered = null)
    {
        if (!_markers.TryGetValue(markerId, out var marker))
        {
            throw new KeyNotFoundException($"Unknown marker id '{markerId}'.");
        }

        _markers[markerId] = marker with
        {
            IsActive = isActive ?? marker.IsActive,
            IsDiscovered = isDiscovered ?? marker.IsDiscovered
        };
    }

    public IReadOnlyList<MapMarker> GetVisibleMarkers(MapMarkerFilter filter)
    {
        return _markers.Values
            .Where(filter.Allows)
            .OrderBy(marker => marker.Kind)
            .ThenBy(marker => marker.DisplayName, StringComparer.Ordinal)
            .ToArray();
    }

    public void RefreshCheckpointActivity(DistrictDefinition district, int dayOfWeek, int hour)
    {
        foreach (var checkpoint in district.Checkpoints)
        {
            var markerId = $"marker.{checkpoint.Id}";
            if (_markers.ContainsKey(markerId))
            {
                SetMarkerState(markerId, isActive: checkpoint.Schedule.IsActive(dayOfWeek, hour));
            }
        }
    }

    private static MapMarker ToMarker(string districtId, DistrictLocationDefinition location, MapMarkerKind kind, bool isDiscovered)
    {
        return new MapMarker
        {
            Id = $"marker.{location.Id}",
            Kind = kind,
            DistrictId = districtId,
            DisplayName = location.DisplayName,
            Coordinate = location.Coordinate,
            IsDiscovered = isDiscovered,
            RequiresUnlockedDistrict = true,
            SourceId = location.Id,
            Tags = location.Tags
        };
    }
}
