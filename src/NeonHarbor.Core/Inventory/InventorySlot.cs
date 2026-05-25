using System;

namespace NeonHarbor.Core.Inventory;

public sealed class InventorySlot
{
    public InventorySlot(int index, ItemStack? stack = null)
    {
        if (index < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(index));
        }

        Index = index;
        Stack = stack?.Clone();
    }

    public int Index { get; }

    public ItemStack? Stack { get; internal set; }

    public bool IsEmpty => Stack is null;

    public InventorySlot Clone()
    {
        return new InventorySlot(Index, Stack);
    }
}
