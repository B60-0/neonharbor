using System;
using System.Collections.Generic;
using System.Linq;
using NeonHarbor.Core.Contracts;

namespace NeonHarbor.Core.Inventory;

public sealed class InventoryContainer : IInventory
{
    private readonly List<InventorySlot> slots;

    public InventoryContainer(
        string containerId,
        int slotCount,
        IItemFilter? filter = null,
        int? slotStackLimitOverride = null)
    {
        if (!StableId.IsValid(containerId))
        {
            throw new ArgumentException("Container ID must be a stable ID.", nameof(containerId));
        }

        if (slotCount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(slotCount), "Slot count must be positive.");
        }

        if (slotStackLimitOverride.HasValue && slotStackLimitOverride.Value <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(slotStackLimitOverride), "Slot stack limit override must be positive when set.");
        }

        ContainerId = containerId;
        Filter = filter ?? AcceptAllItemFilter.Instance;
        SlotStackLimitOverride = slotStackLimitOverride;
        slots = Enumerable.Range(0, slotCount).Select(index => new InventorySlot(index)).ToList();
    }

    public string ContainerId { get; }

    public string InventoryId => ContainerId;

    public int SlotCount => slots.Count;

    public IItemFilter Filter { get; }

    public int? SlotStackLimitOverride { get; }

    internal object SyncRoot { get; } = new();

    public IReadOnlyList<InventorySlot> Slots
    {
        get
        {
            lock (SyncRoot)
            {
                return CloneSlots();
            }
        }
    }

    public IReadOnlyList<InventoryStack> Stacks
    {
        get
        {
            lock (SyncRoot)
            {
                return slots
                    .Where(slot => slot.Stack != null)
                    .Select(slot => new InventoryStack(new StableId(slot.Stack!.ItemId), slot.Stack.Quantity))
                    .ToArray();
            }
        }
    }

    public InventoryTransactionResult CanAdd(StableId itemId, int quantity)
    {
        if (quantity <= 0)
        {
            return new InventoryTransactionResult(false, "Quantity must be positive.");
        }

        lock (SyncRoot)
        {
            bool hasCompatibleSlot = slots.Any(slot => slot.Stack == null || slot.Stack.ItemId == itemId.Value);
            return hasCompatibleSlot
                ? new InventoryTransactionResult(true)
                : new InventoryTransactionResult(false, "No compatible slot is available. Use TryAdd with an item registry for authoritative validation.");
        }
    }

    public InventoryTransactionResult CanRemove(StableId itemId, int quantity)
    {
        if (quantity <= 0)
        {
            return new InventoryTransactionResult(false, "Quantity must be positive.");
        }

        lock (SyncRoot)
        {
            int available = CountMatchingUnsafe(itemId.Value, productMetadata: null);
            return available >= quantity
                ? new InventoryTransactionResult(true)
                : new InventoryTransactionResult(false, $"Container '{ContainerId}' only has {available} of '{itemId.Value}'.");
        }
    }

    public InventoryOperationResult TryAdd(ItemStack stack, ItemDefinitionRegistry registry)
    {
        if (stack == null)
        {
            throw new ArgumentNullException(nameof(stack));
        }

        if (registry == null)
        {
            throw new ArgumentNullException(nameof(registry));
        }

        lock (SyncRoot)
        {
            List<InventorySlot> snapshot = CloneSlots();
            string? error = TryAddInternal(stack.Clone(), registry);
            if (error is not null)
            {
                RestoreSlots(snapshot);
                return InventoryOperationResult.Failure(error);
            }

            return InventoryOperationResult.Success(stack.Quantity);
        }
    }

    public InventoryOperationResult TryRemove(string itemId, int quantity, ItemDefinitionRegistry registry, ProductItemMetadata? productMetadata = null)
    {
        if (registry == null)
        {
            throw new ArgumentNullException(nameof(registry));
        }

        if (!StableId.IsValid(itemId))
        {
            throw new ArgumentException("Item ID must be a stable ID.", nameof(itemId));
        }

        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity));
        }

        lock (SyncRoot)
        {
            List<InventorySlot> snapshot = CloneSlots();
            string? error = TryRemoveInternal(itemId, quantity, productMetadata, out _);
            if (error is not null)
            {
                RestoreSlots(snapshot);
                return InventoryOperationResult.Failure(error);
            }

            return InventoryOperationResult.Success(quantity);
        }
    }

    public bool TrySplitSlot(int slotIndex, int quantity, out ItemStack? splitStack)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity));
        }

        lock (SyncRoot)
        {
            splitStack = null;
            InventorySlot slot = GetSlotRequired(slotIndex);
            if (slot.Stack is null || slot.Stack.Quantity <= quantity)
            {
                return false;
            }

            slot.Stack.Quantity -= quantity;
            splitStack = slot.Stack.CloneWithQuantity(quantity);
            return true;
        }
    }

    public InventoryOperationResult TryMergeSlots(int sourceSlotIndex, int targetSlotIndex, ItemDefinitionRegistry registry)
    {
        if (registry == null)
        {
            throw new ArgumentNullException(nameof(registry));
        }

        lock (SyncRoot)
        {
            InventorySlot source = GetSlotRequired(sourceSlotIndex);
            InventorySlot target = GetSlotRequired(targetSlotIndex);

            if (source.Stack is null)
            {
                return InventoryOperationResult.Failure("Source slot is empty.");
            }

            if (target.Stack is null)
            {
                target.Stack = source.Stack;
                source.Stack = null;
                return InventoryOperationResult.Success(target.Stack.Quantity);
            }

            if (!target.Stack.CanStackWith(source.Stack))
            {
                return InventoryOperationResult.Failure("Stacks are not compatible.");
            }

            int stackLimit = GetEffectiveStackLimit(registry.GetRequired(target.Stack.ItemId));
            int available = stackLimit - target.Stack.Quantity;
            if (available <= 0)
            {
                return InventoryOperationResult.Failure("Target stack is full.");
            }

            int moved = Math.Min(available, source.Stack.Quantity);
            target.Stack.Quantity += moved;
            source.Stack.Quantity -= moved;
            if (source.Stack.Quantity == 0)
            {
                source.Stack = null;
            }

            return InventoryOperationResult.Success(moved);
        }
    }

    public int CountItem(string itemId, ProductItemMetadata? productMetadata = null)
    {
        if (!StableId.IsValid(itemId))
        {
            throw new ArgumentException("Item ID must be a stable ID.", nameof(itemId));
        }

        lock (SyncRoot)
        {
            return slots
                .Where(slot => slot.Stack is not null
                    && slot.Stack.ItemId == itemId
                    && (productMetadata is null || Equals(slot.Stack.ProductMetadata, productMetadata)))
                .Sum(slot => slot.Stack!.Quantity);
        }
    }

    internal string? TryAddInternal(ItemStack stack, ItemDefinitionRegistry registry)
    {
        ItemDefinition definition = registry.GetRequired(stack.ItemId);
        if (!Filter.Accepts(stack, definition))
        {
            return $"Container '{ContainerId}' does not accept item '{stack.ItemId}'.";
        }

        int remaining = stack.Quantity;
        int stackLimit = GetEffectiveStackLimit(definition);

        foreach (InventorySlot slot in slots)
        {
            if (slot.Stack is null || !slot.Stack.CanStackWith(stack))
            {
                continue;
            }

            int available = stackLimit - slot.Stack.Quantity;
            if (available <= 0)
            {
                continue;
            }

            int moved = Math.Min(available, remaining);
            slot.Stack.Quantity += moved;
            remaining -= moved;
            if (remaining == 0)
            {
                return null;
            }
        }

        foreach (InventorySlot slot in slots)
        {
            if (slot.Stack is not null)
            {
                continue;
            }

            int moved = Math.Min(stackLimit, remaining);
            slot.Stack = stack.CloneWithQuantity(moved);
            remaining -= moved;
            if (remaining == 0)
            {
                return null;
            }
        }

        return $"Container '{ContainerId}' does not have enough free space.";
    }

    internal string? TryRemoveInternal(
        string itemId,
        int quantity,
        ProductItemMetadata? productMetadata,
        out ItemStack? removedStack)
    {
        removedStack = null;

        int available = CountMatchingUnsafe(itemId, productMetadata);
        if (available < quantity)
        {
            return $"Container '{ContainerId}' only has {available} of '{itemId}'.";
        }

        int remaining = quantity;
        ProductItemMetadata? capturedProductMetadata = productMetadata?.Clone();
        IReadOnlyDictionary<string, string>? capturedMetadata = null;

        foreach (InventorySlot slot in slots)
        {
            if (remaining == 0 || slot.Stack is null || slot.Stack.ItemId != itemId)
            {
                continue;
            }

            if (productMetadata is not null && !Equals(slot.Stack.ProductMetadata, productMetadata))
            {
                continue;
            }

            capturedProductMetadata ??= slot.Stack.ProductMetadata?.Clone();
            capturedMetadata ??= slot.Stack.Metadata;

            int moved = Math.Min(slot.Stack.Quantity, remaining);
            slot.Stack.Quantity -= moved;
            remaining -= moved;

            if (slot.Stack.Quantity == 0)
            {
                slot.Stack = null;
            }
        }

        removedStack = new ItemStack(itemId, quantity, capturedProductMetadata, capturedMetadata);
        return null;
    }

    internal List<InventorySlot> CloneSlots()
    {
        return slots.Select(slot => slot.Clone()).ToList();
    }

    internal void RestoreSlots(IReadOnlyList<InventorySlot> snapshot)
    {
        if (snapshot.Count != slots.Count)
        {
            throw new InvalidOperationException("Snapshot slot count does not match container slot count.");
        }

        for (int i = 0; i < snapshot.Count; i++)
        {
            slots[i].Stack = snapshot[i].Stack?.Clone();
        }
    }

    private InventorySlot GetSlotRequired(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= slots.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(slotIndex));
        }

        return slots[slotIndex];
    }

    private int GetEffectiveStackLimit(ItemDefinition definition)
    {
        return SlotStackLimitOverride.HasValue
            ? Math.Min(definition.StackLimit, SlotStackLimitOverride.Value)
            : definition.StackLimit;
    }

    private int CountMatchingUnsafe(string itemId, ProductItemMetadata? productMetadata)
    {
        return slots
            .Where(slot => slot.Stack is not null
                && slot.Stack.ItemId == itemId
                && (productMetadata is null || Equals(slot.Stack.ProductMetadata, productMetadata)))
            .Sum(slot => slot.Stack!.Quantity);
    }
}
