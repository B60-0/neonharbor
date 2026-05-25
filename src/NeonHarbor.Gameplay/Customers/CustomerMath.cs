using System;

namespace NeonHarbor.Gameplay.Customers
{
    public static class CustomerMath
    {
        public static double Clamp01(double value)
        {
            if (value < 0.0)
            {
                return 0.0;
            }

            if (value > 1.0)
            {
                return 1.0;
            }

            return value;
        }

        public static int ClampInt(int value, int minimum, int maximum)
        {
            if (minimum > maximum)
            {
                throw new ArgumentException("Minimum must be less than or equal to maximum.", nameof(minimum));
            }

            if (value < minimum)
            {
                return minimum;
            }

            if (value > maximum)
            {
                return maximum;
            }

            return value;
        }
    }
}
