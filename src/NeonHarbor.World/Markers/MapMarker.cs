using System;
using System.Collections.Generic;
using NeonHarbor.World.Districts;

namespace NeonHarbor.World.Markers
{
    public struct MapPosition
    {
        public MapPosition(float x, float y, float z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        public float X { get; }
        public float Y { get; }
        public float Z { get; }
    }

    public sealed record MapMarker
    {
        private readonly string? _category;

        public MapMarker()
        {
        }

        public MapMarker(string markerId, string category, string targetId, string displayName, string locationId, MapPosition position)
        {
            Id = RequireText(markerId, nameof(markerId));
            Kind = ParseKind(category);
            Category = RequireText(category, nameof(category));
            SourceId = RequireText(targetId, nameof(targetId));
            DisplayName = string.IsNullOrWhiteSpace(displayName) ? targetId : displayName;
            LocationId = RequireText(locationId, nameof(locationId));
            DistrictId = locationId;
            Coordinate = new MapCoordinate(position.X, position.Y, position.Z);
        }

        public string Id { get; init; } = string.Empty;
        public MapMarkerKind Kind { get; init; } = MapMarkerKind.Objective;
        public string DistrictId { get; init; } = string.Empty;
        public string DisplayName { get; init; } = string.Empty;
        public MapCoordinate Coordinate { get; init; } = MapCoordinate.Origin;
        public bool IsActive { get; init; } = true;
        public bool IsDiscovered { get; init; } = true;
        public bool RequiresUnlockedDistrict { get; init; } = true;
        public string? SourceId { get; init; }
        public string LocationId { get; init; } = string.Empty;
        public IReadOnlyList<string> Tags { get; init; } = Array.Empty<string>();

        public string MarkerId
        {
            get { return Id; }
        }

        public string Category
        {
            get { return _category ?? CategoryForKind(Kind); }
            init { _category = value; }
        }

        public string TargetId
        {
            get { return SourceId ?? Id; }
        }

        public MapPosition Position
        {
            get { return new MapPosition(Coordinate.X, Coordinate.Y, Coordinate.Z); }
        }

        private static MapMarkerKind ParseKind(string category)
        {
            if (Enum.TryParse(category, ignoreCase: true, out MapMarkerKind kind))
            {
                return kind;
            }

            return MapMarkerKind.Objective;
        }

        private static string CategoryForKind(MapMarkerKind kind)
        {
            return kind switch
            {
                MapMarkerKind.DeadDrop => "dead_drop",
                MapMarkerKind.PoliceCheckpoint => "police_checkpoint",
                _ => kind.ToString().ToLowerInvariant()
            };
        }

        private static string RequireText(string value, string parameterName)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Value is required.", parameterName);
            }

            return value;
        }
    }

    public sealed class MarkerRegistry
    {
        private readonly Dictionary<string, MapMarker> _markers = new Dictionary<string, MapMarker>(StringComparer.Ordinal);

        public IReadOnlyCollection<MapMarker> Markers
        {
            get { return _markers.Values; }
        }

        public void Upsert(MapMarker marker)
        {
            if (marker == null)
            {
                throw new ArgumentNullException(nameof(marker));
            }

            _markers[marker.MarkerId] = marker;
        }

        public bool TryGet(string markerId, out MapMarker marker)
        {
            return _markers.TryGetValue(markerId, out marker!);
        }

        public List<MapMarker> GetByCategory(string category)
        {
            var results = new List<MapMarker>();
            foreach (MapMarker marker in _markers.Values)
            {
                if (string.Equals(marker.Category, category, StringComparison.Ordinal))
                {
                    results.Add(marker);
                }
            }

            return results;
        }
    }
}
