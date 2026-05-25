namespace NeonHarbor.Gameplay.Brokers
{
    public sealed class BrokerActionResult
    {
        private BrokerActionResult(bool success, string reason, int amount)
        {
            Success = success;
            Reason = reason;
            Amount = amount;
        }

        public bool Success { get; }

        public string Reason { get; }

        public int Amount { get; }

        public static BrokerActionResult Ok(int amount = 0)
        {
            return new BrokerActionResult(true, string.Empty, amount);
        }

        public static BrokerActionResult Fail(string reason)
        {
            return new BrokerActionResult(false, reason, 0);
        }
    }
}
