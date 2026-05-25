using System;
using NeonHarbor.Gameplay.Products;

namespace NeonHarbor.Gameplay.Debug
{
    public static class ProductDebugCommands
    {
        public static NhSpawnProductCommand CreateDefaultSpawnCommand(Func<DateTimeOffset> utcNow)
        {
            var valueConfig = ProductValueConfig.CreateDefault();
            var factory = new ProductFactory(new ProductValueCalculator(valueConfig));
            return new NhSpawnProductCommand(ProductCatalog.CreateProductLookup(), factory, utcNow);
        }

        public static void Register(DebugCommandRouter router, NhSpawnProductCommand spawnProductCommand)
        {
            if (router == null)
            {
                throw new ArgumentNullException("router");
            }

            if (spawnProductCommand == null)
            {
                throw new ArgumentNullException("spawnProductCommand");
            }

            router.Register(spawnProductCommand.Name, spawnProductCommand.Execute);
        }
    }
}
