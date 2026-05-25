using System;
using System.Collections.Generic;
using System.Linq;
using NeonHarbor.Core;
using NeonHarbor.Core.Contracts;

namespace NeonHarbor.Gameplay.Suppliers;

public sealed class SupplierSaveSnapshot
{
    public int SchemaVersion { get; init; } = 1;

    public List<SupplierProgressSnapshot> Suppliers { get; init; } = new();

    public List<SupplierOrderSnapshot> Orders { get; init; } = new();
}

public sealed class SupplierProgressSnapshot
{
    public string SupplierId { get; init; } = string.Empty;

    public int Relationship { get; init; }

    public bool HasContact { get; init; }

    public bool MeetupUnlocked { get; init; }

    public bool DeliveryAppUnlocked { get; init; }

    public int Debt { get; init; }
}

public sealed class SupplierOrderSnapshot
{
    public string OrderId { get; init; } = string.Empty;

    public string SupplierId { get; init; } = string.Empty;

    public List<SupplierOrderLineSnapshot> Lines { get; init; } = new();

    public int OrderedDay { get; init; }

    public int OrderedMinute { get; init; }

    public int ReadyDay { get; init; }

    public int ReadyMinute { get; init; }

    public string DeadDropId { get; init; } = string.Empty;

    public string DeadDropDistrictId { get; init; } = string.Empty;

    public float DeadDropX { get; init; }

    public float DeadDropY { get; init; }

    public float DeadDropZ { get; init; }

    public int DebtAdded { get; init; }

    public SupplierOrderStatus Status { get; init; }
}

public sealed class SupplierOrderLineSnapshot
{
    public string ItemId { get; init; } = string.Empty;

    public int Quantity { get; init; }
}

public static class SupplierSnapshotFactory
{
    public static SupplierOrderSnapshot ToSnapshot(SupplierOrder order)
    {
        return new SupplierOrderSnapshot
        {
            OrderId = order.OrderId.ToString(),
            SupplierId = order.SupplierId.ToString(),
            Lines = order.Lines.Select(line => new SupplierOrderLineSnapshot
            {
                ItemId = line.ItemId.ToString(),
                Quantity = line.Quantity
            }).ToList(),
            OrderedDay = order.OrderedAt.Day,
            OrderedMinute = order.OrderedAt.MinuteOfDay,
            ReadyDay = order.ReadyAt.Day,
            ReadyMinute = order.ReadyAt.MinuteOfDay,
            DeadDropId = order.DeadDropId.ToString(),
            DeadDropDistrictId = order.DeadDropDistrictId.ToString(),
            DeadDropX = order.DeadDropX,
            DeadDropY = order.DeadDropY,
            DeadDropZ = order.DeadDropZ,
            DebtAdded = order.DebtAdded,
            Status = order.Status
        };
    }

    public static SupplierOrder FromSnapshot(SupplierOrderSnapshot snapshot)
    {
        var order = new SupplierOrder(
            new StableId(snapshot.OrderId),
            new StableId(snapshot.SupplierId),
            snapshot.Lines.Select(line => new SupplierOrderLine(new StableId(line.ItemId), line.Quantity)).ToArray(),
            FromDayAndMinute(snapshot.OrderedDay, snapshot.OrderedMinute),
            FromDayAndMinute(snapshot.ReadyDay, snapshot.ReadyMinute),
            new StableId(snapshot.DeadDropId),
            new StableId(snapshot.DeadDropDistrictId),
            snapshot.DeadDropX,
            snapshot.DeadDropY,
            snapshot.DeadDropZ,
            snapshot.DebtAdded);

        if (snapshot.Status is SupplierOrderStatus.Ready or SupplierOrderStatus.PickedUp)
        {
            order.MarkReady();
        }

        if (snapshot.Status == SupplierOrderStatus.PickedUp)
        {
            order.MarkPickedUp();
        }

        return order;
    }

    private static GameTimestamp FromDayAndMinute(int day, int minuteOfDay)
    {
        long totalMinutes = ((long)Math.Max(1, day) - 1) * GameTimestamp.MinutesPerDay + minuteOfDay;
        return new GameTimestamp(totalMinutes);
    }
}
