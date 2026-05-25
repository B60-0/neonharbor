using System;

namespace NeonHarbor.Gameplay.Packaging
{
    public sealed class PackageDefinition
    {
        public PackageDefinition(string id, string displayName, int unitsContained, string unlockRankId, int stackLimit)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                throw new ArgumentException("Package id is required.", "id");
            }

            if (string.IsNullOrWhiteSpace(displayName))
            {
                throw new ArgumentException("Package display name is required.", "displayName");
            }

            if (unitsContained <= 0)
            {
                throw new ArgumentOutOfRangeException("unitsContained", "Package units must be positive.");
            }

            if (stackLimit <= 0)
            {
                throw new ArgumentOutOfRangeException("stackLimit", "Package stack limit must be positive.");
            }

            Id = id;
            DisplayName = displayName;
            UnitsContained = unitsContained;
            UnlockRankId = unlockRankId ?? string.Empty;
            StackLimit = stackLimit;
        }

        public string Id { get; private set; }
        public string DisplayName { get; private set; }
        public int UnitsContained { get; private set; }
        public string UnlockRankId { get; private set; }
        public int StackLimit { get; private set; }
    }
}
