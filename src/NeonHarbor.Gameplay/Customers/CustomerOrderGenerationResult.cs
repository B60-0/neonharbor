namespace NeonHarbor.Gameplay.Customers
{
    public sealed class CustomerOrderGenerationResult
    {
        private CustomerOrderGenerationResult(bool generated, CustomerOrder? order, string reason)
        {
            Generated = generated;
            Order = order;
            Reason = reason;
        }

        public bool Generated { get; }
        public CustomerOrder? Order { get; }
        public string Reason { get; }

        public static CustomerOrderGenerationResult Success(CustomerOrder order)
        {
            return new CustomerOrderGenerationResult(true, order, string.Empty);
        }

        public static CustomerOrderGenerationResult Skipped(string reason)
        {
            return new CustomerOrderGenerationResult(false, null, reason);
        }
    }
}
