using System.Collections.Generic;
using NeonHarbor.Core.Networking;
using NeonHarbor.Gameplay.Customers;

namespace NeonHarbor.Gameplay.NetState;

public sealed class HostCustomerOrderNetState
{
    private readonly CustomerDemandService demandService;
    private readonly HostCommandLedger ledger;
    private readonly string hostPeerId;
    private readonly List<CustomerOrderGeneratedNetEvent> events = new();

    public HostCustomerOrderNetState(
        string hostPeerId,
        CustomerDemandService? demandService = null,
        HostCommandLedger? ledger = null)
    {
        if (string.IsNullOrWhiteSpace(hostPeerId))
        {
            throw new System.ArgumentException("Host peer ID is required.", nameof(hostPeerId));
        }

        this.hostPeerId = hostPeerId;
        this.demandService = demandService ?? new CustomerDemandService();
        this.ledger = ledger ?? new HostCommandLedger();
    }

    public IReadOnlyList<CustomerOrderGeneratedNetEvent> Events => events;

    public NetworkCommandResult TryGenerateOrder(
        string commandId,
        string actorPeerId,
        long clientSequence,
        long worldMinute,
        CustomerDefinition definition,
        CustomerState state,
        double playerRankBudgetMultiplier)
    {
        var command = new NetworkCommandEnvelope(
            commandId,
            NetStateCommandTypes.CustomerOrderGenerate,
            actorPeerId,
            clientSequence,
            worldMinute);

        return ledger.ExecuteOnce(command, hostSequence =>
        {
            CustomerOrderGenerationResult result = demandService.TryGenerateOrder(
                definition,
                state,
                worldMinute,
                playerRankBudgetMultiplier);

            if (!result.Generated || result.Order is null)
            {
                return NetworkCommandResult.Reject(result.Reason);
            }

            events.Add(CreateOrderEvent(result.Order));
            return NetworkCommandResult.Accept(CreateEventEnvelope(command, hostSequence));
        });
    }

    private static CustomerOrderGeneratedNetEvent CreateOrderEvent(CustomerOrder order)
    {
        return new CustomerOrderGeneratedNetEvent
        {
            OrderId = order.OrderId,
            CustomerId = order.CustomerId,
            ProductId = order.ProductId,
            Budget = order.Budget,
            CreatedWorldMinute = order.CreatedWorldMinute,
            ExpiresWorldMinute = order.ExpiresWorldMinute
        };
    }

    private NetworkEventEnvelope CreateEventEnvelope(NetworkCommandEnvelope command, long hostSequence)
    {
        return new NetworkEventEnvelope(
            command.CommandId + ".event." + hostSequence.ToString("D8"),
            NetStateEventTypes.CustomerOrderGenerated,
            command.CommandId,
            hostPeerId,
            hostSequence,
            command.RequestedWorldMinute);
    }
}
