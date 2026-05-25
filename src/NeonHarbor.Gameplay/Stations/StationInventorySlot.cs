using NeonHarbor.Core.Contracts;

namespace NeonHarbor.Gameplay.Stations;

public sealed class StationInventorySlot
{
    private readonly List<StationItemStack> stacks = new();

    public StationInventorySlot(string slotId, int capacity)
    {
        SlotId = new StableId(slotId);
        Capacity = capacity >= 0 ? capacity : throw new ArgumentOutOfRangeException(nameof(capacity));
    }

    public StableId SlotId { get; }

    public int Capacity { get; }

    public int Used => stacks.Sum(stack => stack.Quantity);

    public int Available => Capacity - Used;

    public IReadOnlyList<StationItemStack> Stacks => stacks;

    public bool CanAdd(StableId itemId, int quantity)
    {
        return quantity > 0 && Available >= quantity;
    }

    public bool Add(StableId itemId, int quantity)
    {
        if (!CanAdd(itemId, quantity))
        {
            return false;
        }

        int index = stacks.FindIndex(stack => stack.ItemId == itemId);
        if (index >= 0)
        {
            StationItemStack existing = stacks[index];
            stacks[index] = existing with { Quantity = existing.Quantity + quantity };
        }
        else
        {
            stacks.Add(new StationItemStack(itemId, quantity));
        }

        return true;
    }

    public bool CanRemove(StableId itemId, int quantity)
    {
        return quantity > 0 && stacks.Where(stack => stack.ItemId == itemId).Sum(stack => stack.Quantity) >= quantity;
    }

    public bool Remove(StableId itemId, int quantity)
    {
        if (!CanRemove(itemId, quantity))
        {
            return false;
        }

        int remaining = quantity;
        for (int i = stacks.Count - 1; i >= 0 && remaining > 0; i--)
        {
            StationItemStack stack = stacks[i];
            if (stack.ItemId != itemId)
            {
                continue;
            }

            int removed = Math.Min(stack.Quantity, remaining);
            remaining -= removed;

            if (stack.Quantity == removed)
            {
                stacks.RemoveAt(i);
            }
            else
            {
                stacks[i] = stack with { Quantity = stack.Quantity - removed };
            }
        }

        return true;
    }

    public StationSlotSnapshot CreateSnapshot()
    {
        return new StationSlotSnapshot
        {
            SlotId = SlotId.Value,
            Capacity = Capacity,
            Stacks = stacks.Select(stack => new StationStackSnapshot
            {
                ItemId = stack.ItemId.Value,
                Quantity = stack.Quantity
            }).ToList()
        };
    }

    public static StationInventorySlot FromSnapshot(StationSlotSnapshot snapshot)
    {
        int savedQuantity = snapshot.Stacks.Where(stack => stack.Quantity > 0).Sum(stack => stack.Quantity);
        var slot = new StationInventorySlot(snapshot.SlotId, Math.Max(snapshot.Capacity, savedQuantity));
        foreach (StationStackSnapshot stack in snapshot.Stacks)
        {
            if (stack.Quantity <= 0)
            {
                continue;
            }

            slot.Add(new StableId(stack.ItemId), stack.Quantity);
        }

        return slot;
    }
}
