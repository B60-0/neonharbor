using System;

namespace NeonHarbor.Gameplay.Shared
{
    public static class StableId
    {
        public static string Require(string value, string parameterName)
        {
            if (!NeonHarbor.Core.Contracts.StableId.IsValid(value))
            {
                throw new ArgumentException("Stable ID is invalid.", parameterName);
            }

            return value;
        }
    }
}
