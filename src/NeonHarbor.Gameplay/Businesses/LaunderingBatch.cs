using System;

namespace NeonHarbor.Gameplay.Businesses
{
    public sealed class LaunderingBatch
    {
        public LaunderingBatch(string id, int amount, long startedAtMinute, long completesAtMinute)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                throw new ArgumentException("Batch ID is required.", "id");
            }

            if (amount <= 0)
            {
                throw new ArgumentOutOfRangeException("amount", "Laundering amount must be positive.");
            }

            if (startedAtMinute < 0)
            {
                throw new ArgumentOutOfRangeException("startedAtMinute", "Start time must not be negative.");
            }

            if (completesAtMinute <= startedAtMinute)
            {
                throw new ArgumentOutOfRangeException("completesAtMinute", "Completion time must be after start time.");
            }

            Id = id;
            Amount = amount;
            StartedAtMinute = startedAtMinute;
            CompletesAtMinute = completesAtMinute;
        }

        public string Id { get; private set; }

        public int Amount { get; private set; }

        public long StartedAtMinute { get; private set; }

        public long CompletesAtMinute { get; private set; }

        public bool IsComplete(long currentMinute)
        {
            return currentMinute >= CompletesAtMinute;
        }
    }
}
