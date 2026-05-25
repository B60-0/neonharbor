namespace NeonHarbor.Gameplay.Customers
{
    public sealed class CustomerOrder
    {
        public CustomerOrder(
            string orderId,
            string customerId,
            string productId,
            int budget,
            long createdWorldMinute,
            long expiresWorldMinute,
            string messageBody)
        {
            OrderId = orderId;
            CustomerId = customerId;
            ProductId = productId;
            Budget = budget;
            CreatedWorldMinute = createdWorldMinute;
            ExpiresWorldMinute = expiresWorldMinute;
            MessageBody = messageBody;
        }

        public string OrderId { get; }
        public string CustomerId { get; }
        public string ProductId { get; }
        public int Budget { get; }
        public long CreatedWorldMinute { get; }
        public long ExpiresWorldMinute { get; }
        public string MessageBody { get; }
    }
}
