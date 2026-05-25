using System;
using System.Collections.Generic;
using System.Linq;

namespace NeonHarbor.Core.Save;

public sealed class SaveService
{
    private readonly ISaveStore _store;
    private readonly ISaveGameSerializer _serializer;
    private readonly SaveMigrationRunner _migrationRunner;
    private readonly SaveContentValidator _contentValidator;

    public SaveService(
        ISaveStore store,
        ISaveGameSerializer? serializer = null,
        SaveMigrationRunner? migrationRunner = null,
        ISaveContentCatalog? contentCatalog = null)
    {
        _store = store;
        _serializer = serializer ?? new SaveGameSerializer();
        _migrationRunner = migrationRunner ?? SaveMigrationRunner.Empty;
        _contentValidator = new SaveContentValidator(contentCatalog ?? PermissiveSaveContentCatalog.Instance);
    }

    public SaveWriteResult Save(string slot, SaveGame saveGame)
    {
        if (string.IsNullOrWhiteSpace(slot))
        {
            throw new ArgumentException("Save slot is required.", nameof(slot));
        }

        if (saveGame is null)
        {
            throw new ArgumentNullException(nameof(saveGame));
        }

        saveGame.SchemaVersion = SaveGame.CurrentSchemaVersion;
        saveGame.Slot = slot;
        saveGame.SavedAtUtc = DateTimeOffset.UtcNow;

        var report = _contentValidator.Validate(saveGame);
        saveGame.MissingContent = report.MissingReferences.ToList();

        var payload = _serializer.Serialize(saveGame);
        _store.Write(slot, payload);
        return new SaveWriteResult(slot, report);
    }

    public SaveLoadResult Load(string slot)
    {
        if (string.IsNullOrWhiteSpace(slot))
        {
            throw new ArgumentException("Save slot is required.", nameof(slot));
        }

        var rawPayload = _store.Read(slot);
        var saveGame = _serializer.Deserialize(rawPayload);
        string? backupPath = null;
        SaveMigrationResult migrationResult;

        if (_migrationRunner.RequiresMigration(saveGame))
        {
            backupPath = _store.Backup(slot, rawPayload, $"before-migration-v{saveGame.SchemaVersion}-to-v{SaveGame.CurrentSchemaVersion}");
            migrationResult = _migrationRunner.MigrateToCurrent(saveGame);
            saveGame = migrationResult.SaveGame;
            saveGame.Slot = slot;
            saveGame.SavedAtUtc = DateTimeOffset.UtcNow;
            _store.Write(slot, _serializer.Serialize(saveGame));
        }
        else if (saveGame.SchemaVersion > SaveGame.CurrentSchemaVersion)
        {
            throw new SaveMigrationException(
                $"Save schema version {saveGame.SchemaVersion} is newer than this build supports ({SaveGame.CurrentSchemaVersion}).");
        }
        else
        {
            migrationResult = new SaveMigrationResult(saveGame, Array.Empty<SaveMigrationRecord>());
        }

        var report = _contentValidator.Validate(saveGame);
        saveGame.MissingContent = report.MissingReferences.ToList();

        if (report.HasMissingContent)
        {
            _store.Write(slot, _serializer.Serialize(saveGame));
        }

        return new SaveLoadResult(slot, saveGame, migrationResult.AppliedMigrations, backupPath, report);
    }
}

public sealed class SaveWriteResult
{
    public SaveWriteResult(string slot, SaveContentValidationReport contentReport)
    {
        Slot = slot;
        ContentReport = contentReport;
    }

    public string Slot { get; }
    public SaveContentValidationReport ContentReport { get; }
}

public sealed class SaveLoadResult
{
    public SaveLoadResult(
        string slot,
        SaveGame saveGame,
        IReadOnlyList<SaveMigrationRecord> appliedMigrations,
        string? backupPath,
        SaveContentValidationReport contentReport)
    {
        Slot = slot;
        SaveGame = saveGame;
        AppliedMigrations = appliedMigrations;
        BackupPath = backupPath;
        ContentReport = contentReport;
    }

    public string Slot { get; }
    public SaveGame SaveGame { get; }
    public IReadOnlyList<SaveMigrationRecord> AppliedMigrations { get; }
    public string? BackupPath { get; }
    public SaveContentValidationReport ContentReport { get; }
    public bool WasMigrated => AppliedMigrations.Count > 0;
}
