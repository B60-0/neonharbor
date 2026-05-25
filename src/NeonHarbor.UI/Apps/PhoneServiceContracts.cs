namespace NeonHarbor.UI.Apps;

public interface IPhoneServices
{
    IMessageFeedService Messages { get; }

    IProductListingService Products { get; }

    IBrokerBoardService Brokers { get; }

    IBusinessLedgerService Businesses { get; }
}

public interface IMessageFeedService
{
    event Action? MessagesChanged;

    IReadOnlyList<PhoneMessageSummary> GetMessages();
}

public interface IProductListingService
{
    IReadOnlyList<ProductListingRow> GetProducts();

    bool TrySetAskingPrice(string productInstanceId, int askingPrice, out string? reason);
}

public interface IBrokerBoardService
{
    IReadOnlyList<BrokerBoardRow> GetBrokers();

    bool TryAssignCustomer(string brokerId, string customerId, out string? reason);
}

public interface IBusinessLedgerService
{
    IReadOnlyList<BusinessLedgerRow> GetBusinesses();
}
