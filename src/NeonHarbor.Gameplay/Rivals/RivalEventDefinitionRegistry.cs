using System;
using System.Text.Json;
using NeonHarbor.Core.Registry;

namespace NeonHarbor.Gameplay.Rivals
{
    public static class RivalEventDefinitionRegistry
    {
        public static RivalEventDefinition FromRecord(RegistryRecord record)
        {
            if (record == null)
            {
                throw new ArgumentNullException("record");
            }

            return new RivalEventDefinition(
                record.Id,
                record.DisplayName,
                GetOptionalEnum(record, "eventKind", InferKind(record.Id)),
                GetOptionalString(record, "districtId"),
                GetOptionalEnum(record, "minRivalState", RivalState.Watching),
                GetOptionalInt(record, "minInfluence", 1),
                GetOptionalInt(record, "weight", 1),
                record.Summary ?? string.Empty);
        }

        private static RivalEventKind InferKind(string eventId)
        {
            if (eventId.Contains("dealer_competition", StringComparison.Ordinal))
            {
                return RivalEventKind.RivalDealerCompetition;
            }

            if (eventId.Contains("goon_ambush", StringComparison.Ordinal))
            {
                return RivalEventKind.GoonAmbush;
            }

            if (eventId.Contains("broker_attack", StringComparison.Ordinal))
            {
                return RivalEventKind.BrokerAttack;
            }

            if (eventId.Contains("stolen_dead_drop", StringComparison.Ordinal))
            {
                return RivalEventKind.StolenDeadDrop;
            }

            if (eventId.Contains("truce_tribute_offer", StringComparison.Ordinal))
            {
                return RivalEventKind.TruceTributeOffer;
            }

            if (eventId.Contains("tribute_deadline_missed", StringComparison.Ordinal))
            {
                return RivalEventKind.TributeDeadlineMissed;
            }

            return RivalEventKind.InfluenceChanged;
        }

        private static string? GetOptionalString(RegistryRecord record, string fieldName)
        {
            if (!record.Extra.TryGetValue(fieldName, out JsonElement element) || element.ValueKind == JsonValueKind.Null)
            {
                return null;
            }

            if (element.ValueKind != JsonValueKind.String)
            {
                throw new InvalidOperationException($"Rival event '{record.Id}' field '{fieldName}' must be a string.");
            }

            return element.GetString();
        }

        private static int GetOptionalInt(RegistryRecord record, string fieldName, int defaultValue)
        {
            if (!record.Extra.TryGetValue(fieldName, out JsonElement element))
            {
                return defaultValue;
            }

            if (element.ValueKind != JsonValueKind.Number || !element.TryGetInt32(out int value))
            {
                throw new InvalidOperationException($"Rival event '{record.Id}' field '{fieldName}' must be an integer.");
            }

            return value;
        }

        private static TEnum GetOptionalEnum<TEnum>(RegistryRecord record, string fieldName, TEnum defaultValue)
            where TEnum : struct
        {
            string? value = GetOptionalString(record, fieldName);
            if (value == null)
            {
                return defaultValue;
            }

            if (!Enum.TryParse(value, true, out TEnum parsed))
            {
                throw new InvalidOperationException($"Rival event '{record.Id}' field '{fieldName}' has unknown value '{value}'.");
            }

            return parsed;
        }
    }
}
