using System;
using System.Collections.Generic;

namespace NeonHarbor.Gameplay.Rivals
{
    public sealed class RivalDebugHooks
    {
        public IReadOnlyList<RivalDebugCommandDescriptor> Commands { get; } = new[]
        {
            new RivalDebugCommandDescriptor("nh_rival_state", "nh_rival_state <state>", "Set Blacklight Syndicate state."),
            new RivalDebugCommandDescriptor("nh_rival_influence", "nh_rival_influence <districtId> <value>", "Set rival influence in a district."),
            new RivalDebugCommandDescriptor("nh_rival_offer", "nh_rival_offer <districtId> <minute> [amount]", "Create a deterministic truce tribute offer."),
            new RivalDebugCommandDescriptor("nh_rival_event", "nh_rival_event <districtId> <minute> [brokerId] [deadDropId]", "Generate hostile rival event records.")
        };

        public RivalDebugResult Execute(RivalFactionService service, string commandLine)
        {
            if (service == null)
            {
                throw new ArgumentNullException("service");
            }

            string[] parts = Split(commandLine);
            if (parts.Length == 0)
            {
                return RivalDebugResult.Fail("Empty rival debug command.");
            }

            switch (parts[0])
            {
                case "nh_rival_state":
                    return ExecuteState(service, parts);
                case "nh_rival_influence":
                    return ExecuteInfluence(service, parts);
                case "nh_rival_offer":
                    return ExecuteOffer(service, parts);
                case "nh_rival_event":
                    return ExecuteEvent(service, parts);
                default:
                    return RivalDebugResult.Fail("Unknown rival debug command.");
            }
        }

        private static RivalDebugResult ExecuteState(RivalFactionService service, string[] parts)
        {
            if (parts.Length != 2 || !Enum.TryParse(parts[1], true, out RivalState state))
            {
                return RivalDebugResult.Fail("Usage: nh_rival_state <state>");
            }

            service.SetStateForDebug(state, 0);
            return RivalDebugResult.Ok("Rival state set to " + service.State + ".");
        }

        private static RivalDebugResult ExecuteInfluence(RivalFactionService service, string[] parts)
        {
            if (parts.Length != 3 || !int.TryParse(parts[2], out int influence))
            {
                return RivalDebugResult.Fail("Usage: nh_rival_influence <districtId> <value>");
            }

            RivalActionResult result = service.SetInfluenceForDebug(parts[1], influence);
            return result.Success
                ? RivalDebugResult.Ok("Rival influence for " + parts[1] + " is " + service.GetInfluence(parts[1]) + ".")
                : RivalDebugResult.Fail(result.Error);
        }

        private static RivalDebugResult ExecuteOffer(RivalFactionService service, string[] parts)
        {
            if (parts.Length < 3 || parts.Length > 4 || !int.TryParse(parts[2], out int minute))
            {
                return RivalDebugResult.Fail("Usage: nh_rival_offer <districtId> <minute> [amount]");
            }

            int? amount = null;
            if (parts.Length == 4)
            {
                if (!int.TryParse(parts[3], out int parsedAmount))
                {
                    return RivalDebugResult.Fail("Tribute amount must be a number.");
                }

                amount = parsedAmount;
            }

            RivalActionResult result = service.TryCreateTruceOffer(parts[1], minute, amount);
            return result.Success
                ? RivalDebugResult.Ok("Created rival tribute offer.")
                : RivalDebugResult.Fail(result.Error);
        }

        private static RivalDebugResult ExecuteEvent(RivalFactionService service, string[] parts)
        {
            if (parts.Length < 3 || parts.Length > 5 || !int.TryParse(parts[2], out int minute))
            {
                return RivalDebugResult.Fail("Usage: nh_rival_event <districtId> <minute> [brokerId] [deadDropId]");
            }

            string? brokerId = parts.Length >= 4 ? parts[3] : null;
            string? deadDropId = parts.Length >= 5 ? parts[4] : null;
            IReadOnlyList<RivalEventInstance> events = service.GenerateHostileEvents(new RivalEventGenerationRequest(parts[1], minute, 18, brokerId, deadDropId));
            return RivalDebugResult.Ok("Generated " + events.Count + " rival event record(s).");
        }

        private static string[] Split(string commandLine)
        {
            if (string.IsNullOrWhiteSpace(commandLine))
            {
                return Array.Empty<string>();
            }

            return commandLine.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
        }
    }
}
