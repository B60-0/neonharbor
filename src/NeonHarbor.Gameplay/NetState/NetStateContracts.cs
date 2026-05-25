using System.Collections.Generic;
using NeonHarbor.Core.Networking;

namespace NeonHarbor.Gameplay.NetState;

public static class NetStateDomains
{
    public const string Inventory = "net.inventory";
    public const string StationTimers = "net.station_timers";
    public const string CustomerOrders = "net.customer_orders";
    public const string BrokerSales = "net.broker_sales";
    public const string Vehicles = "net.vehicles";
    public const string Police = "net.police";
    public const string Properties = "net.properties";
    public const string Saves = "net.saves";
}

public static class NetStateCommandTypes
{
    public const string InventoryTransfer = "cmd.inventory.transfer";
    public const string StationStart = "cmd.station.start";
    public const string CustomerOrderGenerate = "cmd.customer_order.generate";
}

public static class NetStateEventTypes
{
    public const string InventoryTransactionCommitted = "evt.inventory.transaction_committed";
    public const string StationTimerCommitted = "evt.station.timer_committed";
    public const string CustomerOrderGenerated = "evt.customer_order.generated";
    public const string BrokerSaleCommitted = "evt.broker.sale_committed";
    public const string VehicleStateCommitted = "evt.vehicle.state_committed";
    public const string PoliceStateCommitted = "evt.police.state_committed";
    public const string PropertyStateCommitted = "evt.property.state_committed";
    public const string SaveCommitted = "evt.save.committed";
}

public static class HostStateContractCatalog
{
    public static IReadOnlyList<HostStateContract> CreateDefault()
    {
        return new[]
        {
            Contract(
                NetStateDomains.Inventory,
                "snapshot.inventory_containers",
                "commandId + sourceContainerId + targetContainerId + sourceSlotIndex",
                "Host serializes transactions by command receipt order; failed target adds roll back source removal.",
                "inventories"),
            Contract(
                NetStateDomains.StationTimers,
                "snapshot.production_stations",
                "commandId + stationId + recipeId",
                "Host alone consumes inputs, starts timers, advances remaining time, and places outputs once.",
                "stations"),
            Contract(
                NetStateDomains.CustomerOrders,
                "snapshot.customer_states",
                "customerId + activeOrderWindowStartWorldMinute",
                "Host generates at most one order per customer window; concurrent player requests race by host sequence.",
                "customers"),
            Contract(
                NetStateDomains.BrokerSales,
                "snapshot.broker_states",
                "brokerId + hostSalesTickWorldMinute",
                "Host simulates broker ticks and applies inventory/cash deltas in stable customer ID order.",
                "brokers"),
            Contract(
                NetStateDomains.Vehicles,
                "snapshot.vehicle_states",
                "vehicleId + cargoContainerId",
                "Host owns vehicle purchase, driver lease, position handoff, and cargo container mutations.",
                "vehicles"),
            Contract(
                NetStateDomains.Police,
                "snapshot.police_states",
                "districtId + wantedSubjectId + hostSequence",
                "Host evaluates suspicion, wanted levels, checkpoints, confiscation, and pursuit state.",
                "police"),
            Contract(
                NetStateDomains.Properties,
                "snapshot.property_portfolio",
                "propertyId + placedObjectId",
                "Host owns purchases and build placement; concurrent placements resolve by host sequence.",
                "properties"),
            Contract(
                NetStateDomains.Saves,
                "snapshot.save_game",
                "saveSlot + hostSequence",
                "Host captures shared save snapshots; clients may request but never write save state directly.",
                "saves")
        };
    }

    private static HostStateContract Contract(
        string domainId,
        string snapshotId,
        string dedupeKey,
        string conflictRule,
        string saveSectionId)
    {
        return new HostStateContract(
            domainId,
            NetworkAuthorityMode.HostAuthoritative,
            NetworkMutationPolicy.HostValidatedClientRequest,
            snapshotId,
            dedupeKey,
            conflictRule,
            saveSectionId);
    }
}

public sealed class DeterministicOwnershipResolver
{
    private readonly string hostPeerId;

    public DeterministicOwnershipResolver(string hostPeerId)
    {
        if (string.IsNullOrWhiteSpace(hostPeerId))
        {
            throw new System.ArgumentException("Host peer ID is required.", nameof(hostPeerId));
        }

        this.hostPeerId = hostPeerId;
    }

    public DeterministicOwnershipRule ResolveHostOwned(string domainId, string entityId)
    {
        return new DeterministicOwnershipRule(domainId, entityId, hostPeerId, null, 0L);
    }

    public DeterministicOwnershipRule ResolveInteractionLease(
        string domainId,
        string entityId,
        string actorPeerId,
        long acquiredHostSequence)
    {
        return new DeterministicOwnershipRule(domainId, entityId, hostPeerId, actorPeerId, acquiredHostSequence);
    }
}
