using System;
using System.Collections.Generic;

namespace NeonHarbor.World.Districts;

public sealed record DistrictDefinition
{
    public required string Id { get; init; }
    public required string DisplayName { get; init; }
    public required string UnlockStage { get; init; }
    public required string CustomerStandardRange { get; init; }
    public required string Identity { get; init; }
    public float BasePolicePressure { get; init; }
    public float RivalInfluence { get; init; }
    public required DistrictUnlockCondition UnlockCondition { get; init; }
    public IReadOnlyList<string> CustomerIds { get; init; } = Array.Empty<string>();
    public IReadOnlyList<string> SupplierIds { get; init; } = Array.Empty<string>();
    public IReadOnlyList<DistrictLocationDefinition> DeadDropCandidates { get; init; } = Array.Empty<DistrictLocationDefinition>();
    public IReadOnlyList<CheckpointLocationDefinition> Checkpoints { get; init; } = Array.Empty<CheckpointLocationDefinition>();
    public IReadOnlyList<DistrictLocationDefinition> Vendors { get; init; } = Array.Empty<DistrictLocationDefinition>();
    public IReadOnlyList<DistrictLocationDefinition> Properties { get; init; } = Array.Empty<DistrictLocationDefinition>();
    public IReadOnlyList<DistrictLocationDefinition> DiscoveryLocations { get; init; } = Array.Empty<DistrictLocationDefinition>();

    public void Validate()
    {
        RequireId(Id, nameof(Id));
        RequireId(DisplayName, nameof(DisplayName));

        if (BasePolicePressure is < 0f or > 1f)
        {
            throw new InvalidOperationException($"District '{Id}' has police pressure outside 0..1.");
        }

        if (RivalInfluence is < 0f or > 1f)
        {
            throw new InvalidOperationException($"District '{Id}' has rival influence outside 0..1.");
        }

        var ids = new HashSet<string>(StringComparer.Ordinal);
        foreach (var locationId in EnumerateLocationIds())
        {
            RequireId(locationId, "Location.Id");
            if (!ids.Add(locationId))
            {
                throw new InvalidOperationException($"District '{Id}' has duplicate location id '{locationId}'.");
            }
        }
    }

    private IEnumerable<string> EnumerateLocationIds()
    {
        foreach (var location in DeadDropCandidates)
        {
            yield return location.Id;
        }

        foreach (var checkpoint in Checkpoints)
        {
            yield return checkpoint.Id;
        }

        foreach (var vendor in Vendors)
        {
            yield return vendor.Id;
        }

        foreach (var property in Properties)
        {
            yield return property.Id;
        }

        foreach (var discovery in DiscoveryLocations)
        {
            yield return discovery.Id;
        }
    }

    private static void RequireId(string value, string name)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidOperationException($"{name} is required.");
        }
    }
}
