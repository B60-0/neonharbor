using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace NeonHarbor.Core.Inventory;

public static class InventoryTransaction
{
    public static InventoryOperationResult Transfer(
        InventoryContainer source,
        InventoryContainer target,
        int sourceSlotIndex,
        int quantity,
        ItemDefinitionRegistry registry)
    {
        if (source == null)
        {
            throw new ArgumentNullException(nameof(source));
        }

        if (target == null)
        {
            throw new ArgumentNullException(nameof(target));
        }

        if (registry == null)
        {
            throw new ArgumentNullException(nameof(registry));
        }

        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity));
        }

        if (ReferenceEquals(source, target))
        {
            return TransferWithinContainer(source, sourceSlotIndex, quantity, registry);
        }

        InventoryContainer first = CompareContainersForLocking(source, target) <= 0 ? source : target;
        InventoryContainer second = ReferenceEquals(first, source) ? target : source;

        lock (first.SyncRoot)
        {
            lock (second.SyncRoot)
            {
                List<InventorySlot> sourceSnapshot = source.CloneSlots();
                List<InventorySlot> targetSnapshot = target.CloneSlots();

                string? removeError = RemoveFromSlot(source, sourceSlotIndex, quantity, out ItemStack? removed);
                if (removeError is not null || removed is null)
                {
                    return InventoryOperationResult.Failure(removeError ?? "Nothing was removed.");
                }

                string? addError = target.TryAddInternal(removed, registry);
                if (addError is not null)
                {
                    source.RestoreSlots(sourceSnapshot);
                    target.RestoreSlots(targetSnapshot);
                    return InventoryOperationResult.Failure(addError);
                }

                return InventoryOperationResult.Success(quantity);
            }
        }
    }

    private static int CompareContainersForLocking(InventoryContainer left, InventoryContainer right)
    {
        int idComparison = string.CompareOrdinal(left.ContainerId, right.ContainerId);
        if (idComparison != 0)
        {
            return idComparison;
        }

        return RuntimeHelpers.GetHashCode(left).CompareTo(RuntimeHelpers.GetHashCode(right));
    }

    private static InventoryOperationResult TransferWithinContainer(
        InventoryContainer container,
        int sourceSlotIndex,
        int quantity,
        ItemDefinitionRegistry registry)
    {
        lock (container.SyncRoot)
        {
            List<InventorySlot> snapshot = container.CloneSlots();
            string? removeError = RemoveFromSlot(container, sourceSlotIndex, quantity, out ItemStack? removed);
            if (removeError is not null || removed is null)
            {
                return InventoryOperationResult.Failure(removeError ?? "Nothing was removed.");
            }

            string? addError = container.TryAddInternal(removed, registry);
            if (addError is not null)
            {
                container.RestoreSlots(snapshot);
                return InventoryOperationResult.Failure(addError);
            }

            return InventoryOperationResult.Success(quantity);
        }
    }

    private static string? RemoveFromSlot(InventoryContainer container, int sourceSlotIndex, int quantity, out ItemStack? removed)
    {
        removed = null;
        IReadOnlyList<InventorySlot> snapshot = container.CloneSlots();
        if (sourceSlotIndex < 0 || sourceSlotIndex >= snapshot.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(sourceSlotIndex));
        }

        InventorySlot slot = snapshot[sourceSlotIndex];
        if (slot.Stack is null)
        {
            return "Source slot is empty.";
        }

        if (slot.Stack.Quantity < quantity)
        {
            return $"Source slot only has {slot.Stack.Quantity} item(s).";
        }

        removed = slot.Stack.CloneWithQuantity(quantity);
        List<InventorySlot> changed = snapshot.Select(existing => existing.Clone()).ToList();
        ItemStack sourceStack = changed[sourceSlotIndex].Stack!;
        sourceStack.Quantity -= quantity;
        if (sourceStack.Quantity == 0)
        {
            changed[sourceSlotIndex].Stack = null;
        }

        container.RestoreSlots(changed);
        return null;
    }
}
