using System;
using System.Collections.Generic;
using System.Linq;
using NeonHarbor.Core.Debug;

namespace NeonHarbor.Core.Save;

public interface IDebugCommandRegistry
{
    void Register(DebugCommandDefinition command);
}

public sealed class DebugCommandDefinition
{
    public DebugCommandDefinition(
        string name,
        string usage,
        Func<IReadOnlyList<string>, DebugCommandResult> execute)
    {
        Name = name;
        Usage = usage;
        Execute = execute;
    }

    public string Name { get; }
    public string Usage { get; }
    public Func<IReadOnlyList<string>, DebugCommandResult> Execute { get; }
}

public sealed class DebugCommandResult
{
    private DebugCommandResult(bool succeeded, string message)
    {
        Succeeded = succeeded;
        Message = message;
    }

    public bool Succeeded { get; }
    public string Message { get; }

    public static DebugCommandResult Success(string message)
    {
        return new DebugCommandResult(true, message);
    }

    public static DebugCommandResult Failure(string message)
    {
        return new DebugCommandResult(false, message);
    }
}

public interface ISaveGameStateProvider
{
    SaveGame CaptureSaveGame(string slot);
    void RestoreSaveGame(SaveGame saveGame);
}

public sealed class SaveDebugCommands
{
    private readonly SaveService _saveService;
    private readonly ISaveGameStateProvider _stateProvider;
    private readonly string _defaultSlot;

    public SaveDebugCommands(SaveService saveService, ISaveGameStateProvider stateProvider, string defaultSlot = "autosave")
    {
        _saveService = saveService;
        _stateProvider = stateProvider;
        _defaultSlot = defaultSlot;
    }

    public void Register(IDebugCommandRegistry registry)
    {
        registry.Register(new DebugCommandDefinition(
            "nh_save",
            "nh_save [slot]",
            ExecuteSave));

        registry.Register(new DebugCommandDefinition(
            "nh_load",
            "nh_load <slot>",
            ExecuteLoad));
    }

    public void Register(DebugCommandRouter router)
    {
        router.Register("nh_save", args => ExecuteSave(args).Message);
        router.Register("nh_load", args => ExecuteLoad(args).Message);
    }

    private DebugCommandResult ExecuteSave(IReadOnlyList<string> args)
    {
        var slot = args.Count > 0 ? args[0] : _defaultSlot;
        var saveGame = _stateProvider.CaptureSaveGame(slot);
        var result = _saveService.Save(slot, saveGame);

        if (result.ContentReport.HasMissingContent)
        {
            return DebugCommandResult.Success(
                $"Saved '{slot}' with {result.ContentReport.MissingReferences.Count} missing content reference(s).");
        }

        return DebugCommandResult.Success($"Saved '{slot}'.");
    }

    private DebugCommandResult ExecuteLoad(IReadOnlyList<string> args)
    {
        if (args.Count != 1 || string.IsNullOrWhiteSpace(args[0]))
        {
            return DebugCommandResult.Failure("Usage: nh_load <slot>");
        }

        var slot = args[0];
        var result = _saveService.Load(slot);
        _stateProvider.RestoreSaveGame(result.SaveGame);

        if (result.WasMigrated)
        {
            return DebugCommandResult.Success($"Loaded '{slot}' after {result.AppliedMigrations.Count} migration(s).");
        }

        return DebugCommandResult.Success($"Loaded '{slot}'.");
    }
}

public sealed class InMemoryDebugCommandRegistry : IDebugCommandRegistry
{
    private readonly Dictionary<string, DebugCommandDefinition> _commands = new(StringComparer.OrdinalIgnoreCase);

    public IReadOnlyDictionary<string, DebugCommandDefinition> Commands => _commands;

    public void Register(DebugCommandDefinition command)
    {
        _commands[command.Name] = command;
    }

    public DebugCommandResult Execute(string commandLine)
    {
        var parts = commandLine
            .Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length == 0)
        {
            return DebugCommandResult.Failure("No command entered.");
        }

        if (!_commands.TryGetValue(parts[0], out var command))
        {
            return DebugCommandResult.Failure($"Unknown command '{parts[0]}'.");
        }

        return command.Execute(parts.Skip(1).ToArray());
    }
}
