using System;
using System.Collections.Generic;
using NeonHarbor.Gameplay.Debug;
using NeonHarbor.Gameplay.Packaging;
using NeonHarbor.Gameplay.Products;

namespace NeonHarbor.Tests
{
    public static class ProductSystemTests
    {
        public static void QualityMappingMapsNearestTier()
        {
            AssertEqual(QualityTier.Trash, QualityMapper.FromScore(-0.5d), "scores clamp to Trash");
            AssertEqual(QualityTier.Poor, QualityMapper.FromScore(0.125d), "midpoint rounds up to Poor");
            AssertEqual(QualityTier.Standard, QualityMapper.FromScore(0.50d), "0.50 maps to Standard");
            AssertEqual(QualityTier.Premium, QualityMapper.FromScore(0.74d), "0.74 maps to Premium");
            AssertEqual(QualityTier.Pristine, QualityMapper.FromScore(0.875d), "0.875 maps to Pristine");
            AssertEqual("premium", QualityTier.Premium.ToStableId(), "stable quality id");
            AssertEqual(0.75d, QualityTier.Premium.ToScore(), "quality score");
        }

        public static void ValueCalculationUsesBaseEffectsQualityAndMultipliers()
        {
            var product = new ProductDefinition("test_bloom", "Test Bloom", "bloom", 100, QualityTier.Standard, "drifter_i", 4);
            var config = ProductValueConfig.CreateDefault();
            config.GlobalValueMultiplier = 2.0m;
            config.FamilyMultipliers["bloom"] = 1.1m;

            var calculator = new ProductValueCalculator(config);
            var result = calculator.Calculate(
                product,
                QualityTier.Premium,
                new[]
                {
                    new ProductEffectDefinition("rush", "Rush", 10, 1),
                    new ProductEffectDefinition("glow", "Glow", 15, 2)
                });

            AssertEqual(100, result.BaseValue, "base value");
            AssertEqual(25, result.EffectValue, "effect value");
            AssertEqual(344, result.FinalValue, "rounded final value");
        }

        public static void PackageAndUnpackagePreserveQuantities()
        {
            var product = CreateTestProduct(20);
            var jar = new PackageDefinition("jar", "Jar", 5, "drifter_iii", 20);
            var service = new PackagingService();

            var result = service.Package(product, jar, 2);
            AssertEqual(10, result.Package.TotalUnits, "package total units");
            if (result.RemainingProduct == null)
            {
                throw new InvalidOperationException("remaining loose product exists: expected true.");
            }

            AssertEqual(10, result.RemainingProduct.Quantity, "remaining loose units");

            var unpacked = service.Unpackage(result.Package);
            AssertEqual(10, unpacked.Quantity, "unpacked units");
        }

        public static void PackageMetadataPreservesVariantEffectsQualityAndHistory()
        {
            var product = CreateTestProduct(20);
            var pouch = new PackageDefinition("pouch", "Pouch", 1, "drifter_ii", 50);
            var service = new PackagingService();

            var result = service.Package(product, pouch, 3);
            var unpacked = service.Unpackage(result.Package);
            var snapshot = result.Package.ToSnapshot();

            AssertEqual("bloom_seafoam", unpacked.ProductId, "product id");
            AssertEqual("Seafoam Glow", unpacked.VariantName, "variant name");
            AssertEqual(QualityTier.Premium, unpacked.Quality, "quality");
            AssertSequence(new[] { "rush", "glow" }, unpacked.EffectIds, "effects");
            AssertSequence(new[] { "zest_cola", "blue_rinse" }, unpacked.AdditiveHistory, "additive history");
            AssertSequence(new[] { "grown:pod_a", "dried:rack_b" }, unpacked.CraftingHistory, "crafting history");
            AssertEqual(35, snapshot.BaseValue, "snapshot base value");
            AssertEqual(68, snapshot.CalculatedValue, "snapshot calculated value");
            AssertEqual("pouch", snapshot.PackageDefinitionId, "snapshot package id");
            AssertEqual(3, snapshot.ContainedUnits, "snapshot contained units");
        }

        public static void SpawnProductDebugCommandCreatesExpectedInstance()
        {
            var router = new DebugCommandRouter();
            var command = ProductDebugCommands.CreateDefaultSpawnCommand(
                () => DateTimeOffset.FromUnixTimeSeconds(1234));
            ProductDebugCommands.Register(router, command);

            DebugCommandResult result = router.Execute("nh_spawn_product bloom_seafoam pristine 7");

            AssertTrue(result.Success, "debug command handled");
            AssertTrue(result.Message.Contains("spawned"), "debug command output");
            AssertEqual(1, command.SpawnedProducts.Count, "spawned stack count");
            AssertEqual("bloom_seafoam", command.SpawnedProducts[0].ProductId, "spawned product id");
            AssertEqual(QualityTier.Pristine, command.SpawnedProducts[0].Quality, "spawned quality");
            AssertEqual(7, command.SpawnedProducts[0].Quantity, "spawned quantity");
            AssertSequence(new[] { "debug:nh_spawn_product" }, command.SpawnedProducts[0].CraftingHistory, "debug history");
        }

        private static ProductInstance CreateTestProduct(int quantity)
        {
            return new ProductInstance(
                "bloom_seafoam",
                "Seafoam Glow",
                QualityTier.Premium,
                new[] { "rush", "glow" },
                new[] { "zest_cola", "blue_rinse" },
                new[] { "grown:pod_a", "dried:rack_b" },
                35,
                68,
                3,
                quantity,
                DateTimeOffset.FromUnixTimeSeconds(1000));
        }

        private static void AssertEqual<T>(T expected, T actual, string label)
        {
            if (!EqualityComparer<T>.Default.Equals(expected, actual))
            {
                throw new InvalidOperationException(label + ": expected '" + expected + "', got '" + actual + "'.");
            }
        }

        private static void AssertTrue(bool value, string label)
        {
            if (!value)
            {
                throw new InvalidOperationException(label + ": expected true.");
            }
        }

        private static void AssertSequence(IEnumerable<string> expected, IReadOnlyList<string> actual, string label)
        {
            var expectedList = new List<string>(expected);
            if (expectedList.Count != actual.Count)
            {
                throw new InvalidOperationException(label + ": expected " + expectedList.Count + " values, got " + actual.Count + ".");
            }

            for (var index = 0; index < expectedList.Count; index++)
            {
                if (!string.Equals(expectedList[index], actual[index], StringComparison.Ordinal))
                {
                    throw new InvalidOperationException(
                        label + " at " + index + ": expected '" + expectedList[index] + "', got '" + actual[index] + "'.");
                }
            }
        }
    }
}
