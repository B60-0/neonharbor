namespace NeonHarbor.UI.Apps;

public sealed class MockPhoneServices : IPhoneServices, IMessageFeedService, IProductListingService, IBrokerBoardService, IBusinessLedgerService
{
    private readonly List<PhoneMessageSummary> _messages = new();
    private readonly List<ProductListingRow> _products = new();
    private readonly List<BrokerBoardRow> _brokers = new();
    private readonly List<BusinessLedgerRow> _businesses = new();

    public MockPhoneServices()
    {
        _messages.AddRange(new[]
        {
            new PhoneMessageSummary("msg_welcome", "Tide Motel", "Room key", "Your first room is ready.", true, 1, 8 * 60),
            new PhoneMessageSummary("msg_vendor_intro", "Mara Vale", "Quiet supply line", "I can source starter kits when you are ready.", false, 1, 9 * 60)
        });

        _products.AddRange(new[]
        {
            new ProductListingRow(
                "product_seafoam_calm_001",
                "bloom_seafoam",
                "Seafoam Calm",
                "Bloom",
                "Standard",
                new[] { "calm", "glow" },
                48,
                50,
                true,
                true,
                6),
            new ProductListingRow(
                "product_emberleaf_rush_001",
                "bloom_emberleaf",
                "Emberleaf Rush",
                "Bloom",
                "Premium",
                new[] { "rush" },
                62,
                65,
                false,
                false,
                2)
        });

        _brokers.Add(new BrokerBoardRow(
            "broker_ivy_quinn",
            "Ivy Quinn",
            "lantern_row",
            20,
            3,
            new[] { "customer_dock_milo" },
            120));

        _businesses.AddRange(new[]
        {
            new BusinessLedgerRow("business_laundrette", "Pearl Wash", "rust_quay", BusinessLedgerState.Processing, 900, 0, 2500, 180),
            new BusinessLedgerRow("business_arcade", "Afterglow Arcade", "glass_market", BusinessLedgerState.ReadyToCollect, 0, 1400, 4000, 0)
        });
    }

    public IMessageFeedService Messages => this;

    public IProductListingService Products => this;

    public IBrokerBoardService Brokers => this;

    public IBusinessLedgerService Businesses => this;

    public event Action? MessagesChanged;

    public IReadOnlyList<PhoneMessageSummary> GetMessages()
    {
        return _messages.ToArray();
    }

    public IReadOnlyList<ProductListingRow> GetProducts()
    {
        return _products.ToArray();
    }

    public bool TrySetAskingPrice(string productInstanceId, int askingPrice, out string? reason)
    {
        if (askingPrice < 0)
        {
            reason = "asking_price_cannot_be_negative";
            return false;
        }

        int index = _products.FindIndex(product => product.ProductInstanceId == productInstanceId);
        if (index < 0)
        {
            reason = "product_not_found";
            return false;
        }

        ProductListingRow current = _products[index];
        _products[index] = current with { AskingPrice = askingPrice };
        reason = null;
        return true;
    }

    public IReadOnlyList<BrokerBoardRow> GetBrokers()
    {
        return _brokers.ToArray();
    }

    public bool TryAssignCustomer(string brokerId, string customerId, out string? reason)
    {
        int index = _brokers.FindIndex(broker => broker.BrokerId == brokerId);
        if (index < 0)
        {
            reason = "broker_not_found";
            return false;
        }

        BrokerBoardRow broker = _brokers[index];
        if (broker.AssignedCustomerIds.Contains(customerId, StringComparer.Ordinal))
        {
            reason = null;
            return true;
        }

        if (broker.AssignedCustomerIds.Count >= broker.CustomerCapacity)
        {
            reason = "broker_customer_capacity_reached";
            return false;
        }

        _brokers[index] = broker with
        {
            AssignedCustomerIds = broker.AssignedCustomerIds.Concat(new[] { customerId }).ToArray()
        };
        reason = null;
        return true;
    }

    public IReadOnlyList<BusinessLedgerRow> GetBusinesses()
    {
        return _businesses.ToArray();
    }

    public void AddMessage(PhoneMessageSummary message)
    {
        _messages.Add(message);
        MessagesChanged?.Invoke();
    }

    public void SetBusinesses(IEnumerable<BusinessLedgerRow> businesses)
    {
        _businesses.Clear();
        _businesses.AddRange(businesses);
    }
}
