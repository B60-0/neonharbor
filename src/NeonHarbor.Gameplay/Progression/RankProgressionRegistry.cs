using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace NeonHarbor.Gameplay.Progression
{
    public sealed class RankProgressionRegistry
    {
        public RankProgressionRegistry(
            IEnumerable<RankTierDefinition> ranks,
            IEnumerable<XpSourceDefinition> xpSources,
            IEnumerable<ProgressionMilestoneDefinition> netWorthMilestones,
            IEnumerable<ProgressionMilestoneDefinition> storyMilestones)
        {
            Ranks = ranks?.OrderBy(rank => rank.MinXp).ThenBy(rank => rank.Tier).ToArray()
                ?? throw new ArgumentNullException("ranks");
            XpSources = xpSources?.ToDictionary(source => source.Id, StringComparer.Ordinal)
                ?? throw new ArgumentNullException("xpSources");
            NetWorthMilestones = netWorthMilestones?.OrderBy(milestone => milestone.NetWorthRequired ?? int.MaxValue).ToArray()
                ?? throw new ArgumentNullException("netWorthMilestones");
            StoryMilestones = storyMilestones?.ToArray()
                ?? throw new ArgumentNullException("storyMilestones");

            if (Ranks.Count == 0)
            {
                throw new ArgumentException("At least one rank tier is required.", "ranks");
            }

            if (Ranks.Count(rank => rank.IsRepeatableEndgame) != 1)
            {
                throw new ArgumentException("Exactly one repeatable endgame rank is required.", "ranks");
            }

            ValidateDuplicateIds(Ranks.Select(rank => rank.Id), "rank");
            ValidateDuplicateIds(XpSources.Keys, "XP source");
            ValidateDuplicateIds(NetWorthMilestones.Select(milestone => milestone.Id), "net worth milestone");
            ValidateDuplicateIds(StoryMilestones.Select(milestone => milestone.Id), "story milestone");

            EndgameRank = Ranks.Single(rank => rank.IsRepeatableEndgame);
        }

        public IReadOnlyList<RankTierDefinition> Ranks { get; }

        public IReadOnlyDictionary<string, XpSourceDefinition> XpSources { get; }

        public IReadOnlyList<ProgressionMilestoneDefinition> NetWorthMilestones { get; }

        public IReadOnlyList<ProgressionMilestoneDefinition> StoryMilestones { get; }

        public RankTierDefinition EndgameRank { get; }

        public static RankProgressionRegistry FromJson(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                throw new InvalidDataException("Rank registry JSON is empty.");
            }

            RankRegistryDocument? document;
            try
            {
                document = JsonSerializer.Deserialize<RankRegistryDocument>(json, CreateJsonOptions());
            }
            catch (JsonException ex)
            {
                throw new InvalidDataException("Rank registry JSON is invalid.", ex);
            }

            if (document == null)
            {
                throw new InvalidDataException("Rank registry document was empty.");
            }

            if (document.SchemaVersion != 1)
            {
                throw new InvalidDataException("Rank registry schema version must be 1.");
            }

            if (!string.Equals(document.Kind, "ranks", StringComparison.Ordinal))
            {
                throw new InvalidDataException("Rank registry kind must be 'ranks'.");
            }

            var ranks = new List<RankTierDefinition>();
            var xpSources = new List<XpSourceDefinition>();
            var netWorthMilestones = new List<ProgressionMilestoneDefinition>();
            var storyMilestones = new List<ProgressionMilestoneDefinition>();

            foreach (RankRegistryItem item in document.Items)
            {
                switch (item.RecordType)
                {
                    case ProgressionRecordTypes.RankTier:
                        ranks.Add(new RankTierDefinition(
                            item.Id,
                            item.DisplayName,
                            Require(item.BandId, item.Id, "bandId"),
                            Require(item.BandName, item.Id, "bandName"),
                            item.Tier ?? 1,
                            item.MinXp ?? 0,
                            item.CustomerBudgetMultiplier ?? 1d,
                            item.UnlockIds,
                            item.IsRepeatableEndgame,
                            item.RepeatXp ?? 0));
                        break;
                    case ProgressionRecordTypes.XpSource:
                        xpSources.Add(new XpSourceDefinition(
                            item.Id,
                            item.DisplayName,
                            item.XpAmount ?? 0,
                            item.Category ?? "general"));
                        break;
                    case ProgressionRecordTypes.NetWorthMilestone:
                        netWorthMilestones.Add(new ProgressionMilestoneDefinition(
                            item.Id,
                            item.DisplayName,
                            Require(item.AchievementId, item.Id, "achievementId"),
                            item.NetWorthRequired,
                            null,
                            item.UnlockIds));
                        break;
                    case ProgressionRecordTypes.StoryMilestone:
                        storyMilestones.Add(new ProgressionMilestoneDefinition(
                            item.Id,
                            item.DisplayName,
                            Require(item.AchievementId, item.Id, "achievementId"),
                            null,
                            Require(item.StoryMilestoneId, item.Id, "storyMilestoneId"),
                            item.UnlockIds));
                        break;
                    default:
                        throw new InvalidDataException("Unknown rank registry record type '" + item.RecordType + "' for '" + item.Id + "'.");
                }
            }

            return new RankProgressionRegistry(ranks, xpSources, netWorthMilestones, storyMilestones);
        }

        public XpSourceDefinition GetXpSource(string xpSourceId)
        {
            if (!XpSources.TryGetValue(xpSourceId, out XpSourceDefinition? source))
            {
                throw new KeyNotFoundException("Unknown XP source '" + xpSourceId + "'.");
            }

            return source;
        }

        public ProgressionMilestoneDefinition? GetStoryMilestone(string storyMilestoneId)
        {
            return StoryMilestones.FirstOrDefault(
                milestone => string.Equals(milestone.StoryMilestoneId, storyMilestoneId, StringComparison.Ordinal));
        }

        private static JsonSerializerOptions CreateJsonOptions()
        {
            return new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                ReadCommentHandling = JsonCommentHandling.Skip,
                AllowTrailingCommas = true,
                UnmappedMemberHandling = JsonUnmappedMemberHandling.Skip
            };
        }

        private static string Require(string? value, string recordId, string fieldName)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new InvalidDataException("Rank registry item '" + recordId + "' is missing " + fieldName + ".");
            }

            return value;
        }

        private static void ValidateDuplicateIds(IEnumerable<string> ids, string label)
        {
            var seen = new HashSet<string>(StringComparer.Ordinal);
            foreach (string id in ids)
            {
                if (!seen.Add(id))
                {
                    throw new ArgumentException("Duplicate " + label + " ID '" + id + "'.");
                }
            }
        }

        private sealed class RankRegistryDocument
        {
            public int SchemaVersion { get; set; }

            public string Kind { get; set; } = string.Empty;

            public List<RankRegistryItem> Items { get; set; } = new();
        }

        private sealed class RankRegistryItem
        {
            public string Id { get; set; } = string.Empty;

            public string DisplayName { get; set; } = string.Empty;

            public string RecordType { get; set; } = string.Empty;

            public string? BandId { get; set; }

            public string? BandName { get; set; }

            public int? Tier { get; set; }

            public int? MinXp { get; set; }

            public double? CustomerBudgetMultiplier { get; set; }

            public string[] UnlockIds { get; set; } = Array.Empty<string>();

            public bool IsRepeatableEndgame { get; set; }

            public int? RepeatXp { get; set; }

            public int? XpAmount { get; set; }

            public string? Category { get; set; }

            public int? NetWorthRequired { get; set; }

            public string? StoryMilestoneId { get; set; }

            public string? AchievementId { get; set; }

            [JsonExtensionData]
            public Dictionary<string, JsonElement> Extra { get; set; } = new();
        }
    }
}
