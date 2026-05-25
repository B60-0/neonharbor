using System.Collections.Generic;
using NeonHarbor.Core.Inventory;
using NeonHarbor.Core.Networking;

namespace NeonHarbor.Gameplay.NetState;

public sealed class HostInventoryNetState
{
    private readonly HostCommandLedger ledger;
    private readonly string hostPeerId;
    private readonly List<InventoryTransactionNetEvent> events = new();

    public HostInventoryNetState(string hostPeerId, HostCommandLedger? ledger = null)
    {
        if (string.IsNullOrWhiteSpace(hostPeerId))
        {
            throw new System.ArgumentException("Host peer ID is required.", nameof(hostPeerId));
        }

        this.hostPeerId = hostPeerId;
        this.ledger = ledger ?? new HostCommandLedger();
    }

    public IReadOnlyList<InventoryTransactionNetEvent> Events => events;

    public NetworkCommandResult TransferSlot(
        string commandId,
        string actorPeerId,
        long clientSequence,
        long worldMinute,
        InventoryContainer source,
        InventoryContainer target,
        int sourceSlotIndex,
        int quantity,
        ItemDefinitionRegistry registry)
    {
        var command = new NetworkCommandEnvelope(
            commandId,
            NetStateCommandTypes.InventoryTransfer,
            actorPeerId,
            clientSequence,
            worldMinute);

        return ledger.ExecuteOnce(command, hostSequence =>
        {
            InventoryOperationResult result = InventoryTransaction.Transfer(source, target, sourceSlotIndex, quantity, registry);
            if (!result.Succeeded)
            {
                return NetworkCommandResult.Reject(result.Error ?? "inventory_transfer_failed");
            }

            events.Add(new InventoryTransactionNetEvent
            {
                SourceContainerId = source.ContainerId,
                TargetContainerId = target.ContainerId,
                SourceSlotIndex = sourceSlotIndex,
                QuantityMoved = result.QuantityMoved
            });

            return NetworkCommandResult.Accept(CreateEventEnvelope(command, hostSequence));
        });
    }

    private NetworkEventEnvelope CreateEventEnvelope(NetworkCommandEnvelope command, long hostSequence)
    {
        return new NetworkEventEnvelope(
            command.CommandId + ".event." + hostSequence.ToString("D8"),
            NetStateEventTypes.InventoryTransactionCommitted,
            command.CommandId,
            hostPeerId,
            hostSequence,
            command.RequestedWorldMinute);
    }
}
