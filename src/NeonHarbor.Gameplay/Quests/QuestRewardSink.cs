namespace NeonHarbor.Gameplay.Quests;

public interface IQuestRewardSink
{
    bool Grant(QuestRewardDefinition reward, out string? failureReason);
}

public sealed class QuestRewardLedger : IQuestRewardSink
{
    private readonly Dictionary<string, int> items = new(StringComparer.Ordinal);
    private readonly HashSet<string> storyFlags = new(StringComparer.Ordinal);
    private readonly HashSet<string> knownCustomerIds = new(StringComparer.Ordinal);

    public int Cash { get; private set; }

    public int AccountBalance { get; private set; }

    public IReadOnlyDictionary<string, int> Items => items;

    public IReadOnlySet<string> StoryFlags => storyFlags;

    public IReadOnlySet<string> KnownCustomerIds => knownCustomerIds;

    public bool Grant(QuestRewardDefinition reward, out string? failureReason)
    {
        failureReason = null;

        switch (reward.Kind)
        {
            case QuestRewardKind.Cash:
                Cash = CheckedAdd(Cash, reward.Amount);
                return true;
            case QuestRewardKind.AccountBalance:
                AccountBalance = CheckedAdd(AccountBalance, reward.Amount);
                return true;
            case QuestRewardKind.Item:
                if (string.IsNullOrWhiteSpace(reward.TargetId))
                {
                    failureReason = "reward_missing_item_id";
                    return false;
                }

                items[reward.TargetId] = CheckedAdd(
                    items.TryGetValue(reward.TargetId, out int current) ? current : 0,
                    reward.Amount);
                return true;
            case QuestRewardKind.StoryFlag:
                if (string.IsNullOrWhiteSpace(reward.TargetId))
                {
                    failureReason = "reward_missing_story_flag_id";
                    return false;
                }

                storyFlags.Add(reward.TargetId);
                return true;
            case QuestRewardKind.CustomerKnown:
                if (string.IsNullOrWhiteSpace(reward.TargetId))
                {
                    failureReason = "reward_missing_customer_id";
                    return false;
                }

                knownCustomerIds.Add(reward.TargetId);
                return true;
            default:
                failureReason = "reward_kind_unsupported";
                return false;
        }
    }

    private static int CheckedAdd(int current, int amount)
    {
        long total = (long)current + amount;
        if (total > int.MaxValue)
        {
            throw new OverflowException("Quest reward amount exceeds Int32.MaxValue.");
        }

        return (int)total;
    }
}
