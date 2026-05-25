using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using NeonHarbor.Core.Debugging;

namespace NeonHarbor.Gameplay.Debug
{
    public delegate DebugCommandResult DebugCommandHandler(string[] arguments);

    public sealed class DebugCommandRouter
    {
        private readonly Dictionary<string, DebugCommandHandler> handlers =
            new Dictionary<string, DebugCommandHandler>(StringComparer.Ordinal);
        private readonly Dictionary<string, DebugCommandDescriptor> descriptors =
            new Dictionary<string, DebugCommandDescriptor>(StringComparer.Ordinal);

        public IReadOnlyList<DebugCommandDescriptor> Commands
        {
            get
            {
                return new ReadOnlyCollection<DebugCommandDescriptor>(
                    descriptors.Values.OrderBy(command => command.Name, StringComparer.Ordinal).ToList());
            }
        }

        public void Register(string commandName, Func<string[], string> handler)
        {
            Register(commandName, commandName, string.Empty, handler);
        }

        public void Register(string commandName, string usage, string summary, Func<string[], string> handler)
        {
            if (handler == null)
            {
                throw new ArgumentNullException("handler");
            }

            Register(commandName, usage, summary, args =>
            {
                string output = handler(args);
                return new DebugCommandResult(!IsError(output), output);
            });
        }

        public void Register(string commandName, DebugCommandHandler handler)
        {
            Register(commandName, commandName, string.Empty, handler);
        }

        public void Register(string commandName, string usage, string summary, DebugCommandHandler handler)
        {
            if (string.IsNullOrWhiteSpace(commandName))
            {
                throw new ArgumentException("Command name cannot be empty.", "commandName");
            }

            if (handler == null)
            {
                throw new ArgumentNullException("handler");
            }

            handlers[commandName] = handler;
            descriptors[commandName] = new DebugCommandDescriptor(commandName, usage, summary);
        }

        public DebugCommandResult Execute(string commandLine)
        {
            if (string.IsNullOrWhiteSpace(commandLine))
            {
                return DebugCommandResult.Fail("empty_command");
            }

            var parts = commandLine.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0)
            {
                return DebugCommandResult.Fail("empty_command");
            }

            DebugCommandHandler? handler;
            if (!handlers.TryGetValue(parts[0], out handler) || handler == null)
            {
                return DebugCommandResult.Fail("unknown_command");
            }

            var args = new string[parts.Length - 1];
            Array.Copy(parts, 1, args, 0, args.Length);
            return handler(args);
        }

        public bool TryExecute(string commandLine, out string output)
        {
            DebugCommandResult result = Execute(commandLine);
            output = result.Message;
            return result.Success || (result.Message != "unknown_command" && result.Message != "empty_command");
        }

        private static bool IsError(string output)
        {
            if (string.IsNullOrWhiteSpace(output))
            {
                return false;
            }

            return output.StartsWith("usage:", StringComparison.OrdinalIgnoreCase)
                || output.StartsWith("unknown ", StringComparison.OrdinalIgnoreCase)
                || output.IndexOf("cannot", StringComparison.OrdinalIgnoreCase) >= 0
                || output.IndexOf("must be", StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }
}
