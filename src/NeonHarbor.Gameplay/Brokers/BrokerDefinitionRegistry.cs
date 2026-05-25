using System;
using System.Text.Json;
using NeonHarbor.Core.Data;
using NeonHarbor.Core.Registry;

namespace NeonHarbor.Gameplay.Brokers
{
    public static class BrokerDefinitionRegistry
    {
        public static BrokerDefinition FromRecord(RegistryRecord record)
        {
            if (record == null)
            {
                throw new ArgumentNullException(nameof(record));
            }

            return new BrokerDefinition(
                record.Id,
                record.DisplayName,
                GetRequiredString(record, "districtId"),
                GetRequiredInt(record, "hireCost"),
                GetRequiredDecimal(record, "revenueCut", "revenueCutRate"),
                GetRequiredInt(record, "inventorySlots"),
                GetRequiredInt(record, "customerCap"));
        }

        public static BrokerDefinition FromContentDef(BrokerDef broker)
        {
            if (broker == null)
            {
                throw new ArgumentNullException(nameof(broker));
            }

            return new BrokerDefinition(
                broker.Id,
                broker.DisplayName,
                broker.DistrictId,
                broker.HireCost,
                (decimal)broker.RevenueCut,
                broker.InventorySlots,
                broker.CustomerCap);
        }

        private static string GetRequiredString(RegistryRecord record, string fieldName)
        {
            JsonElement element = GetRequiredElement(record, fieldName);
            if (element.ValueKind != JsonValueKind.String)
            {
                throw new InvalidOperationException($"Broker '{record.Id}' field '{fieldName}' must be a string.");
            }

            return element.GetString() ?? string.Empty;
        }

        private static int GetRequiredInt(RegistryRecord record, string fieldName)
        {
            JsonElement element = GetRequiredElement(record, fieldName);
            if (element.ValueKind != JsonValueKind.Number || !element.TryGetInt32(out int value))
            {
                throw new InvalidOperationException($"Broker '{record.Id}' field '{fieldName}' must be an integer.");
            }

            return value;
        }

        private static decimal GetRequiredDecimal(RegistryRecord record, string fieldName, string? fallbackFieldName = null)
        {
            JsonElement element = fallbackFieldName == null
                ? GetRequiredElement(record, fieldName)
                : GetRequiredElement(record, fieldName, fallbackFieldName);
            if (element.ValueKind != JsonValueKind.Number || !element.TryGetDecimal(out decimal value))
            {
                throw new InvalidOperationException($"Broker '{record.Id}' field '{fieldName}' must be a number.");
            }

            return value;
        }

        private static JsonElement GetRequiredElement(RegistryRecord record, string fieldName)
        {
            if (!record.Extra.TryGetValue(fieldName, out JsonElement element))
            {
                throw new InvalidOperationException($"Broker '{record.Id}' is missing required field '{fieldName}'.");
            }

            return element;
        }

        private static JsonElement GetRequiredElement(RegistryRecord record, string fieldName, string fallbackFieldName)
        {
            if (record.Extra.TryGetValue(fieldName, out JsonElement element) ||
                record.Extra.TryGetValue(fallbackFieldName, out element))
            {
                return element;
            }

            throw new InvalidOperationException($"Broker '{record.Id}' is missing required field '{fieldName}'.");
        }
    }
}
