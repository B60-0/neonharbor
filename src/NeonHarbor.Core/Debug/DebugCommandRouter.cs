using System;
using System.Collections.Generic;

namespace NeonHarbor.Core.Debug;

public sealed class DebugCommandRouter
{
    private readonly Dictionary<string, Func<string[], string>> handlers = new(StringComparer.Ordinal);

    public void Register(string commandName, Func<string[], string> handler)
    {
        if (string.IsNullOrWhiteSpace(commandName))
        {
            throw new ArgumentException("Command name cannot be empty.", nameof(commandName));
        }

        handlers[commandName] = handler ?? throw new ArgumentNullException(nameof(handler));
    }

    public bool TryExecute(string commandLine, out string output)
    {
        output = string.Empty;
        if (string.IsNullOrWhiteSpace(commandLine))
        {
            return false;
        }

        var parts = commandLine.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0 || !handlers.TryGetValue(parts[0], out var handler))
        {
            return false;
        }

        var args = new string[parts.Length - 1];
        Array.Copy(parts, 1, args, 0, args.Length);
        output = handler(args);
        return true;
    }
}
