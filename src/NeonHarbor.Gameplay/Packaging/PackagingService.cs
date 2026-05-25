using System;
using NeonHarbor.Gameplay.Products;

namespace NeonHarbor.Gameplay.Packaging
{
    public sealed class PackagingService
    {
        public PackagingResult Package(
            ProductInstance looseProduct,
            PackageDefinition packageDefinition,
            int packageCount)
        {
            if (looseProduct == null)
            {
                throw new ArgumentNullException("looseProduct");
            }

            if (packageDefinition == null)
            {
                throw new ArgumentNullException("packageDefinition");
            }

            if (packageCount <= 0)
            {
                throw new ArgumentOutOfRangeException("packageCount", "Package count must be positive.");
            }

            if (packageCount > packageDefinition.StackLimit)
            {
                throw new InvalidOperationException(
                    "Package count " + packageCount + " exceeds stack limit " + packageDefinition.StackLimit + ".");
            }

            var requiredUnits = packageDefinition.UnitsContained * packageCount;
            if (looseProduct.Quantity < requiredUnits)
            {
                throw new InvalidOperationException(
                    "Not enough loose product units. Required " + requiredUnits + ", found " + looseProduct.Quantity + ".");
            }

            var packagedProduct = looseProduct.CloneWithQuantity(requiredUnits);
            var package = new PackagedProductInstance(
                packageDefinition.Id,
                packageDefinition.UnitsContained,
                packageCount,
                packagedProduct);

            var remainingUnits = looseProduct.Quantity - requiredUnits;
            var remaining = remainingUnits > 0 ? looseProduct.CloneWithQuantity(remainingUnits) : null;
            return new PackagingResult(package, remaining);
        }

        public ProductInstance Unpackage(PackagedProductInstance package)
        {
            if (package == null)
            {
                throw new ArgumentNullException("package");
            }

            return package.ContainedProduct.CloneWithQuantity(package.TotalUnits);
        }
    }
}
