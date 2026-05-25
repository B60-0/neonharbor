using NeonHarbor.Core.Contracts;

namespace NeonHarbor.Gameplay.Stations;

public sealed record StationItemStack(StableId ItemId, int Quantity)
{
    public StationItemStack(string itemId, int quantity)
        : this(new StableId(itemId), quantity)
    {
    }
}
