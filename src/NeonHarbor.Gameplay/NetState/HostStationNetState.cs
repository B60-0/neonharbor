using System.Collections.Generic;
using NeonHarbor.Core.Networking;
using NeonHarbor.Gameplay.Stations;

namespace NeonHarbor.Gameplay.NetState;

public sealed class HostStationNetState
{
    private readonly HostCommandLedger ledger;
    private readonly string hostPeerId;
    private readonly List<StationTimerNetEvent> events = new();

    public HostStationNetState(string hostPeerId, HostCommandLedger? ledger = null)
    {
        if (string.IsNullOrWhiteSpace(hostPeerId))
        {
            throw new System.ArgumentException("Host peer ID is required.", nameof(hostPeerId));
        }

        this.hostPeerId = hostPeerId;
        this.ledger = ledger ?? new HostCommandLedger();
    }

    public IReadOnlyList<StationTimerNetEvent> Events => events;

    public NetworkCommandResult StartProcessing(
        string commandId,
        string actorPeerId,
        long clientSequence,
        long worldMinute,
        ProductionStation station)
    {
        var command = new NetworkCommandEnvelope(
            commandId,
            NetStateCommandTypes.StationStart,
            actorPeerId,
            clientSequence,
            worldMinute);

        return ledger.ExecuteOnce(command, hostSequence =>
        {
            StationStepResult result = station.StartProcessing();
            if (!result.Success)
            {
                return NetworkCommandResult.Reject(result.Reason ?? "station_start_failed");
            }

            events.Add(CreateStationEvent(station));
            return NetworkCommandResult.Accept(CreateEventEnvelope(command, hostSequence));
        });
    }

    public StationTimerNetEvent CommitTimerTick(ProductionStation station, int elapsedSeconds, IStationInventorySink? outputDestination = null)
    {
        station.Tick(elapsedSeconds, outputDestination);
        StationTimerNetEvent committed = CreateStationEvent(station);
        events.Add(committed);
        return committed;
    }

    private static StationTimerNetEvent CreateStationEvent(ProductionStation station)
    {
        return new StationTimerNetEvent
        {
            StationId = station.StationId.Value,
            RecipeId = station.RecipeId?.Value,
            State = station.State.ToString(),
            RemainingSeconds = station.RemainingSeconds
        };
    }

    private NetworkEventEnvelope CreateEventEnvelope(NetworkCommandEnvelope command, long hostSequence)
    {
        return new NetworkEventEnvelope(
            command.CommandId + ".event." + hostSequence.ToString("D8"),
            NetStateEventTypes.StationTimerCommitted,
            command.CommandId,
            hostPeerId,
            hostSequence,
            command.RequestedWorldMinute);
    }
}
