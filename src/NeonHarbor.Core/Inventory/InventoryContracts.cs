using NeonHarbor.Core.Contracts;

namespace NeonHarbor.Core.Inventory;

public interface IInventory
{
    string InventoryId { get; }

    IReadOnlyList<InventoryStack> Stacks { get; }

    InventoryTransactionResult CanAdd(StableId itemId, int quantity);

    InventoryTransactionResult CanRemove(StableId itemId, int quantity);
}

public sealed record InventoryStack(StableId ItemId, int Quantity, string? InstanceId = null);

public sealed record InventoryTransactionResult(bool Success, string? Reason = null);
