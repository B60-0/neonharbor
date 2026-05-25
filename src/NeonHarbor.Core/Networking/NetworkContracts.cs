using System;

namespace NeonHarbor.Core.Networking;

public enum NetworkAuthorityMode
{
    LocalOnly = 0,
    HostAuthoritative = 1
}

public enum NetworkMutationPolicy
{
    HostOnly = 0,
    HostValidatedClientRequest = 1
}

public sealed class NetworkPeerId
{
    public NetworkPeerId(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Peer ID is required.", nameof(value));
        }

        Value = value;
    }

    public string Value { get; }

    public override string ToString()
    {
        return Value;
    }
}

public sealed class NetworkCommandEnvelope
{
    public NetworkCommandEnvelope(
        string commandId,
        string commandType,
        string actorPeerId,
        long clientSequence,
        long requestedWorldMinute)
    {
        if (string.IsNullOrWhiteSpace(commandId))
        {
            throw new ArgumentException("Command ID is required.", nameof(commandId));
        }

        if (string.IsNullOrWhiteSpace(commandType))
        {
            throw new ArgumentException("Command type is required.", nameof(commandType));
        }

        if (string.IsNullOrWhiteSpace(actorPeerId))
        {
            throw new ArgumentException("Actor peer ID is required.", nameof(actorPeerId));
        }

        if (clientSequence < 0L)
        {
            throw new ArgumentOutOfRangeException(nameof(clientSequence));
        }

        if (requestedWorldMinute < 0L)
        {
            throw new ArgumentOutOfRangeException(nameof(requestedWorldMinute));
        }

        CommandId = commandId;
        CommandType = commandType;
        ActorPeerId = actorPeerId;
        ClientSequence = clientSequence;
        RequestedWorldMinute = requestedWorldMinute;
    }

    public int SchemaVersion { get; init; } = 1;

    public string CommandId { get; }

    public string CommandType { get; }

    public string ActorPeerId { get; }

    public long ClientSequence { get; }

    public long RequestedWorldMinute { get; }
}

public sealed class NetworkEventEnvelope
{
    public NetworkEventEnvelope(
        string eventId,
        string eventType,
        string sourceCommandId,
        string authoritativePeerId,
        long hostSequence,
        long worldMinute)
    {
        if (string.IsNullOrWhiteSpace(eventId))
        {
            throw new ArgumentException("Event ID is required.", nameof(eventId));
        }

        if (string.IsNullOrWhiteSpace(eventType))
        {
            throw new ArgumentException("Event type is required.", nameof(eventType));
        }

        if (string.IsNullOrWhiteSpace(sourceCommandId))
        {
            throw new ArgumentException("Source command ID is required.", nameof(sourceCommandId));
        }

        if (string.IsNullOrWhiteSpace(authoritativePeerId))
        {
            throw new ArgumentException("Authoritative peer ID is required.", nameof(authoritativePeerId));
        }

        if (hostSequence <= 0L)
        {
            throw new ArgumentOutOfRangeException(nameof(hostSequence));
        }

        if (worldMinute < 0L)
        {
            throw new ArgumentOutOfRangeException(nameof(worldMinute));
        }

        EventId = eventId;
        EventType = eventType;
        SourceCommandId = sourceCommandId;
        AuthoritativePeerId = authoritativePeerId;
        HostSequence = hostSequence;
        WorldMinute = worldMinute;
    }

    public int SchemaVersion { get; init; } = 1;

    public string EventId { get; }

    public string EventType { get; }

    public string SourceCommandId { get; }

    public string AuthoritativePeerId { get; }

    public long HostSequence { get; }

    public long WorldMinute { get; }
}

public sealed class NetworkCommandResult
{
    private NetworkCommandResult(
        bool accepted,
        bool duplicate,
        string? reason,
        NetworkEventEnvelope? eventEnvelope)
    {
        Accepted = accepted;
        Duplicate = duplicate;
        Reason = reason;
        EventEnvelope = eventEnvelope;
    }

    public bool Accepted { get; }

    public bool Duplicate { get; }

    public string? Reason { get; }

    public NetworkEventEnvelope? EventEnvelope { get; }

    public static NetworkCommandResult Accept(NetworkEventEnvelope eventEnvelope)
    {
        return new NetworkCommandResult(true, false, null, eventEnvelope);
    }

    public static NetworkCommandResult Reject(string reason)
    {
        if (string.IsNullOrWhiteSpace(reason))
        {
            throw new ArgumentException("Rejection reason is required.", nameof(reason));
        }

        return new NetworkCommandResult(false, false, reason, null);
    }

    public NetworkCommandResult AsDuplicate()
    {
        return new NetworkCommandResult(Accepted, true, Reason, EventEnvelope);
    }
}
