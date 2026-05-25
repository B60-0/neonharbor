using NeonHarbor.Core.Contracts;

namespace NeonHarbor.Gameplay.Stations;

public interface IStationInventorySink
{
    string ContainerId { get; }

    bool CanAdd(IReadOnlyList<StationItemStack> stacks);

    bool Add(IReadOnlyList<StationItemStack> stacks);
}

public sealed class StationContainer : IStationInventorySink
{
    private readonly StationInventorySlot slot;

    public StationContainer(string containerId, int capacity)
    {
        _ = new StableId(containerId);
        ContainerId = containerId;
        slot = new StationInventorySlot("slot.main", capacity);
    }

    public string ContainerId { get; }

    public IReadOnlyList<StationItemStack> Stacks => slot.Stacks;

    public bool CanAdd(IReadOnlyList<StationItemStack> stacks)
    {
        return stacks.Sum(stack => stack.Quantity) <= slot.Available;
    }

    public bool Add(IReadOnlyList<StationItemStack> stacks)
    {
        if (!CanAdd(stacks))
        {
            return false;
        }

        foreach (StationItemStack stack in stacks)
        {
            slot.Add(stack.ItemId, stack.Quantity);
        }

        return true;
    }

    public bool Remove(string itemId, int quantity)
    {
        return slot.Remove(new StableId(itemId), quantity);
    }
}
