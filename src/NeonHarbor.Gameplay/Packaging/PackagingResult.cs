using NeonHarbor.Gameplay.Products;

namespace NeonHarbor.Gameplay.Packaging
{
    public sealed class PackagingResult
    {
        public PackagingResult(PackagedProductInstance package, ProductInstance? remainingProduct)
        {
            Package = package;
            RemainingProduct = remainingProduct;
        }

        public PackagedProductInstance Package { get; private set; }
        public ProductInstance? RemainingProduct { get; private set; }
    }
}
