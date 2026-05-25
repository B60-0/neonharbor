using System;
using System.Collections.Generic;
using NeonHarbor.Gameplay.Shared;

namespace NeonHarbor.Gameplay.Customers
{
    public sealed class CustomerDefinition
    {
        public CustomerDefinition(
            string id,
            string displayName,
            string districtId,
            CustomerStandard standard,
            IEnumerable<string> favoriteEffectIds,
            IReadOnlyDictionary<string, double> productAffinities,
            int baseBudget,
            double minOrdersPerWeek,
            double maxOrdersPerWeek,
            int orderTimeMinute,
            GameWeekDay preferredDay,
            double callPoliceChance,
            double relationship = 0.0,
            double dependence = 0.0)
        {
            if (string.IsNullOrWhiteSpace(displayName))
            {
                throw new ArgumentException("Customer display name is required.", nameof(displayName));
            }

            if (baseBudget < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(baseBudget));
            }

            if (minOrdersPerWeek < 0.0 || maxOrdersPerWeek < minOrdersPerWeek)
            {
                throw new ArgumentOutOfRangeException(nameof(maxOrdersPerWeek), "Order frequency must be non-negative and max must be greater than or equal to min.");
            }

            if (orderTimeMinute < 0 || orderTimeMinute >= CustomerDemandService.MinutesPerDay)
            {
                throw new ArgumentOutOfRangeException(nameof(orderTimeMinute));
            }

            Id = StableId.Require(id, nameof(id));
            DisplayName = displayName;
            DistrictId = StableId.Require(districtId, nameof(districtId));
            Standard = standard;
            FavoriteEffectIds = ValidateIds(favoriteEffectIds, nameof(favoriteEffectIds));
            ProductAffinities = ValidateAffinities(productAffinities);
            BaseBudget = baseBudget;
            MinOrdersPerWeek = minOrdersPerWeek;
            MaxOrdersPerWeek = maxOrdersPerWeek;
            OrderTimeMinute = orderTimeMinute;
            PreferredDay = preferredDay;
            CallPoliceChance = CustomerMath.Clamp01(callPoliceChance);
            Relationship = CustomerMath.Clamp01(relationship);
            Dependence = CustomerMath.Clamp01(dependence);
        }

        public string Id { get; }
        public string DisplayName { get; }
        public string DistrictId { get; }
        public CustomerStandard Standard { get; }
        public IReadOnlyList<string> FavoriteEffectIds { get; }
        public IReadOnlyDictionary<string, double> ProductAffinities { get; }
        public int BaseBudget { get; }
        public double MinOrdersPerWeek { get; }
        public double MaxOrdersPerWeek { get; }
        public int OrderTimeMinute { get; }
        public GameWeekDay PreferredDay { get; }
        public double CallPoliceChance { get; }
        public double Relationship { get; }
        public double Dependence { get; }

        public CustomerState CreateInitialState()
        {
            return new CustomerState(Id)
            {
                Relationship = Relationship,
                Dependence = Dependence
            };
        }

        private static IReadOnlyList<string> ValidateIds(IEnumerable<string> values, string parameterName)
        {
            if (values == null)
            {
                throw new ArgumentNullException(parameterName);
            }

            var ids = new List<string>();
            foreach (string value in values)
            {
                ids.Add(StableId.Require(value, parameterName));
            }

            return ids;
        }

        private static IReadOnlyDictionary<string, double> ValidateAffinities(IReadOnlyDictionary<string, double> affinities)
        {
            if (affinities == null)
            {
                throw new ArgumentNullException(nameof(affinities));
            }

            var validated = new Dictionary<string, double>();
            foreach (KeyValuePair<string, double> affinity in affinities)
            {
                string productId = StableId.Require(affinity.Key, nameof(affinities));
                validated[productId] = Math.Max(-1.0, Math.Min(1.0, affinity.Value));
            }

            return validated;
        }
    }
}
