using System;

namespace NeonHarbor.UI.Minigames
{
    public sealed class TimingMinigameBand
    {
        public TimingMinigameBand(float center01, float size01)
        {
            if (center01 < 0.0f || center01 > 1.0f)
            {
                throw new ArgumentOutOfRangeException(nameof(center01), "Center must be 0..1.");
            }

            if (size01 < 0.0f || size01 > 1.0f)
            {
                throw new ArgumentOutOfRangeException(nameof(size01), "Size must be 0..1.");
            }

            Center01 = center01;
            Size01 = size01;
            float half = size01 * 0.5f;
            Start01 = Math.Clamp(center01 - half, 0.0f, 1.0f);
            End01 = Math.Clamp(center01 + half, 0.0f, 1.0f);
        }

        public float Center01 { get; }

        public float Size01 { get; }

        public float Start01 { get; }

        public float End01 { get; }

        public bool Contains(float tapPosition01)
        {
            if (tapPosition01 < 0.0f || tapPosition01 > 1.0f)
            {
                return false;
            }

            return tapPosition01 >= Start01 && tapPosition01 <= End01;
        }
    }

    public sealed class PickpocketTimingMinigame
    {
        public PickpocketTimingMinigame(float greenZoneCenter01, float greenZoneSize01)
        {
            GreenZone = new TimingMinigameBand(greenZoneCenter01, greenZoneSize01);
        }

        public TimingMinigameBand GreenZone { get; }

        public bool EvaluateTap(float tapPosition01)
        {
            return GreenZone.Contains(tapPosition01);
        }
    }
}
