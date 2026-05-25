using System.Text.Json;
using NeonHarbor.Core.Contracts;

namespace NeonHarbor.Gameplay.Properties;

public enum PropertyKind
{
    Property,
    Business
}

public readonly record struct BuildableSize(int Width, int Depth)
{
    public bool IsUsable => Width > 0 && Depth > 0;
}

public sealed class PropertyDefinition
{
    public PropertyDefinition(
        string id,
        string displayName,
        int price,
        string districtId,
        BuildableSize buildableSize,
        int loadingBays,
        int employeeCap,
        decimal baseTemperatureCelsius,
        bool hasWater,
        bool hasPower,
        IEnumerable<string>? supportedFeatures = null,
        PropertyKind kind = PropertyKind.Property)
    {
        if (!StableId.IsValid(id))
        {
            throw new ArgumentException($"Invalid property ID '{id}'.", nameof(id));
        }

        if (!string.IsNullOrWhiteSpace(districtId) && !StableId.IsValid(districtId))
        {
            throw new ArgumentException($"Invalid district ID '{districtId}'.", nameof(districtId));
        }

        if (price < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(price), "Price cannot be negative.");
        }

        if (loadingBays < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(loadingBays), "Loading bay count cannot be negative.");
        }

        if (employeeCap < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(employeeCap), "Employee cap cannot be negative.");
        }

        Id = id;
        DisplayName = string.IsNullOrWhiteSpace(displayName) ? id : displayName;
        Price = price;
        DistrictId = districtId;
        BuildableSize = buildableSize;
        LoadingBays = loadingBays;
        EmployeeCap = employeeCap;
        BaseTemperatureCelsius = baseTemperatureCelsius;
        HasWater = hasWater;
        HasPower = hasPower;
        SupportedFeatures = supportedFeatures?
            .Where(feature => !string.IsNullOrWhiteSpace(feature))
            .Select(feature => feature.Trim())
            .Distinct(StringComparer.Ordinal)
            .ToArray() ?? Array.Empty<string>();
        Kind = kind;
    }

    public string Id { get; }

    public string DisplayName { get; }

    public int Price { get; }

    public string DistrictId { get; }

    public BuildableSize BuildableSize { get; }

    public int LoadingBays { get; }

    public int EmployeeCap { get; }

    public decimal BaseTemperatureCelsius { get; }

    public bool HasWater { get; }

    public bool HasPower { get; }

    public IReadOnlyList<string> SupportedFeatures { get; }

    public PropertyKind Kind { get; }

    public bool SupportsFeature(string feature)
    {
        return SupportedFeatures.Contains(feature, StringComparer.Ordinal);
    }

    public bool AllowsEmployees => EmployeeCap > 0 && SupportsFeature(PropertyFeatures.Employees);
}

public static class PropertyFeatures
{
    public const string Storage = "storage";
    public const string Stations = "stations";
    public const string Furniture = "furniture";
    public const string Employees = "employees";
}

public sealed class PropertyCatalog
{
    private readonly Dictionary<string, PropertyDefinition> definitions;

    public PropertyCatalog(IEnumerable<PropertyDefinition> definitions)
    {
        this.definitions = new Dictionary<string, PropertyDefinition>(StringComparer.Ordinal);

        foreach (PropertyDefinition definition in definitions)
        {
            if (this.definitions.ContainsKey(definition.Id))
            {
                throw new InvalidOperationException($"Duplicate property ID '{definition.Id}'.");
            }

            this.definitions.Add(definition.Id, definition);
        }
    }

    public IReadOnlyDictionary<string, PropertyDefinition> Definitions => definitions;

    public bool TryGet(string propertyId, out PropertyDefinition? definition)
    {
        return definitions.TryGetValue(propertyId, out definition);
    }

    public bool TryGet(StableId propertyId, out PropertyDefinition? definition)
    {
        return TryGet(propertyId.Value, out definition);
    }

    public int GetEmployeeCap(string propertyId)
    {
        return definitions.TryGetValue(propertyId, out PropertyDefinition? definition)
            ? definition.EmployeeCap
            : 0;
    }

    public static PropertyCatalog FromJsonDocuments(params string[] jsonDocuments)
    {
        var definitions = new List<PropertyDefinition>();
        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            ReadCommentHandling = JsonCommentHandling.Skip,
            AllowTrailingCommas = true
        };

        foreach (string json in jsonDocuments)
        {
            PropertyRegistryDocument? document = JsonSerializer.Deserialize<PropertyRegistryDocument>(json, options);
            if (document is null)
            {
                continue;
            }

            PropertyKind itemKind = string.Equals(document.Kind, "businesses", StringComparison.Ordinal)
                ? PropertyKind.Business
                : PropertyKind.Property;

            foreach (PropertyDefinitionDto item in document.Items)
            {
                definitions.Add(item.ToDefinition(itemKind));
            }

            foreach (PropertyDefinitionDto item in document.Properties)
            {
                definitions.Add(item.ToDefinition(PropertyKind.Property));
            }

            foreach (PropertyDefinitionDto item in document.Businesses)
            {
                definitions.Add(item.ToDefinition(PropertyKind.Business));
            }
        }

        return new PropertyCatalog(definitions);
    }

    private sealed class PropertyRegistryDocument
    {
        public string Kind { get; set; } = string.Empty;

        public List<PropertyDefinitionDto> Items { get; set; } = new();

        public List<PropertyDefinitionDto> Properties { get; set; } = new();

        public List<PropertyDefinitionDto> Businesses { get; set; } = new();
    }

    private sealed class PropertyDefinitionDto
    {
        public string Id { get; set; } = string.Empty;

        public string DisplayName { get; set; } = string.Empty;

        public int Price { get; set; }

        public string DistrictId { get; set; } = string.Empty;

        public string District { get; set; } = string.Empty;

        public JsonElement BuildableSize { get; set; }

        public int BuildableWidth { get; set; }

        public int BuildableDepth { get; set; }

        public int LoadingBays { get; set; }

        public int? EmployeeCap { get; set; }

        public int? EmployeeCapacity { get; set; }

        public decimal? BaseTemperatureCelsius { get; set; }

        public decimal? BaseTemperature { get; set; }

        public bool HasWater { get; set; }

        public bool HasPower { get; set; }

        public string[] SupportedFeatures { get; set; } = Array.Empty<string>();

        public PropertyDefinition ToDefinition(PropertyKind kind)
        {
            int employeeCap = EmployeeCap ?? EmployeeCapacity ?? 0;
            return new PropertyDefinition(
                Id,
                DisplayName,
                Price,
                string.IsNullOrWhiteSpace(DistrictId) ? District : DistrictId,
                ReadBuildableSize(),
                LoadingBays,
                employeeCap,
                BaseTemperatureCelsius ?? BaseTemperature ?? 20m,
                HasWater,
                HasPower,
                SupportedFeatures,
                kind);
        }

        private BuildableSize ReadBuildableSize()
        {
            if (BuildableSize.ValueKind == JsonValueKind.Object)
            {
                int width = ReadObjectInt(BuildableSize, "width");
                int depth = ReadObjectInt(BuildableSize, "depth");
                return new BuildableSize(width, depth);
            }

            if (BuildableSize.ValueKind == JsonValueKind.Number && BuildableSize.TryGetInt32(out int linearSize))
            {
                return new BuildableSize(linearSize, linearSize > 0 ? 1 : 0);
            }

            return new BuildableSize(BuildableWidth, BuildableDepth);
        }

        private static int ReadObjectInt(JsonElement element, string propertyName)
        {
            return element.TryGetProperty(propertyName, out JsonElement property) &&
                property.ValueKind == JsonValueKind.Number &&
                property.TryGetInt32(out int value)
                ? value
                : 0;
        }
    }
}
