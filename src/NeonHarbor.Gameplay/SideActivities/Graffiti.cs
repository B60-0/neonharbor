using System;
using NeonHarbor.Gameplay.Rivals;
using NeonHarbor.Gameplay.Shared;

namespace NeonHarbor.Gameplay.SideActivities
{
    public sealed class GraffitiSpotDefinition
    {
        public GraffitiSpotDefinition(string id, string displayName, string districtId, int rivalInfluenceReduction, int xpReward)
        {
            Id = StableId.Require(id, nameof(id));
            DisplayName = RequireText(displayName, nameof(displayName));
            DistrictId = StableId.Require(districtId, nameof(districtId));

            if (rivalInfluenceReduction <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(rivalInfluenceReduction), "Rival influence reduction must be positive.");
            }

            if (xpReward < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(xpReward), "XP reward must not be negative.");
            }

            RivalInfluenceReduction = rivalInfluenceReduction;
            XpReward = xpReward;
        }

        public string Id { get; }

        public string DisplayName { get; }

        public string DistrictId { get; }

        public int RivalInfluenceReduction { get; }

        public int XpReward { get; }

        private static string RequireText(string value, string parameterName)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Display text is required.", parameterName);
            }

            return value;
        }
    }

    public sealed class DistrictTerritoryState
    {
        public const int CurrentSchemaVersion = 1;

        public DistrictTerritoryState(string districtId, int rivalInfluence)
        {
            SchemaVersion = CurrentSchemaVersion;
            DistrictId = StableId.Require(districtId, nameof(districtId));

            if (rivalInfluence < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(rivalInfluence), "Rival influence must not be negative.");
            }

            RivalInfluence = rivalInfluence;
        }

        public int SchemaVersion { get; private set; }

        public string DistrictId { get; }

        public int RivalInfluence { get; private set; }

        public int GraffitiXpEarned { get; private set; }

        public int ReduceRivalInfluence(int amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), "Influence amount must be positive.");
            }

            int previous = RivalInfluence;
            RivalInfluence = Math.Max(0, RivalInfluence - amount);
            return previous - RivalInfluence;
        }

        public void AddGraffitiXp(int amount)
        {
            if (amount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), "XP amount must not be negative.");
            }

            GraffitiXpEarned = CheckedAdd(GraffitiXpEarned, amount);
        }

        private static int CheckedAdd(int current, int amount)
        {
            long total = (long)current + amount;
            if (total > int.MaxValue)
            {
                throw new OverflowException("Graffiti XP exceeds Int32.MaxValue.");
            }

            return (int)total;
        }
    }

    public sealed class GraffitiActionResult
    {
        private GraffitiActionResult(bool success, string error, int rivalInfluenceReduced, int xpAwarded)
        {
            Success = success;
            Error = error;
            RivalInfluenceReduced = rivalInfluenceReduced;
            XpAwarded = xpAwarded;
        }

        public bool Success { get; }

        public string Error { get; }

        public int RivalInfluenceReduced { get; }

        public int XpAwarded { get; }

        public static GraffitiActionResult Ok(int rivalInfluenceReduced, int xpAwarded)
        {
            return new GraffitiActionResult(true, string.Empty, rivalInfluenceReduced, xpAwarded);
        }

        public static GraffitiActionResult Fail(string error)
        {
            if (string.IsNullOrWhiteSpace(error))
            {
                throw new ArgumentException("Failure results require an error.", nameof(error));
            }

            return new GraffitiActionResult(false, error, 0, 0);
        }
    }

    public sealed class GraffitiService
    {
        public GraffitiActionResult Tag(GraffitiSpotDefinition spot, RivalFactionService rivals, int currentMinute)
        {
            if (spot == null)
            {
                throw new ArgumentNullException(nameof(spot));
            }

            if (rivals == null)
            {
                throw new ArgumentNullException(nameof(rivals));
            }

            int previousInfluence = rivals.GetInfluence(spot.DistrictId);
            RivalActionResult influenceResult = rivals.ReduceInfluence(
                spot.DistrictId,
                spot.RivalInfluenceReduction,
                RivalInfluenceChangeReason.Graffiti,
                currentMinute);

            if (!influenceResult.Success)
            {
                return GraffitiActionResult.Fail(influenceResult.Error);
            }

            int influenceReduced = previousInfluence - rivals.GetInfluence(spot.DistrictId);
            return GraffitiActionResult.Ok(influenceReduced, spot.XpReward);
        }

        public GraffitiActionResult Tag(GraffitiSpotDefinition spot, DistrictTerritoryState territory)
        {
            if (spot == null)
            {
                throw new ArgumentNullException(nameof(spot));
            }

            if (territory == null)
            {
                throw new ArgumentNullException(nameof(territory));
            }

            if (!string.Equals(spot.DistrictId, territory.DistrictId, StringComparison.Ordinal))
            {
                return GraffitiActionResult.Fail("graffiti_district_mismatch");
            }

            int influenceReduced = territory.ReduceRivalInfluence(spot.RivalInfluenceReduction);
            territory.AddGraffitiXp(spot.XpReward);
            return GraffitiActionResult.Ok(influenceReduced, spot.XpReward);
        }
    }
}
