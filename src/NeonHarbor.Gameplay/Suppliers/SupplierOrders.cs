using System.Collections.Generic;
using System.Linq;
using NeonHarbor.Core;
using NeonHarbor.Core.Contracts;

namespace NeonHarbor.Gameplay.Suppliers;

public sealed record SupplierOrderLine(StableId ItemId, int Quantity);

public enum SupplierOrderStatus
{
    Pending,
    Ready,
    PickedUp
}

public sealed class SupplierOrder
{
    public SupplierOrder(
        StableId orderId,
        StableId supplierId,
        IReadOnlyList<SupplierOrderLine> lines,
        GameTimestamp orderedAt,
        GameTimestamp readyAt,
        StableId deadDropId,
        StableId deadDropDistrictId,
        float deadDropX,
        float deadDropY,
        float deadDropZ,
        int debtAdded)
    {
        OrderId = orderId;
        SupplierId = supplierId;
        Lines = lines;
        OrderedAt = orderedAt;
        ReadyAt = readyAt;
        DeadDropId = deadDropId;
        DeadDropDistrictId = deadDropDistrictId;
        DeadDropX = deadDropX;
        DeadDropY = deadDropY;
        DeadDropZ = deadDropZ;
        DebtAdded = debtAdded;
    }

    public StableId OrderId { get; }

    public StableId SupplierId { get; }

    public IReadOnlyList<SupplierOrderLine> Lines { get; }

    public GameTimestamp OrderedAt { get; }

    public GameTimestamp ReadyAt { get; }

    public StableId DeadDropId { get; }

    public StableId DeadDropDistrictId { get; }

    public float DeadDropX { get; }

    public float DeadDropY { get; }

    public float DeadDropZ { get; }

    public int DebtAdded { get; }

    public SupplierOrderStatus Status { get; private set; }

    public int TotalItems => Lines.Sum(line => line.Quantity);

    public void MarkReady()
    {
        if (Status == SupplierOrderStatus.Pending)
        {
            Status = SupplierOrderStatus.Ready;
        }
    }

    public void MarkPickedUp()
    {
        if (Status == SupplierOrderStatus.Ready)
        {
            Status = SupplierOrderStatus.PickedUp;
        }
    }
}

public sealed record SupplierOrderResult(
    bool Accepted,
    SupplierOrder? Order = null,
    string? FailureReason = null);
