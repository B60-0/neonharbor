using System;
using System.Text.Json;
using NeonHarbor.Core.Data;
using NeonHarbor.Core.Registry;
using NeonHarbor.Gameplay.Economy;

namespace NeonHarbor.Gameplay.Businesses
{
    public sealed class BusinessDefinition : INetWorthValueSource
    {
        public const int DefaultProcessingMinutes = 24 * 60;

        public BusinessDefinition(
            string id,
            string displayName,
            string districtId,
            int purchasePrice,
            int buildableSize,
            int maxLaunderingAmount,
            int processingMinutes,
            int employeeCapacity = 0)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                throw new ArgumentException("Business ID is required.", "id");
            }

            if (string.IsNullOrWhiteSpace(displayName))
            {
                throw new ArgumentException("Display name is required.", "displayName");
            }

            if (string.IsNullOrWhiteSpace(districtId))
            {
                throw new ArgumentException("District ID is required.", "districtId");
            }

            if (purchasePrice < 0)
            {
                throw new ArgumentOutOfRangeException("purchasePrice", "Purchase price must not be negative.");
            }

            if (buildableSize < 0)
            {
                throw new ArgumentOutOfRangeException("buildableSize", "Buildable size must not be negative.");
            }

            if (maxLaunderingAmount <= 0)
            {
                throw new ArgumentOutOfRangeException("maxLaunderingAmount", "Max laundering amount must be positive.");
            }

            if (processingMinutes <= 0)
            {
                throw new ArgumentOutOfRangeException("processingMinutes", "Processing time must be positive.");
            }

            if (employeeCapacity < 0)
            {
                throw new ArgumentOutOfRangeException("employeeCapacity", "Employee capacity must not be negative.");
            }

            Id = id;
            DisplayName = displayName;
            DistrictId = districtId;
            PurchasePrice = purchasePrice;
            BuildableSize = buildableSize;
            MaxLaunderingAmount = maxLaunderingAmount;
            ProcessingMinutes = processingMinutes;
            EmployeeCapacity = employeeCapacity;
        }

        public string Id { get; private set; }

        public string DisplayName { get; private set; }

        public string DistrictId { get; private set; }

        public int PurchasePrice { get; private set; }

        public int BuildableSize { get; private set; }

        public int MaxLaunderingAmount { get; private set; }

        public int ProcessingMinutes { get; private set; }

        public int EmployeeCapacity { get; private set; }

        public bool HasBuildableStorageArea
        {
            get { return BuildableSize > 0; }
        }

        public string SourceId
        {
            get { return Id; }
        }

        public int GetNetWorthValue()
        {
            return PurchasePrice;
        }

        public static BusinessDefinition FromRegistryRecord(RegistryRecord record)
        {
            if (record == null)
            {
                throw new ArgumentNullException("record");
            }

            return new BusinessDefinition(
                record.Id,
                record.DisplayName,
                ReadRequiredString(record, "districtId"),
                ReadRequiredInt(record, "price"),
                ReadBuildableSize(record),
                ReadRequiredInt(record, "maxLaunderingAmount"),
                ReadOptionalInt(record, "processingMinutes", DefaultProcessingMinutes),
                ReadOptionalInt(record, "employeeCapacity", ReadOptionalInt(record, "employeeCap", 0)));
        }

        public static BusinessDefinition FromContentDef(BusinessDef definition)
        {
            if (definition == null)
            {
                throw new ArgumentNullException("definition");
            }

            if (definition.BuildableWidth < 0 || definition.BuildableDepth < 0)
            {
                throw new ArgumentOutOfRangeException("definition", "Business buildable dimensions must not be negative.");
            }

            int buildableSize = checked(definition.BuildableWidth * definition.BuildableDepth);
            int processingMinutes = definition.ProcessingMinutes > 0
                ? definition.ProcessingMinutes
                : DefaultProcessingMinutes;

            return new BusinessDefinition(
                definition.Id,
                definition.DisplayName,
                definition.DistrictId,
                definition.Price,
                buildableSize,
                definition.MaxLaunderingAmount,
                processingMinutes,
                Math.Max(definition.EmployeeCap, definition.EmployeeCapacity));
        }

        private static string ReadRequiredString(RegistryRecord record, string key)
        {
            if (record.Extra.TryGetValue(key, out JsonElement element) &&
                element.ValueKind == JsonValueKind.String)
            {
                string? value = element.GetString();
                if (!string.IsNullOrWhiteSpace(value))
                {
                    return value;
                }
            }

            throw new InvalidOperationException("Business definition '" + record.Id + "' is missing required string '" + key + "'.");
        }

        private static int ReadRequiredInt(RegistryRecord record, string key)
        {
            if (record.Extra.TryGetValue(key, out JsonElement element) &&
                element.ValueKind == JsonValueKind.Number &&
                element.TryGetInt32(out int value))
            {
                return value;
            }

            throw new InvalidOperationException("Business definition '" + record.Id + "' is missing required integer '" + key + "'.");
        }

        private static int ReadBuildableSize(RegistryRecord record)
        {
            if (record.Extra.ContainsKey("buildableSize"))
            {
                return ReadRequiredInt(record, "buildableSize");
            }

            int width = ReadOptionalInt(record, "buildableWidth", -1);
            int depth = ReadOptionalInt(record, "buildableDepth", -1);
            if (width >= 0 && depth >= 0)
            {
                return checked(width * depth);
            }

            throw new InvalidOperationException("Business definition '" + record.Id + "' is missing buildable size.");
        }

        private static int ReadOptionalInt(RegistryRecord record, string key, int fallback)
        {
            if (!record.Extra.TryGetValue(key, out JsonElement element))
            {
                return fallback;
            }

            if (element.ValueKind == JsonValueKind.Number && element.TryGetInt32(out int value))
            {
                return value;
            }

            throw new InvalidOperationException("Business definition '" + record.Id + "' has invalid integer '" + key + "'.");
        }
    }
}
