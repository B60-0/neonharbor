using System;
using NeonHarbor.Core.Inventory;

namespace NeonHarbor.Gameplay.Inventory;

public sealed class InventoryTransferService
{
    private readonly ItemDefinitionRegistry registry;

    public InventoryTransferService(ItemDefinitionRegistry registry)
    {
        this.registry = registry ?? throw new ArgumentNullException(nameof(registry));
    }

    public InventoryOperationResult TransferSlot(
        InventoryContainer source,
        InventoryContainer target,
        int sourceSlotIndex,
        int quantity)
    {
        return InventoryTransaction.Transfer(source, target, sourceSlotIndex, quantity, registry);
    }

    public InventoryOperationResult Add(InventoryContainer target, ItemStack stack)
    {
        return target.TryAdd(stack, registry);
    }

    public InventoryOperationResult Remove(
        InventoryContainer source,
        string itemId,
        int quantity,
        ProductItemMetadata? productMetadata = null)
    {
        return source.TryRemove(itemId, quantity, registry, productMetadata);
    }
}
