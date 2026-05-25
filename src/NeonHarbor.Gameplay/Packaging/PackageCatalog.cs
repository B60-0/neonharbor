using System.Collections.Generic;

namespace NeonHarbor.Gameplay.Packaging
{
    public static class PackageCatalog
    {
        public static IReadOnlyList<PackageDefinition> CreateDefaultPackages()
        {
            return new List<PackageDefinition>
            {
                new PackageDefinition("pouch", "Pouch", 1, "drifter_ii", 50),
                new PackageDefinition("jar", "Jar", 5, "drifter_iii", 20),
                new PackageDefinition("crate", "Crate", 20, "captain_i", 5)
            };
        }

        public static Dictionary<string, PackageDefinition> CreatePackageLookup()
        {
            var lookup = new Dictionary<string, PackageDefinition>();
            foreach (var package in CreateDefaultPackages())
            {
                lookup.Add(package.Id, package);
            }

            return lookup;
        }
    }
}
