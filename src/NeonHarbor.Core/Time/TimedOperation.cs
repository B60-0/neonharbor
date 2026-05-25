using System;
using NeonHarbor.Core.Contracts;

namespace NeonHarbor.Core
{
    public sealed class TimedOperation
    {
        public TimedOperation(string operationId, string payloadId, GameTimestamp startedAt, GameTimestamp completesAt)
        {
            if (!StableId.IsValid(operationId))
            {
                throw new ArgumentException("Timed operation ID must be a stable ID.", nameof(operationId));
            }

            if (payloadId == null)
            {
                payloadId = string.Empty;
            }

            if (!string.IsNullOrEmpty(payloadId) && !StableId.IsValid(payloadId))
            {
                throw new ArgumentException("Timed operation payload ID must be empty or a stable ID.", nameof(payloadId));
            }

            if (completesAt < startedAt)
            {
                throw new ArgumentException("Timed operation cannot complete before it starts.", nameof(completesAt));
            }

            OperationId = operationId;
            PayloadId = payloadId;
            StartedAt = startedAt;
            CompletesAt = completesAt;
        }

        public string OperationId { get; }

        public string PayloadId { get; }

        public GameTimestamp StartedAt { get; }

        public GameTimestamp CompletesAt { get; }

        public long RemainingMinutes(GameTimestamp now)
        {
            long remaining = CompletesAt.TotalMinutes - now.TotalMinutes;
            return remaining > 0 ? remaining : 0;
        }

        public TimedOperationSnapshot ToSnapshot()
        {
            return new TimedOperationSnapshot(OperationId, PayloadId, StartedAt.TotalMinutes, CompletesAt.TotalMinutes);
        }
    }
}
