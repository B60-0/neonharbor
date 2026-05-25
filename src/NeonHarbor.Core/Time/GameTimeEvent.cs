namespace NeonHarbor.Core
{
    public sealed class GameTimeEvent
    {
        public GameTimeEvent(string eventId, GameTimeEventType eventType, GameTimestamp occurredAt, string sourceId)
        {
            EventId = eventId;
            EventType = eventType;
            OccurredAt = occurredAt;
            SourceId = sourceId;
        }

        public string EventId { get; }

        public GameTimeEventType EventType { get; }

        public GameTimestamp OccurredAt { get; }

        public string SourceId { get; }
    }
}
