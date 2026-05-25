using System;
using System.Collections.Generic;
using System.Linq;
using NeonHarbor.Core.Inventory;

namespace NeonHarbor.Gameplay.Inventory;

public sealed class Hotbar
{
    private readonly HotbarAssignment?[] assignments;

    public Hotbar(int slotCount)
    {
        if (slotCount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(slotCount));
        }

        assignments = new HotbarAssignment?[slotCount];
    }

    public int SlotCount => assignments.Length;

    public IReadOnlyList<HotbarAssignment?> Assignments => assignments.ToArray();

    public void Assign(int hotbarSlot, InventoryContainer container, int inventorySlot)
    {
        if (container == null)
        {
            throw new ArgumentNullException(nameof(container));
        }
        ValidateHotbarSlot(hotbarSlot);

        if (inventorySlot < 0 || inventorySlot >= container.SlotCount)
        {
            throw new ArgumentOutOfRangeException(nameof(inventorySlot));
        }

        InventorySlot slot = container.Slots[inventorySlot];
        assignments[hotbarSlot] = new HotbarAssignment(
            container.ContainerId,
            inventorySlot,
            slot.Stack?.ItemId);
    }

    public void Clear(int hotbarSlot)
    {
        ValidateHotbarSlot(hotbarSlot);
        assignments[hotbarSlot] = null;
    }

    public HotbarAssignment? Get(int hotbarSlot)
    {
        ValidateHotbarSlot(hotbarSlot);
        return assignments[hotbarSlot];
    }

    private void ValidateHotbarSlot(int hotbarSlot)
    {
        if (hotbarSlot < 0 || hotbarSlot >= assignments.Length)
        {
            throw new ArgumentOutOfRangeException(nameof(hotbarSlot));
        }
    }
}

public sealed class HotbarAssignment
{
    public HotbarAssignment(string containerId, int inventorySlotIndex, string? expectedItemId)
    {
        ContainerId = containerId;
        InventorySlotIndex = inventorySlotIndex;
        ExpectedItemId = expectedItemId;
    }

    public string ContainerId { get; }

    public int InventorySlotIndex { get; }

    public string? ExpectedItemId { get; }
}
