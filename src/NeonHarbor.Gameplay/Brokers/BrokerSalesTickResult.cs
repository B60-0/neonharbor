using System.Collections.Generic;

namespace NeonHarbor.Gameplay.Brokers
{
    public sealed class BrokerSalesTickResult
    {
        public int UnitsSold { get; set; }

        public int GrossRevenue { get; set; }

        public int BrokerCut { get; set; }

        public int PlayerEarnings { get; set; }

        public List<BrokerSaleRecord> Sales { get; } = new List<BrokerSaleRecord>();
    }

    public sealed class BrokerSaleRecord
    {
        public BrokerSaleRecord(string customerId, string productId, string variantId, int unitPrice, int brokerCut, int playerEarnings)
        {
            CustomerId = customerId;
            ProductId = productId;
            VariantId = variantId;
            UnitPrice = unitPrice;
            BrokerCut = brokerCut;
            PlayerEarnings = playerEarnings;
        }

        public string CustomerId { get; }

        public string ProductId { get; }

        public string VariantId { get; }

        public int UnitPrice { get; }

        public int BrokerCut { get; }

        public int PlayerEarnings { get; }
    }
}
