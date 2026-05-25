namespace NeonHarbor.UI.Apps;

public sealed record PhoneMessageSummary(
    string MessageId,
    string SenderName,
    string Subject,
    string Preview,
    bool IsUnread,
    int ReceivedDay,
    int ReceivedMinuteOfDay);

public sealed record ProductListingRow(
    string ProductInstanceId,
    string ProductDefinitionId,
    string VariantName,
    string Family,
    string Quality,
    IReadOnlyList<string> Effects,
    int SuggestedPrice,
    int AskingPrice,
    bool IsListed,
    bool IsFavorite,
    int InventoryCount);

public sealed record BrokerBoardRow(
    string BrokerId,
    string DisplayName,
    string DistrictId,
    int RevenueCutPercent,
    int CustomerCapacity,
    IReadOnlyList<string> AssignedCustomerIds,
    int StoredCash);

public enum BusinessLedgerState
{
    Idle,
    Processing,
    ReadyToCollect,
    Blocked
}

public sealed record BusinessLedgerRow(
    string BusinessId,
    string DisplayName,
    string DistrictId,
    BusinessLedgerState State,
    int ProcessingAmount,
    int ReadyAmount,
    int Capacity,
    int MinutesRemaining);
