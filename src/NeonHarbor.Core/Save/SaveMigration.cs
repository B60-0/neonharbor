using System;
using System.Collections.Generic;
using System.Linq;

namespace NeonHarbor.Core.Save;

public interface ISaveMigration
{
    int FromVersion { get; }
    int ToVersion { get; }
    string MigrationId { get; }
    SaveGame Migrate(SaveGame saveGame);
}

public sealed class SaveMigrationRunner
{
    private readonly IReadOnlyDictionary<int, ISaveMigration> _migrationsBySourceVersion;

    public SaveMigrationRunner(IEnumerable<ISaveMigration> migrations)
    {
        if (migrations is null)
        {
            throw new ArgumentNullException(nameof(migrations));
        }

        _migrationsBySourceVersion = migrations.ToDictionary(
            migration => migration.FromVersion,
            migration => migration);
    }

    public static SaveMigrationRunner Empty { get; } = new(Array.Empty<ISaveMigration>());

    public bool RequiresMigration(SaveGame saveGame)
    {
        if (saveGame is null)
        {
            throw new ArgumentNullException(nameof(saveGame));
        }

        return saveGame.SchemaVersion < SaveGame.CurrentSchemaVersion;
    }

    public SaveMigrationResult MigrateToCurrent(SaveGame saveGame)
    {
        if (saveGame is null)
        {
            throw new ArgumentNullException(nameof(saveGame));
        }

        var migrated = saveGame;
        var applied = new List<SaveMigrationRecord>();

        while (migrated.SchemaVersion < SaveGame.CurrentSchemaVersion)
        {
            if (!_migrationsBySourceVersion.TryGetValue(migrated.SchemaVersion, out var migration))
            {
                throw new SaveMigrationException(
                    $"No save migration registered from schema version {migrated.SchemaVersion}.");
            }

            if (migration.ToVersion <= migration.FromVersion)
            {
                throw new SaveMigrationException(
                    $"Migration {migration.MigrationId} must move forward from {migration.FromVersion}.");
            }

            migrated = migration.Migrate(migrated);
            migrated.SchemaVersion = migration.ToVersion;

            var record = new SaveMigrationRecord
            {
                FromVersion = migration.FromVersion,
                ToVersion = migration.ToVersion,
                MigrationId = migration.MigrationId,
                MigratedAtUtc = DateTimeOffset.UtcNow
            };

            migrated.MigrationHistory.Add(record);
            applied.Add(record);
        }

        return new SaveMigrationResult(migrated, applied);
    }
}

public sealed class SaveMigrationResult
{
    public SaveMigrationResult(SaveGame saveGame, IReadOnlyList<SaveMigrationRecord> appliedMigrations)
    {
        SaveGame = saveGame;
        AppliedMigrations = appliedMigrations;
    }

    public SaveGame SaveGame { get; }
    public IReadOnlyList<SaveMigrationRecord> AppliedMigrations { get; }
    public bool WasMigrated => AppliedMigrations.Count > 0;
}

public sealed class SaveMigrationException : Exception
{
    public SaveMigrationException(string message)
        : base(message)
    {
    }
}
