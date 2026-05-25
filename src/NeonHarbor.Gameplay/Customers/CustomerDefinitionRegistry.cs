using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.Json;
using NeonHarbor.Core.Data;
using NeonHarbor.Core.Registry;

namespace NeonHarbor.Gameplay.Customers
{
    public static class CustomerDefinitionRegistry
    {
        public static CustomerDefinition FromContentDef(CustomerDef content)
        {
            if (content == null)
            {
                throw new ArgumentNullException(nameof(content));
            }

            string standard = string.IsNullOrWhiteSpace(content.Standard) ? content.MinQuality : content.Standard;
            IReadOnlyList<string> favoriteEffects = content.FavoriteEffects.Count > 0
                ? content.FavoriteEffects
                : content.FavoriteEffectIds;
            IReadOnlyDictionary<string, double> productAffinities = content.ProductAffinities.Count > 0
                ? content.ProductAffinities
                : BuildAffinities(content.ProductAffinityIds);
            int orderTime = string.IsNullOrWhiteSpace(content.OrderTime)
                ? 19 * 60
                : ParseTimeMinute(content.OrderTime, content.Id);
            GameWeekDay preferredDay = string.IsNullOrWhiteSpace(content.PreferredDay)
                ? GameWeekDay.Any
                : ParsePreferredDay(content.PreferredDay, content.Id);
            double callPoliceChance = content.CallPoliceChance > 0.0
                ? content.CallPoliceChance
                : content.PoliceCallChance;

            return new CustomerDefinition(
                content.Id,
                content.DisplayName,
                content.DistrictId,
                ParseStandard(string.IsNullOrWhiteSpace(standard) ? "Low" : standard, content.Id),
                favoriteEffects,
                productAffinities,
                content.BaseBudget,
                content.MinOrdersPerWeek,
                content.MaxOrdersPerWeek,
                orderTime,
                preferredDay,
                callPoliceChance,
                content.Relationship,
                content.Dependence);
        }

        public static CustomerDefinition FromRecord(RegistryRecord record)
        {
            if (record == null)
            {
                throw new ArgumentNullException(nameof(record));
            }

            return new CustomerDefinition(
                record.Id,
                record.DisplayName,
                GetRequiredString(record, "districtId"),
                ParseStandard(GetRequiredString(record, "standard"), record.Id),
                GetStringArray(record, "favoriteEffects"),
                GetProductAffinities(record),
                GetRequiredInt(record, "baseBudget"),
                GetRequiredDouble(record, "minOrdersPerWeek"),
                GetRequiredDouble(record, "maxOrdersPerWeek"),
                ParseTimeMinute(GetRequiredString(record, "orderTime"), record.Id),
                ParsePreferredDay(GetRequiredString(record, "preferredDay"), record.Id),
                GetRequiredDouble(record, "callPoliceChance"),
                GetRequiredDouble(record, "relationship"),
                GetRequiredDouble(record, "dependence"));
        }

        private static CustomerStandard ParseStandard(string value, string customerId)
        {
            string normalized = value.Replace(" ", string.Empty).Replace("_", string.Empty);
            switch (normalized.ToLowerInvariant())
            {
                case "trash":
                case "poor":
                    return CustomerStandard.Low;
                case "standard":
                    return CustomerStandard.Medium;
                case "premium":
                    return CustomerStandard.High;
                case "pristine":
                    return CustomerStandard.VeryHigh;
            }

            CustomerStandard standard;
            if (Enum.TryParse(normalized, true, out standard))
            {
                return standard;
            }

            throw new InvalidOperationException($"Customer '{customerId}' standard '{value}' is not supported.");
        }

        private static GameWeekDay ParsePreferredDay(string value, string customerId)
        {
            GameWeekDay day;
            if (Enum.TryParse(value, true, out day))
            {
                return day;
            }

            throw new InvalidOperationException($"Customer '{customerId}' preferred day '{value}' is not supported.");
        }

        private static int ParseTimeMinute(string value, string customerId)
        {
            string[] parts = value.Split(':');
            if (parts.Length != 2 ||
                !int.TryParse(parts[0], NumberStyles.None, CultureInfo.InvariantCulture, out int hour) ||
                !int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out int minute) ||
                hour < 0 ||
                hour > 23 ||
                minute < 0 ||
                minute > 59)
            {
                throw new InvalidOperationException($"Customer '{customerId}' orderTime must use HH:mm.");
            }

            return hour * 60 + minute;
        }

        private static IReadOnlyDictionary<string, double> BuildAffinities(IEnumerable<string> productAffinityIds)
        {
            var affinities = new Dictionary<string, double>();
            foreach (string productAffinityId in productAffinityIds)
            {
                affinities[productAffinityId] = 1.0;
            }

            return affinities;
        }

        private static IReadOnlyList<string> GetStringArray(RegistryRecord record, string fieldName)
        {
            JsonElement element = GetRequiredElement(record, fieldName);
            if (element.ValueKind != JsonValueKind.Array)
            {
                throw new InvalidOperationException($"Customer '{record.Id}' field '{fieldName}' must be an array.");
            }

            var values = new List<string>();
            foreach (JsonElement item in element.EnumerateArray())
            {
                if (item.ValueKind != JsonValueKind.String)
                {
                    throw new InvalidOperationException($"Customer '{record.Id}' field '{fieldName}' must contain only strings.");
                }

                values.Add(item.GetString() ?? string.Empty);
            }

            return values;
        }

        private static IReadOnlyDictionary<string, double> GetProductAffinities(RegistryRecord record)
        {
            JsonElement element = GetRequiredElement(record, "productAffinities");
            if (element.ValueKind != JsonValueKind.Object)
            {
                throw new InvalidOperationException($"Customer '{record.Id}' field 'productAffinities' must be an object.");
            }

            var affinities = new Dictionary<string, double>();
            foreach (JsonProperty property in element.EnumerateObject())
            {
                if (property.Value.ValueKind != JsonValueKind.Number || !property.Value.TryGetDouble(out double value))
                {
                    throw new InvalidOperationException($"Customer '{record.Id}' product affinity '{property.Name}' must be numeric.");
                }

                affinities[property.Name] = value;
            }

            return affinities;
        }

        private static string GetRequiredString(RegistryRecord record, string fieldName)
        {
            JsonElement element = GetRequiredElement(record, fieldName);
            if (element.ValueKind != JsonValueKind.String)
            {
                throw new InvalidOperationException($"Customer '{record.Id}' field '{fieldName}' must be a string.");
            }

            return element.GetString() ?? string.Empty;
        }

        private static int GetRequiredInt(RegistryRecord record, string fieldName)
        {
            JsonElement element = GetRequiredElement(record, fieldName);
            if (element.ValueKind != JsonValueKind.Number || !element.TryGetInt32(out int value))
            {
                throw new InvalidOperationException($"Customer '{record.Id}' field '{fieldName}' must be an integer.");
            }

            return value;
        }

        private static double GetRequiredDouble(RegistryRecord record, string fieldName)
        {
            JsonElement element = GetRequiredElement(record, fieldName);
            if (element.ValueKind != JsonValueKind.Number || !element.TryGetDouble(out double value))
            {
                throw new InvalidOperationException($"Customer '{record.Id}' field '{fieldName}' must be a number.");
            }

            return value;
        }

        private static JsonElement GetRequiredElement(RegistryRecord record, string fieldName)
        {
            if (!record.Extra.TryGetValue(fieldName, out JsonElement element))
            {
                throw new InvalidOperationException($"Customer '{record.Id}' is missing required field '{fieldName}'.");
            }

            return element;
        }
    }
}
