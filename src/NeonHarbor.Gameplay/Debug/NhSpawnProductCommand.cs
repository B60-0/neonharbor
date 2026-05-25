using System;
using System.Collections.Generic;
using NeonHarbor.Gameplay.Products;

namespace NeonHarbor.Gameplay.Debug
{
    public sealed class NhSpawnProductCommand
    {
        private readonly IDictionary<string, ProductDefinition> products;
        private readonly ProductFactory productFactory;
        private readonly Func<DateTimeOffset> utcNow;
        private readonly List<ProductInstance> spawnedProducts;

        public NhSpawnProductCommand(
            IDictionary<string, ProductDefinition> products,
            ProductFactory productFactory,
            Func<DateTimeOffset> utcNow)
        {
            if (products == null)
            {
                throw new ArgumentNullException("products");
            }

            this.products = products;
            this.productFactory = productFactory ?? new ProductFactory(new ProductValueCalculator(ProductValueConfig.CreateDefault()));
            this.utcNow = utcNow ?? (() => DateTimeOffset.UtcNow);
            spawnedProducts = new List<ProductInstance>();
        }

        public string Name { get { return "nh_spawn_product"; } }
        public IReadOnlyList<ProductInstance> SpawnedProducts { get { return spawnedProducts; } }

        public string Execute(string[] args)
        {
            if (args == null || args.Length != 3)
            {
                return "usage: nh_spawn_product <productId> <quality> <quantity>";
            }

            var productId = args[0];
            ProductDefinition? product;
            if (!products.TryGetValue(productId, out product) || product == null)
            {
                return "unknown product id '" + productId + "'";
            }

            QualityTier quality;
            if (!QualityTierExtensions.TryParseStableId(args[1], out quality))
            {
                return "unknown quality tier '" + args[1] + "'";
            }

            int quantity;
            if (!int.TryParse(args[2], out quantity) || quantity <= 0)
            {
                return "quantity must be a positive integer";
            }

            var spawned = productFactory.Create(
                product,
                quality,
                new ProductEffectDefinition[0],
                new string[0],
                new[] { "debug:nh_spawn_product" },
                quantity,
                product.DisplayName,
                utcNow());

            spawnedProducts.Add(spawned);
            return "spawned " + quantity + " " + quality.ToStableId() + " units of " + product.Id;
        }
    }
}
