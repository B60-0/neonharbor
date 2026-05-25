using System;
using NeonHarbor.Gameplay.Products;

namespace NeonHarbor.Gameplay.Packaging
{
    public sealed class PackagedProductInstance
    {
        public PackagedProductInstance(
            string packageDefinitionId,
            int unitsPerPackage,
            int packageCount,
            ProductInstance containedProduct)
        {
            if (string.IsNullOrWhiteSpace(packageDefinitionId))
            {
                throw new ArgumentException("Package definition id is required.", "packageDefinitionId");
            }

            if (unitsPerPackage <= 0)
            {
                throw new ArgumentOutOfRangeException("unitsPerPackage", "Units per package must be positive.");
            }

            if (packageCount <= 0)
            {
                throw new ArgumentOutOfRangeException("packageCount", "Package count must be positive.");
            }

            if (containedProduct == null)
            {
                throw new ArgumentNullException("containedProduct");
            }

            var expectedUnits = unitsPerPackage * packageCount;
            if (containedProduct.Quantity != expectedUnits)
            {
                throw new ArgumentException(
                    "Contained product quantity must match units per package times package count.",
                    "containedProduct");
            }

            PackageDefinitionId = packageDefinitionId;
            UnitsPerPackage = unitsPerPackage;
            PackageCount = packageCount;
            ContainedProduct = containedProduct;
        }

        public string PackageDefinitionId { get; private set; }
        public int UnitsPerPackage { get; private set; }
        public int PackageCount { get; private set; }
        public int TotalUnits { get { return UnitsPerPackage * PackageCount; } }
        public ProductInstance ContainedProduct { get; private set; }

        public bool CanStackWith(PackagedProductInstance other)
        {
            if (other == null)
            {
                return false;
            }

            return PackageDefinitionId == other.PackageDefinitionId
                && UnitsPerPackage == other.UnitsPerPackage
                && ContainedProduct.HasSameMetadata(other.ContainedProduct);
        }

        public ProductMetadataSnapshot ToSnapshot()
        {
            return ContainedProduct.ToSnapshot(PackageDefinitionId, TotalUnits);
        }
    }
}
