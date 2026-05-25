using System;
using System.Collections.Generic;

namespace NeonHarbor.Gameplay.Products
{
    public enum QualityTier
    {
        Trash = 0,
        Poor = 1,
        Standard = 2,
        Premium = 3,
        Pristine = 4
    }

    public static class QualityTierExtensions
    {
        private static readonly Dictionary<string, QualityTier> StableIds =
            new Dictionary<string, QualityTier>(StringComparer.OrdinalIgnoreCase)
            {
                { "trash", QualityTier.Trash },
                { "poor", QualityTier.Poor },
                { "standard", QualityTier.Standard },
                { "premium", QualityTier.Premium },
                { "pristine", QualityTier.Pristine }
            };

        public static string ToStableId(this QualityTier tier)
        {
            switch (tier)
            {
                case QualityTier.Trash:
                    return "trash";
                case QualityTier.Poor:
                    return "poor";
                case QualityTier.Standard:
                    return "standard";
                case QualityTier.Premium:
                    return "premium";
                case QualityTier.Pristine:
                    return "pristine";
                default:
                    throw new ArgumentOutOfRangeException("tier", tier, "Unknown quality tier.");
            }
        }

        public static double ToScore(this QualityTier tier)
        {
            switch (tier)
            {
                case QualityTier.Trash:
                    return 0.0d;
                case QualityTier.Poor:
                    return 0.25d;
                case QualityTier.Standard:
                    return 0.50d;
                case QualityTier.Premium:
                    return 0.75d;
                case QualityTier.Pristine:
                    return 1.0d;
                default:
                    throw new ArgumentOutOfRangeException("tier", tier, "Unknown quality tier.");
            }
        }

        public static bool TryParseStableId(string stableId, out QualityTier tier)
        {
            if (stableId == null)
            {
                tier = QualityTier.Standard;
                return false;
            }

            return StableIds.TryGetValue(stableId.Trim(), out tier);
        }

        public static QualityTier ParseStableId(string stableId)
        {
            QualityTier tier;
            if (!TryParseStableId(stableId, out tier))
            {
                throw new ArgumentException("Unknown quality tier '" + stableId + "'.", "stableId");
            }

            return tier;
        }
    }
}
