using System;
using System.Collections.Generic;

namespace NeonHarbor.Core.Networking;

public sealed class HostCommandLedger
{
    private readonly Dictionary<string, NetworkCommandResult> resultsByCommandId = new(StringComparer.Ordinal);
    private readonly object syncRoot = new();
    private long nextHostSequence = 1L;

    public IReadOnlyDictionary<string, NetworkCommandResult> ResultsByCommandId => resultsByCommandId;

    public NetworkCommandResult ExecuteOnce(
        NetworkCommandEnvelope command,
        Func<long, NetworkCommandResult> execute)
    {
        if (command is null)
        {
            throw new ArgumentNullException(nameof(command));
        }

        if (execute is null)
        {
            throw new ArgumentNullException(nameof(execute));
        }

        lock (syncRoot)
        {
            if (resultsByCommandId.TryGetValue(command.CommandId, out NetworkCommandResult? previous))
            {
                return previous.AsDuplicate();
            }

            long hostSequence = nextHostSequence++;
            NetworkCommandResult result = execute(hostSequence);
            resultsByCommandId.Add(command.CommandId, result);
            return result;
        }
    }
}
