using System;
using System.IO;
using System.Linq;
using NeonHarbor.World;

namespace NeonHarbor.Tests
{
    internal static class WorldDataLoaderTests
    {
        public static void LoadsDataFiles()
        {
            string root = FindRepositoryRoot();
            string districtJson = File.ReadAllText(Path.Combine(root, "data", "districts.json"));
            string markerJson = File.ReadAllText(Path.Combine(root, "data", "map_markers.json"));

            var districts = WorldDataLoader.LoadDistricts(districtJson);
            var markers = WorldDataLoader.LoadMarkers(markerJson);

            TestAssert.True(districts.Districts.Count >= 7, "District data should include six main districts plus Storm Drains.");
            TestAssert.True(markers.Markers.Any(marker => marker.Kind.ToString() == "Objective"), "Marker data should include an objective marker.");
        }

        public static void RejectsDuplicateIds()
        {
            const string duplicateDistrictJson = @"{
  ""schemaVersion"": 1,
  ""districts"": [
    {
      ""id"": ""rust_quay"",
      ""displayName"": ""Rust Quay"",
      ""unlockStage"": ""Tutorial"",
      ""customerStandardRange"": ""Low"",
      ""identity"": ""Test"",
      ""basePolicePressure"": 0.1,
      ""rivalInfluence"": 0.1,
      ""unlockCondition"": { ""alwaysUnlocked"": true }
    },
    {
      ""id"": ""rust_quay"",
      ""displayName"": ""Rust Quay Clone"",
      ""unlockStage"": ""Tutorial"",
      ""customerStandardRange"": ""Low"",
      ""identity"": ""Test"",
      ""basePolicePressure"": 0.1,
      ""rivalInfluence"": 0.1,
      ""unlockCondition"": { ""alwaysUnlocked"": true }
    }
  ]
}";

            try
            {
                WorldDataLoader.LoadDistricts(duplicateDistrictJson);
            }
            catch (InvalidOperationException ex)
            {
                if (ex.Message.Contains("Duplicate district id", StringComparison.Ordinal))
                {
                    return;
                }

                throw;
            }

            throw new InvalidOperationException("Duplicate district IDs should be rejected.");
        }

        private static string FindRepositoryRoot()
        {
            DirectoryInfo? directory = new DirectoryInfo(AppContext.BaseDirectory);
            while (directory != null)
            {
                if (File.Exists(Path.Combine(directory.FullName, "AGENTS.md")) &&
                    Directory.Exists(Path.Combine(directory.FullName, "data")))
                {
                    return directory.FullName;
                }

                directory = directory.Parent;
            }

            throw new DirectoryNotFoundException("Could not find repository root.");
        }
    }
}
