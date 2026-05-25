using NeonHarbor.Core.Contracts;
using NeonHarbor.Gameplay.Properties;

namespace NeonHarbor.Gameplay.BuildMode;

public enum BuildObjectCategory
{
    Furniture,
    Container,
    Station,
    EmployeeSupport
}

public sealed class BuildObjectDefinition
{
    public BuildObjectDefinition(
        string id,
        string displayName,
        BuildableSize size,
        BuildObjectCategory category,
        IEnumerable<string>? requiredFeatures = null,
        bool requiresWater = false,
        bool requiresPower = false)
    {
        if (!StableId.IsValid(id))
        {
            throw new ArgumentException($"Invalid build object ID '{id}'.", nameof(id));
        }

        Id = id;
        DisplayName = string.IsNullOrWhiteSpace(displayName) ? id : displayName;
        Size = size;
        Category = category;
        RequiredFeatures = requiredFeatures?
            .Where(feature => !string.IsNullOrWhiteSpace(feature))
            .Select(feature => feature.Trim())
            .Distinct(StringComparer.Ordinal)
            .ToArray() ?? Array.Empty<string>();
        RequiresWater = requiresWater;
        RequiresPower = requiresPower;
    }

    public string Id { get; }

    public string DisplayName { get; }

    public BuildableSize Size { get; }

    public BuildObjectCategory Category { get; }

    public IReadOnlyList<string> RequiredFeatures { get; }

    public bool RequiresWater { get; }

    public bool RequiresPower { get; }

    public bool RegistersContainer => Category == BuildObjectCategory.Container;

    public bool RegistersStation => Category == BuildObjectCategory.Station;
}

public sealed record PlacementResult(bool Success, string? Reason = null, string? PlacedObjectId = null)
{
    public static PlacementResult Ok(string? placedObjectId = null) => new(true, null, placedObjectId);

    public static PlacementResult Fail(string reason) => new(false, reason);
}

public sealed record PlacedObjectRegistration(
    string PropertyId,
    string PlacedObjectId,
    string ObjectDefinitionId,
    GridPosition Position,
    int RotationDegrees);

public sealed class BuildModeService
{
    private readonly PropertyCatalog propertyCatalog;
    private readonly PropertyPortfolio portfolio;
    private readonly Dictionary<string, BuildObjectDefinition> objectDefinitions;

    public BuildModeService(
        PropertyCatalog propertyCatalog,
        PropertyPortfolio portfolio,
        IEnumerable<BuildObjectDefinition> objectDefinitions)
    {
        this.propertyCatalog = propertyCatalog;
        this.portfolio = portfolio;
        this.objectDefinitions = new Dictionary<string, BuildObjectDefinition>(StringComparer.Ordinal);

        foreach (BuildObjectDefinition definition in objectDefinitions)
        {
            if (this.objectDefinitions.ContainsKey(definition.Id))
            {
                throw new InvalidOperationException($"Duplicate build object ID '{definition.Id}'.");
            }

            this.objectDefinitions.Add(definition.Id, definition);
        }
    }

    public PlacementResult Place(
        StableId propertyId,
        StableId objectDefinitionId,
        GridPosition position,
        int rotationDegrees,
        string? placedObjectId = null)
    {
        PlacementResult validation = ValidatePlacement(propertyId, objectDefinitionId, position, rotationDegrees);
        if (!validation.Success)
        {
            return validation;
        }

        OwnedPropertyState state = portfolio.AddOwned(propertyId.Value);
        string id = string.IsNullOrWhiteSpace(placedObjectId) ? Guid.NewGuid().ToString("N") : placedObjectId;
        state.PlacedObjects.Add(new PlacedBuildObjectState(id, objectDefinitionId.Value, position, rotationDegrees));
        return PlacementResult.Ok(id);
    }

    public PlacementResult Move(StableId propertyId, string placedObjectId, GridPosition position)
    {
        if (!TryFindPlaced(propertyId.Value, placedObjectId, out PlacedBuildObjectState? placed))
        {
            return PlacementResult.Fail("placed_object_unknown");
        }

        var objectId = new StableId(placed!.ObjectDefinitionId);
        PlacementResult validation = ValidatePlacement(propertyId, objectId, position, placed.RotationDegrees, placedObjectId);
        if (!validation.Success)
        {
            return validation;
        }

        placed.Position = position;
        return PlacementResult.Ok(placedObjectId);
    }

    public PlacementResult Rotate(StableId propertyId, string placedObjectId, int rotationDegrees)
    {
        if (!TryFindPlaced(propertyId.Value, placedObjectId, out PlacedBuildObjectState? placed))
        {
            return PlacementResult.Fail("placed_object_unknown");
        }

        var objectId = new StableId(placed!.ObjectDefinitionId);
        PlacementResult validation = ValidatePlacement(propertyId, objectId, placed.Position, rotationDegrees, placedObjectId);
        if (!validation.Success)
        {
            return validation;
        }

        placed.RotationDegrees = BuildRotation.NormalizeDegrees(rotationDegrees);
        return PlacementResult.Ok(placedObjectId);
    }

    public PlacementResult Remove(StableId propertyId, string placedObjectId)
    {
        if (!portfolio.TryGetOwned(propertyId.Value, out OwnedPropertyState? state))
        {
            return PlacementResult.Fail("property_not_owned");
        }

        PlacedBuildObjectState? placed = state!.PlacedObjects.FirstOrDefault(item => item.PlacedObjectId == placedObjectId);
        if (placed is null)
        {
            return PlacementResult.Fail("placed_object_unknown");
        }

        state.PlacedObjects.Remove(placed);
        return PlacementResult.Ok(placedObjectId);
    }

    public PlacementResult ValidatePlacement(
        StableId propertyId,
        StableId objectDefinitionId,
        GridPosition position,
        int rotationDegrees,
        string? ignorePlacedObjectId = null)
    {
        if (!portfolio.IsOwned(propertyId.Value))
        {
            return PlacementResult.Fail("property_not_owned");
        }

        if (!propertyCatalog.TryGet(propertyId, out PropertyDefinition? property))
        {
            return PlacementResult.Fail("property_unknown");
        }

        if (!objectDefinitions.TryGetValue(objectDefinitionId.Value, out BuildObjectDefinition? buildObject))
        {
            return PlacementResult.Fail("build_object_unknown");
        }

        if (!property!.BuildableSize.IsUsable)
        {
            return PlacementResult.Fail("property_not_buildable");
        }

        if (!buildObject.Size.IsUsable)
        {
            return PlacementResult.Fail("build_object_not_buildable");
        }

        if (buildObject.RequiresWater && !property.HasWater)
        {
            return PlacementResult.Fail("requires_water");
        }

        if (buildObject.RequiresPower && !property.HasPower)
        {
            return PlacementResult.Fail("requires_power");
        }

        foreach (string feature in buildObject.RequiredFeatures)
        {
            if (!property.SupportsFeature(feature))
            {
                return PlacementResult.Fail("feature_not_supported");
            }
        }

        if (buildObject.Category == BuildObjectCategory.EmployeeSupport && !property.AllowsEmployees)
        {
            return PlacementResult.Fail("employees_not_allowed");
        }

        BuildableSize footprint = GetFootprint(buildObject.Size, rotationDegrees);
        if (position.X < 0 || position.Y < 0 ||
            position.X + footprint.Width > property.BuildableSize.Width ||
            position.Y + footprint.Depth > property.BuildableSize.Depth)
        {
            return PlacementResult.Fail("outside_buildable_area");
        }

        if (!portfolio.TryGetOwned(propertyId.Value, out OwnedPropertyState? state))
        {
            return PlacementResult.Fail("property_not_owned");
        }

        foreach (PlacedBuildObjectState placed in state!.PlacedObjects)
        {
            if (placed.PlacedObjectId == ignorePlacedObjectId)
            {
                continue;
            }

            if (!objectDefinitions.TryGetValue(placed.ObjectDefinitionId, out BuildObjectDefinition? placedDefinition))
            {
                continue;
            }

            BuildableSize placedFootprint = GetFootprint(placedDefinition.Size, placed.RotationDegrees);
            if (Overlaps(position, footprint, placed.Position, placedFootprint))
            {
                return PlacementResult.Fail("overlaps_existing_object");
            }
        }

        return PlacementResult.Ok();
    }

    public IReadOnlyList<PlacedObjectRegistration> GetContainerRegistrations(StableId propertyId)
    {
        return GetRegistrations(propertyId, definition => definition.RegistersContainer);
    }

    public IReadOnlyList<PlacedObjectRegistration> GetStationRegistrations(StableId propertyId)
    {
        return GetRegistrations(propertyId, definition => definition.RegistersStation);
    }

    private IReadOnlyList<PlacedObjectRegistration> GetRegistrations(
        StableId propertyId,
        Func<BuildObjectDefinition, bool> predicate)
    {
        if (!portfolio.TryGetOwned(propertyId.Value, out OwnedPropertyState? state))
        {
            return Array.Empty<PlacedObjectRegistration>();
        }

        return state!.PlacedObjects
            .Where(placed => objectDefinitions.TryGetValue(placed.ObjectDefinitionId, out BuildObjectDefinition? definition) && predicate(definition))
            .Select(placed => new PlacedObjectRegistration(
                propertyId.Value,
                placed.PlacedObjectId,
                placed.ObjectDefinitionId,
                placed.Position,
                placed.RotationDegrees))
            .ToArray();
    }

    private bool TryFindPlaced(string propertyId, string placedObjectId, out PlacedBuildObjectState? placed)
    {
        placed = null;

        if (!portfolio.TryGetOwned(propertyId, out OwnedPropertyState? state))
        {
            return false;
        }

        placed = state!.PlacedObjects.FirstOrDefault(item => item.PlacedObjectId == placedObjectId);
        return placed is not null;
    }

    private static BuildableSize GetFootprint(BuildableSize size, int rotationDegrees)
    {
        int normalized = BuildRotation.NormalizeDegrees(rotationDegrees);
        return normalized is 90 or 270
            ? new BuildableSize(size.Depth, size.Width)
            : size;
    }

    private static bool Overlaps(GridPosition aPosition, BuildableSize aSize, GridPosition bPosition, BuildableSize bSize)
    {
        return aPosition.X < bPosition.X + bSize.Width &&
            aPosition.X + aSize.Width > bPosition.X &&
            aPosition.Y < bPosition.Y + bSize.Depth &&
            aPosition.Y + aSize.Depth > bPosition.Y;
    }
}
