using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace NeonHarbor.Core.Save;

public interface ISaveStore
{
    bool Exists(string slot);
    string Read(string slot);
    void Write(string slot, string payload);
    string Backup(string slot, string payload, string reason);
}

public sealed class FileSaveStore : ISaveStore
{
    private readonly string _rootDirectory;

    public FileSaveStore(string rootDirectory)
    {
        if (string.IsNullOrWhiteSpace(rootDirectory))
        {
            throw new ArgumentException("Save root directory is required.", nameof(rootDirectory));
        }

        _rootDirectory = rootDirectory;
        Directory.CreateDirectory(_rootDirectory);
    }

    public bool Exists(string slot)
    {
        return File.Exists(GetSlotPath(slot));
    }

    public string Read(string slot)
    {
        var path = GetSlotPath(slot);
        if (!File.Exists(path))
        {
            throw new SaveSlotNotFoundException(slot);
        }

        return File.ReadAllText(path);
    }

    public void Write(string slot, string payload)
    {
        File.WriteAllText(GetSlotPath(slot), payload);
    }

    public string Backup(string slot, string payload, string reason)
    {
        var safeSlot = SanitizeSlot(slot);
        var safeReason = SanitizeSlot(reason);
        var backupDirectory = Path.Combine(_rootDirectory, "backups");
        Directory.CreateDirectory(backupDirectory);

        var timestamp = DateTimeOffset.UtcNow.ToString("yyyyMMddHHmmss");
        var backupPath = Path.Combine(backupDirectory, $"{safeSlot}.{timestamp}.{safeReason}.json");
        File.WriteAllText(backupPath, payload);
        return backupPath;
    }

    private string GetSlotPath(string slot)
    {
        return Path.Combine(_rootDirectory, $"{SanitizeSlot(slot)}.json");
    }

    private static string SanitizeSlot(string slot)
    {
        if (string.IsNullOrWhiteSpace(slot))
        {
            throw new ArgumentException("Save slot is required.", nameof(slot));
        }

        var safeChars = slot
            .Select(ch => char.IsLetterOrDigit(ch) || ch is '_' or '-' ? ch : '_')
            .ToArray();

        return new string(safeChars);
    }
}

public sealed class InMemorySaveStore : ISaveStore
{
    private readonly Dictionary<string, string> _slots = new();
    private readonly List<SaveBackupRecord> _backups = new();

    public IReadOnlyList<SaveBackupRecord> Backups => _backups;

    public bool Exists(string slot)
    {
        return _slots.ContainsKey(slot);
    }

    public string Read(string slot)
    {
        if (!_slots.TryGetValue(slot, out var payload))
        {
            throw new SaveSlotNotFoundException(slot);
        }

        return payload;
    }

    public void Write(string slot, string payload)
    {
        _slots[slot] = payload;
    }

    public string Backup(string slot, string payload, string reason)
    {
        var path = $"memory://save-backups/{slot}/{_backups.Count + 1}-{reason}.json";
        _backups.Add(new SaveBackupRecord(slot, reason, path, payload));
        return path;
    }
}

public sealed class SaveBackupRecord
{
    public SaveBackupRecord(string slot, string reason, string path, string payload)
    {
        Slot = slot;
        Reason = reason;
        Path = path;
        Payload = payload;
    }

    public string Slot { get; }
    public string Reason { get; }
    public string Path { get; }
    public string Payload { get; }
}

public sealed class SaveSlotNotFoundException : Exception
{
    public SaveSlotNotFoundException(string slot)
        : base($"Save slot '{slot}' was not found.")
    {
        Slot = slot;
    }

    public string Slot { get; }
}
