using System;

namespace NeonHarbor.Gameplay.Products
{
    public static class QualityMapper
    {
        public static QualityTier FromScore(double score)
        {
            if (double.IsNaN(score) || double.IsInfinity(score))
            {
                throw new ArgumentException("Quality score must be a finite number.", "score");
            }

            var clamped = Math.Max(0.0d, Math.Min(1.0d, score));

            if (clamped < 0.125d)
            {
                return QualityTier.Trash;
            }

            if (clamped < 0.375d)
            {
                return QualityTier.Poor;
            }

            if (clamped < 0.625d)
            {
                return QualityTier.Standard;
            }

            if (clamped < 0.875d)
            {
                return QualityTier.Premium;
            }

            return QualityTier.Pristine;
        }

        public static QualityTier FromComponents(
            double baseQuality,
            double inputBonus,
            double stationBonus,
            double careBonus,
            double refinementBonus,
            double speedPenalty,
            double neglectPenalty)
        {
            return FromScore(
                baseQuality
                + inputBonus
                + stationBonus
                + careBonus
                + refinementBonus
                - speedPenalty
                - neglectPenalty);
        }
    }
}
