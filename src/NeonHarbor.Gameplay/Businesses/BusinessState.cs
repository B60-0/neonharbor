using System;
using System.Collections.Generic;

namespace NeonHarbor.Gameplay.Businesses
{
    public sealed class BusinessState
    {
        private readonly List<LaunderingBatch> _launderingQueue;

        public BusinessState(string businessId)
        {
            if (string.IsNullOrWhiteSpace(businessId))
            {
                throw new ArgumentException("Business ID is required.", "businessId");
            }

            BusinessId = businessId;
            _launderingQueue = new List<LaunderingBatch>();
        }

        public string BusinessId { get; private set; }

        public bool IsPurchased { get; set; }

        public string StorageContainerId { get; set; } = string.Empty;

        public IList<LaunderingBatch> LaunderingQueue
        {
            get { return _launderingQueue; }
        }

        public int GetInProcessFunds(long currentMinute)
        {
            int total = 0;
            foreach (LaunderingBatch batch in _launderingQueue)
            {
                if (!batch.IsComplete(currentMinute))
                {
                    total += batch.Amount;
                }
            }

            return total;
        }

        public int GetQueuedFunds()
        {
            int total = 0;
            foreach (LaunderingBatch batch in _launderingQueue)
            {
                total += batch.Amount;
            }

            return total;
        }
    }
}
