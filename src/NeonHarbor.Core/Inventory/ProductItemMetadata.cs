using System;
using System.Collections.Generic;
using System.Linq;
using NeonHarbor.Core.Contracts;

namespace NeonHarbor.Core.Inventory;

public sealed class ProductItemMetadata : IEquatable<ProductItemMetadata>
{
    public const int CurrentSchemaVersion = 1;

    public ProductItemMetadata(
        string productDefinitionId,
        string variantName,
        QualityTier quality,
        IEnumerable<string> effects,
        IEnumerable<string> additiveHistory,
        int baseValue,
        int calculatedValue,
        float risk,
        string packageType,
        int unitCount,
        DateTimeOffset createdAtUtc)
    {
        if (!StableId.IsValid(productDefinitionId))
        {
            throw new ArgumentException("Product definition ID must be a stable ID.", nameof(productDefinitionId));
        }

        if (string.IsNullOrWhiteSpace(variantName))
        {
            throw new ArgumentException("Variant name is required.", nameof(variantName));
        }

        if (effects == null)
        {
            throw new ArgumentNullException(nameof(effects));
        }

        if (additiveHistory == null)
        {
            throw new ArgumentNullException(nameof(additiveHistory));
        }

        string[] effectArray = effects.ToArray();
        string[] additiveArray = additiveHistory.ToArray();

        if (effectArray.Any(effect => !StableId.IsValid(effect)))
        {
            throw new ArgumentException("Effect IDs must be stable IDs.", nameof(effects));
        }

        if (additiveArray.Any(additive => !StableId.IsValid(additive)))
        {
            throw new ArgumentException("Additive history IDs must be stable IDs.", nameof(additiveHistory));
        }

        if (!StableId.IsValid(packageType))
        {
            throw new ArgumentException("Package type must be a stable ID.", nameof(packageType));
        }

        if (unitCount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(unitCount), "Unit count must be positive.");
        }

        ProductDefinitionId = productDefinitionId;
        VariantName = variantName;
        Quality = quality;
        Effects = effectArray;
        AdditiveHistory = additiveArray;
        BaseValue = baseValue;
        CalculatedValue = calculatedValue;
        Risk = risk;
        PackageType = packageType;
        UnitCount = unitCount;
        CreatedAtUtc = createdAtUtc.ToUniversalTime();
    }

    public int SchemaVersion => CurrentSchemaVersion;

    public string ProductDefinitionId { get; }

    public string VariantName { get; }

    public QualityTier Quality { get; }

    public IReadOnlyList<string> Effects { get; }

    public IReadOnlyList<string> AdditiveHistory { get; }

    public int BaseValue { get; }

    public int CalculatedValue { get; }

    public float Risk { get; }

    public string PackageType { get; }

    public int UnitCount { get; }

    public DateTimeOffset CreatedAtUtc { get; }

    public ProductItemMetadata Clone()
    {
        return new ProductItemMetadata(
            ProductDefinitionId,
            VariantName,
            Quality,
            Effects,
            AdditiveHistory,
            BaseValue,
            CalculatedValue,
            Risk,
            PackageType,
            UnitCount,
            CreatedAtUtc);
    }

    public bool Equals(ProductItemMetadata? other)
    {
        if (other is null)
        {
            return false;
        }

        return ProductDefinitionId == other.ProductDefinitionId
            && VariantName == other.VariantName
            && Quality == other.Quality
            && Effects.SequenceEqual(other.Effects, StringComparer.Ordinal)
            && AdditiveHistory.SequenceEqual(other.AdditiveHistory, StringComparer.Ordinal)
            && BaseValue == other.BaseValue
            && CalculatedValue == other.CalculatedValue
            && Risk.Equals(other.Risk)
            && PackageType == other.PackageType
            && UnitCount == other.UnitCount
            && CreatedAtUtc.Equals(other.CreatedAtUtc);
    }

    public override bool Equals(object? obj)
    {
        return Equals(obj as ProductItemMetadata);
    }

    public override int GetHashCode()
    {
        HashCode hash = new();
        hash.Add(ProductDefinitionId, StringComparer.Ordinal);
        hash.Add(VariantName, StringComparer.Ordinal);
        hash.Add(Quality);
        foreach (string effect in Effects)
        {
            hash.Add(effect, StringComparer.Ordinal);
        }

        foreach (string additive in AdditiveHistory)
        {
            hash.Add(additive, StringComparer.Ordinal);
        }

        hash.Add(BaseValue);
        hash.Add(CalculatedValue);
        hash.Add(Risk);
        hash.Add(PackageType, StringComparer.Ordinal);
        hash.Add(UnitCount);
        hash.Add(CreatedAtUtc);
        return hash.ToHashCode();
    }
}
