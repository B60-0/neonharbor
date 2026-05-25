namespace NeonHarbor.Core
{
    public sealed class TimedOperationSnapshot
    {
        public TimedOperationSnapshot(string operationId, string payloadId, long startedAtMinutes, long completesAtMinutes)
        {
            OperationId = operationId;
            PayloadId = payloadId;
            StartedAtMinutes = startedAtMinutes;
            CompletesAtMinutes = completesAtMinutes;
        }

        public string OperationId { get; }

        public string PayloadId { get; }

        public long StartedAtMinutes { get; }

        public long CompletesAtMinutes { get; }
    }
}
