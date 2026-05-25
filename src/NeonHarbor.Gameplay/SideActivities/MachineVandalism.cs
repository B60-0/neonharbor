using System;
using NeonHarbor.Gameplay.Shared;

namespace NeonHarbor.Gameplay.SideActivities
{
    public enum VandalizableMachineKind
    {
        Atm = 0,
        Vending = 1
    }

    public sealed class VandalizableMachineDefinition
    {
        public const int DefaultDisableMinutes = 24 * 60;

        public VandalizableMachineDefinition(
            string id,
            string displayName,
            string districtId,
            VandalizableMachineKind kind,
            float policeRiskChance,
            int disableMinutes = DefaultDisableMinutes)
        {
            Id = StableId.Require(id, nameof(id));
            DisplayName = RequireText(displayName, nameof(displayName));
            DistrictId = StableId.Require(districtId, nameof(districtId));

            if (policeRiskChance < 0.0f || policeRiskChance > 1.0f)
            {
                throw new ArgumentOutOfRangeException(nameof(policeRiskChance), "Police risk chance must be 0..1.");
            }

            if (disableMinutes <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(disableMinutes), "Disable duration must be positive.");
            }

            Kind = kind;
            PoliceRiskChance = policeRiskChance;
            DisableMinutes = disableMinutes;
        }

        public string Id { get; }

        public string DisplayName { get; }

        public string DistrictId { get; }

        public VandalizableMachineKind Kind { get; }

        public float PoliceRiskChance { get; }

        public int DisableMinutes { get; }

        private static string RequireText(string value, string parameterName)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Display text is required.", parameterName);
            }

            return value;
        }
    }

    public sealed class VandalizableMachineState
    {
        public const int CurrentSchemaVersion = 1;

        public VandalizableMachineState(string machineId)
        {
            SchemaVersion = CurrentSchemaVersion;
            MachineId = StableId.Require(machineId, nameof(machineId));
        }

        public int SchemaVersion { get; private set; }

        public string MachineId { get; }

        public long DisabledUntilMinute { get; private set; } = -1;

        public long LastVandalizedMinute { get; private set; } = -1;

        public bool IsDisabled(long currentMinute)
        {
            if (currentMinute < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(currentMinute), "Current time must not be negative.");
            }

            return DisabledUntilMinute > currentMinute;
        }

        public void DisableUntil(long currentMinute, long disabledUntilMinute)
        {
            if (currentMinute < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(currentMinute), "Current time must not be negative.");
            }

            if (disabledUntilMinute <= currentMinute)
            {
                throw new ArgumentOutOfRangeException(nameof(disabledUntilMinute), "Disabled-until time must be in the future.");
            }

            LastVandalizedMinute = currentMinute;
            DisabledUntilMinute = disabledUntilMinute;
        }
    }

    public sealed class VandalismResult
    {
        private VandalismResult(bool success, string error, long disabledUntilMinute, bool policeRiskCreated, float policeRiskChance)
        {
            Success = success;
            Error = error;
            DisabledUntilMinute = disabledUntilMinute;
            PoliceRiskCreated = policeRiskCreated;
            PoliceRiskChance = policeRiskChance;
        }

        public bool Success { get; }

        public string Error { get; }

        public long DisabledUntilMinute { get; }

        public bool PoliceRiskCreated { get; }

        public float PoliceRiskChance { get; }

        public static VandalismResult Ok(long disabledUntilMinute, bool policeRiskCreated, float policeRiskChance)
        {
            return new VandalismResult(true, string.Empty, disabledUntilMinute, policeRiskCreated, policeRiskChance);
        }

        public static VandalismResult Fail(string error)
        {
            if (string.IsNullOrWhiteSpace(error))
            {
                throw new ArgumentException("Failure results require an error.", nameof(error));
            }

            return new VandalismResult(false, error, -1, false, 0.0f);
        }
    }

    public sealed class MachineVandalismService
    {
        public VandalismResult Vandalize(
            VandalizableMachineDefinition definition,
            VandalizableMachineState state,
            long currentMinute,
            float policeRiskRoll01)
        {
            Validate(definition, state);

            if (currentMinute < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(currentMinute), "Current time must not be negative.");
            }

            if (policeRiskRoll01 < 0.0f || policeRiskRoll01 > 1.0f)
            {
                return VandalismResult.Fail("vandalism_police_roll_out_of_range");
            }

            if (state.IsDisabled(currentMinute))
            {
                return VandalismResult.Fail("machine_already_disabled");
            }

            long disabledUntil = currentMinute + definition.DisableMinutes;
            state.DisableUntil(currentMinute, disabledUntil);
            bool policeRiskCreated = policeRiskRoll01 < definition.PoliceRiskChance;
            return VandalismResult.Ok(disabledUntil, policeRiskCreated, definition.PoliceRiskChance);
        }

        private static void Validate(VandalizableMachineDefinition definition, VandalizableMachineState state)
        {
            if (definition == null)
            {
                throw new ArgumentNullException(nameof(definition));
            }

            if (state == null)
            {
                throw new ArgumentNullException(nameof(state));
            }

            if (!string.Equals(definition.Id, state.MachineId, StringComparison.Ordinal))
            {
                throw new InvalidOperationException("Vandalizable machine definition/state ID mismatch.");
            }
        }
    }
}
