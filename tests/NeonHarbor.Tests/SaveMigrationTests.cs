using System;
using System.Linq;
using NeonHarbor.Core.Save;

namespace NeonHarbor.Tests;

internal static class SaveMigrationTests
{
    public static void LoadCreatesBackupBeforeApplyingMigration()
    {
        var serializer = new SaveGameSerializer();
        var oldSave = SaveGameTestFactory.CreatePopulatedSave("slot_migrate");
        oldSave.SchemaVersion = 0;
        oldSave.Rank.RankBandId = string.Empty;

        var store = new InMemorySaveStore();
        store.Write("slot_migrate", serializer.Serialize(oldSave));

        var service = new SaveService(
            store,
            serializer,
            new SaveMigrationRunner(new ISaveMigration[] { new VersionZeroToOneMigration() }),
            SaveGameTestFactory.CreateCompleteCatalog());

        var result = service.Load("slot_migrate");

        TestAssert.True(result.WasMigrated, "Load should apply migration.");
        TestAssert.Equal(1, store.Backups.Count, "Load should create exactly one pre-migration backup.");
        TestAssert.Equal(0, serializer.Deserialize(store.Backups.Single().Payload).SchemaVersion, "Backup should contain pre-migration schema version.");
        TestAssert.Equal(SaveGame.CurrentSchemaVersion, result.SaveGame.SchemaVersion, "Loaded save should be upgraded to current schema.");
        TestAssert.Equal("rank_drifter", result.SaveGame.Rank.RankBandId, "Migration should repair missing rank band.");
        TestAssert.Equal("v0-to-v1-test", result.AppliedMigrations.Single().MigrationId, "Migration history should record migration ID.");
    }

    public static void LoadMarksMissingContentAndKeepsOriginalStableId()
    {
        var serializer = new SaveGameSerializer();
        var save = SaveGameTestFactory.CreatePopulatedSave("slot_missing");
        save.Customers.Entries.Single().CustomerId = "cust_removed_later";

        var store = new InMemorySaveStore();
        store.Write("slot_missing", serializer.Serialize(save));

        var service = new SaveService(
            store,
            serializer,
            SaveMigrationRunner.Empty,
            SaveGameTestFactory.CreateCompleteCatalog());

        var result = service.Load("slot_missing");

        TestAssert.True(result.ContentReport.HasMissingContent, "Load should report missing content.");
        TestAssert.True(result.ContentReport.MissingReferences.Any(missing =>
            missing.Kind == SaveContentKind.Customer &&
            missing.StableId == "cust_removed_later"), "Missing customer stable ID should be reported.");
        TestAssert.Equal("cust_removed_later", result.SaveGame.Customers.Entries.Single().CustomerId, "Missing stable ID should be preserved.");
        TestAssert.True(result.SaveGame.MissingContent.Any(missing => missing.StableId == "cust_removed_later"), "Save should keep missing content diagnostics.");
    }

    private sealed class VersionZeroToOneMigration : ISaveMigration
    {
        public int FromVersion => 0;
        public int ToVersion => 1;
        public string MigrationId => "v0-to-v1-test";

        public SaveGame Migrate(SaveGame saveGame)
        {
            if (string.IsNullOrWhiteSpace(saveGame.Rank.RankBandId))
            {
                saveGame.Rank.RankBandId = "rank_drifter";
            }

            return saveGame;
        }
    }
}
