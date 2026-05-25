using System;
using NeonHarbor.Gameplay.Shared;

namespace NeonHarbor.Gameplay.SideActivities
{
    public enum PickpocketNpcReaction
    {
        None = 0,
        Notices = 1,
        CallsOut = 2
    }

    public sealed class PickpocketTargetItem
    {
        public PickpocketTargetItem(string itemId, string displayName, int value, float policeCallChanceOnFailure)
        {
            ItemId = StableId.Require(itemId, nameof(itemId));
            DisplayName = RequireText(displayName, nameof(displayName));

            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Item value must not be negative.");
            }

            if (policeCallChanceOnFailure < 0.0f || policeCallChanceOnFailure > 1.0f)
            {
                throw new ArgumentOutOfRangeException(nameof(policeCallChanceOnFailure), "Police call chance must be 0..1.");
            }

            Value = value;
            PoliceCallChanceOnFailure = policeCallChanceOnFailure;
        }

        public string ItemId { get; }

        public string DisplayName { get; }

        public int Value { get; }

        public float PoliceCallChanceOnFailure { get; }

        private static string RequireText(string value, string parameterName)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Display text is required.", parameterName);
            }

            return value;
        }
    }

    public sealed class PickpocketTimingConfig
    {
        public PickpocketTimingConfig(
            float baseGreenZoneSize,
            float itemValueDifficulty,
            float playerSkillBonus,
            float stealthBonus,
            float greenZoneCenter = 0.5f,
            float minimumGreenZoneSize = 0.05f,
            float maximumGreenZoneSize = 0.85f)
        {
            BaseGreenZoneSize = Require01(baseGreenZoneSize, nameof(baseGreenZoneSize));
            ItemValueDifficulty = Require01(itemValueDifficulty, nameof(itemValueDifficulty));
            PlayerSkillBonus = Require01(playerSkillBonus, nameof(playerSkillBonus));
            StealthBonus = Require01(stealthBonus, nameof(stealthBonus));
            GreenZoneCenter = Require01(greenZoneCenter, nameof(greenZoneCenter));
            MinimumGreenZoneSize = Require01(minimumGreenZoneSize, nameof(minimumGreenZoneSize));
            MaximumGreenZoneSize = Require01(maximumGreenZoneSize, nameof(maximumGreenZoneSize));

            if (MinimumGreenZoneSize > MaximumGreenZoneSize)
            {
                throw new ArgumentException("Minimum green-zone size cannot exceed maximum green-zone size.");
            }
        }

        public float BaseGreenZoneSize { get; }

        public float ItemValueDifficulty { get; }

        public float PlayerSkillBonus { get; }

        public float StealthBonus { get; }

        public float GreenZoneCenter { get; }

        public float MinimumGreenZoneSize { get; }

        public float MaximumGreenZoneSize { get; }

        public float CalculateGreenZoneSize()
        {
            float size = BaseGreenZoneSize - ItemValueDifficulty + PlayerSkillBonus + StealthBonus;
            return Math.Clamp(size, MinimumGreenZoneSize, MaximumGreenZoneSize);
        }

        public static PickpocketTimingConfig FromTargetValue(
            PickpocketTargetItem targetItem,
            float baseGreenZoneSize,
            float playerSkillBonus,
            float stealthBonus,
            int valueAtMaximumDifficulty,
            float maximumItemValueDifficulty,
            float greenZoneCenter = 0.5f,
            float minimumGreenZoneSize = 0.05f,
            float maximumGreenZoneSize = 0.85f)
        {
            if (targetItem == null)
            {
                throw new ArgumentNullException(nameof(targetItem));
            }

            if (valueAtMaximumDifficulty <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(valueAtMaximumDifficulty), "Value-at-maximum difficulty must be positive.");
            }

            maximumItemValueDifficulty = Require01(maximumItemValueDifficulty, nameof(maximumItemValueDifficulty));
            float value01 = Math.Clamp(targetItem.Value / (float)valueAtMaximumDifficulty, 0.0f, 1.0f);
            float itemValueDifficulty = value01 * maximumItemValueDifficulty;
            return new PickpocketTimingConfig(
                baseGreenZoneSize,
                itemValueDifficulty,
                playerSkillBonus,
                stealthBonus,
                greenZoneCenter,
                minimumGreenZoneSize,
                maximumGreenZoneSize);
        }

        private static float Require01(float value, string parameterName)
        {
            if (value < 0.0f || value > 1.0f)
            {
                throw new ArgumentOutOfRangeException(parameterName, "Value must be 0..1.");
            }

            return value;
        }
    }

    public sealed class PickpocketAttemptResult
    {
        private PickpocketAttemptResult(
            bool success,
            string error,
            float greenZoneSize,
            bool itemAwarded,
            PickpocketNpcReaction npcReaction,
            bool policeCalled,
            float policeRiskChance)
        {
            Success = success;
            Error = error;
            GreenZoneSize = greenZoneSize;
            ItemAwarded = itemAwarded;
            NpcReaction = npcReaction;
            PoliceCalled = policeCalled;
            PoliceRiskChance = policeRiskChance;
        }

        public bool Success { get; }

        public string Error { get; }

        public float GreenZoneSize { get; }

        public bool ItemAwarded { get; }

        public PickpocketNpcReaction NpcReaction { get; }

        public bool PoliceCalled { get; }

        public float PoliceRiskChance { get; }

        public static PickpocketAttemptResult Ok(float greenZoneSize)
        {
            return new PickpocketAttemptResult(true, string.Empty, greenZoneSize, true, PickpocketNpcReaction.None, false, 0.0f);
        }

        public static PickpocketAttemptResult FailedAttempt(float greenZoneSize, bool policeCalled, float policeRiskChance)
        {
            PickpocketNpcReaction reaction = policeCalled ? PickpocketNpcReaction.CallsOut : PickpocketNpcReaction.Notices;
            return new PickpocketAttemptResult(false, string.Empty, greenZoneSize, false, reaction, policeCalled, policeRiskChance);
        }

        public static PickpocketAttemptResult Invalid(string error)
        {
            if (string.IsNullOrWhiteSpace(error))
            {
                throw new ArgumentException("Failure results require an error.", nameof(error));
            }

            return new PickpocketAttemptResult(false, error, 0.0f, false, PickpocketNpcReaction.None, false, 0.0f);
        }
    }

    public sealed class PickpocketService
    {
        public PickpocketAttemptResult Attempt(
            PickpocketTargetItem targetItem,
            PickpocketTimingConfig timing,
            float tapPosition01,
            float policeCallRoll01)
        {
            if (targetItem == null)
            {
                throw new ArgumentNullException(nameof(targetItem));
            }

            if (timing == null)
            {
                throw new ArgumentNullException(nameof(timing));
            }

            if (tapPosition01 < 0.0f || tapPosition01 > 1.0f)
            {
                return PickpocketAttemptResult.Invalid("pickpocket_tap_out_of_range");
            }

            if (policeCallRoll01 < 0.0f || policeCallRoll01 > 1.0f)
            {
                return PickpocketAttemptResult.Invalid("pickpocket_police_roll_out_of_range");
            }

            float greenZoneSize = timing.CalculateGreenZoneSize();
            if (IsInsideGreenZone(tapPosition01, timing.GreenZoneCenter, greenZoneSize))
            {
                return PickpocketAttemptResult.Ok(greenZoneSize);
            }

            bool policeCalled = policeCallRoll01 < targetItem.PoliceCallChanceOnFailure;
            return PickpocketAttemptResult.FailedAttempt(greenZoneSize, policeCalled, targetItem.PoliceCallChanceOnFailure);
        }

        public static bool IsInsideGreenZone(float tapPosition01, float greenZoneCenter01, float greenZoneSize01)
        {
            float halfSize = greenZoneSize01 * 0.5f;
            float start = Math.Clamp(greenZoneCenter01 - halfSize, 0.0f, 1.0f);
            float end = Math.Clamp(greenZoneCenter01 + halfSize, 0.0f, 1.0f);
            return tapPosition01 >= start && tapPosition01 <= end;
        }
    }
}
