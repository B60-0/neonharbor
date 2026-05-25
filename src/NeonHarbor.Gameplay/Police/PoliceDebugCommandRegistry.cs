using NeonHarbor.Core.Debugging;

namespace NeonHarbor.Gameplay.Police;

public sealed class PoliceDebugCommandRegistry : IDebugCommandRegistry
{
    private readonly PoliceStateMachine police;
    private readonly DebugCommandDescriptor setWanted = new("nh_set_wanted", "nh_set_wanted <level>", "Set wanted level.");

    public PoliceDebugCommandRegistry(PoliceStateMachine police)
    {
        this.police = police ?? throw new ArgumentNullException(nameof(police));
    }

    public IReadOnlyList<DebugCommandDescriptor> Commands => new[] { setWanted };

    public bool TryExecute(string commandLine, out DebugCommandResult result)
    {
        if (string.IsNullOrWhiteSpace(commandLine))
        {
            result = new DebugCommandResult(false, "Command is required.");
            return false;
        }

        string[] parts = commandLine.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (parts.Length == 0 || !string.Equals(parts[0], setWanted.Name, StringComparison.Ordinal))
        {
            result = new DebugCommandResult(false, "Unknown police debug command.");
            return false;
        }

        if (parts.Length != 2 || !int.TryParse(parts[1], out int level))
        {
            result = new DebugCommandResult(false, setWanted.Usage);
            return true;
        }

        police.SetWantedLevel(level);
        result = new DebugCommandResult(true, $"Wanted level set to {police.WantedLevel}.");
        return true;
    }
}
