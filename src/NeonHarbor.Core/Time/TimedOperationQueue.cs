using System;
using System.Collections.Generic;

namespace NeonHarbor.Core
{
    public sealed class TimedOperationQueue
    {
        private readonly Dictionary<string, TimedOperation> _operations;

        public TimedOperationQueue()
        {
            _operations = new Dictionary<string, TimedOperation>(StringComparer.Ordinal);
        }

        public int Count
        {
            get { return _operations.Count; }
        }

        public TimedOperation Start(string operationId, string payloadId, GameTimestamp now, int durationMinutes)
        {
            if (durationMinutes <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(durationMinutes), "Timed operation duration must be positive.");
            }

            if (_operations.ContainsKey(operationId))
            {
                throw new InvalidOperationException("Timed operation already exists: " + operationId);
            }

            var operation = new TimedOperation(operationId, payloadId, now, now.AddMinutes(durationMinutes));
            _operations.Add(operationId, operation);
            return operation;
        }

        public bool TryGet(string operationId, out TimedOperation? operation)
        {
            return _operations.TryGetValue(operationId, out operation);
        }

        public long GetRemainingMinutes(string operationId, GameTimestamp now)
        {
            if (!_operations.TryGetValue(operationId, out TimedOperation? operation))
            {
                throw new KeyNotFoundException("Timed operation does not exist: " + operationId);
            }

            return operation.RemainingMinutes(now);
        }

        public IReadOnlyList<GameTimeEvent> AdvanceTo(GameTimestamp now)
        {
            var completed = new List<string>();
            foreach (KeyValuePair<string, TimedOperation> pair in _operations)
            {
                if (now >= pair.Value.CompletesAt)
                {
                    completed.Add(pair.Key);
                }
            }

            var events = new List<GameTimeEvent>();
            for (int i = 0; i < completed.Count; i++)
            {
                TimedOperation operation = _operations[completed[i]];
                _operations.Remove(completed[i]);
                events.Add(new GameTimeEvent(operation.OperationId, GameTimeEventType.TimerCompleted, operation.CompletesAt, operation.PayloadId));
            }

            return events;
        }

        public IReadOnlyList<TimedOperationSnapshot> ToSnapshots()
        {
            var snapshots = new List<TimedOperationSnapshot>();
            foreach (TimedOperation operation in _operations.Values)
            {
                snapshots.Add(operation.ToSnapshot());
            }

            return snapshots;
        }

        public static TimedOperationQueue FromSnapshots(IEnumerable<TimedOperationSnapshot> snapshots)
        {
            var queue = new TimedOperationQueue();
            foreach (TimedOperationSnapshot snapshot in snapshots)
            {
                var operation = new TimedOperation(
                    snapshot.OperationId,
                    snapshot.PayloadId,
                    new GameTimestamp(snapshot.StartedAtMinutes),
                    new GameTimestamp(snapshot.CompletesAtMinutes));

                queue._operations.Add(operation.OperationId, operation);
            }

            return queue;
        }
    }
}
