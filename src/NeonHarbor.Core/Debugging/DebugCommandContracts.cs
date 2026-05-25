namespace NeonHarbor.Core.Debugging;

public interface IDebugCommandRegistry
{
    IReadOnlyList<DebugCommandDescriptor> Commands { get; }

    bool TryExecute(string commandLine, out DebugCommandResult result);
}

public sealed record DebugCommandDescriptor(
    string Name,
    string Usage,
    string Summary,
    bool RequiresCheatsEnabled = true);

public sealed record DebugCommandResult(bool Success, string Message);
