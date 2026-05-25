using System;
using System.Collections.Generic;
using System.Linq;
using NeonHarbor.Core.Contracts;

namespace NeonHarbor.Core.Inventory;

public sealed class ItemStack
{
    public ItemStack(
        string itemId,
        int quantity,
        ProductItemMetadata? productMetadata = null,
        IReadOnlyDictionary<string, string>? metadata = null)
    {
        if (!StableId.IsValid(itemId))
        {
            throw new ArgumentException("Item ID must be a stable ID.", nameof(itemId));
        }

        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be positive.");
        }

        ItemId = itemId;
        Quantity = quantity;
        ProductMetadata = productMetadata?.Clone();
        Metadata = metadata is null
            ? new Dictionary<string, string>(StringComparer.Ordinal)
            : new Dictionary<string, string>(metadata, StringComparer.Ordinal);
    }

    public string ItemId { get; }

    public int Quantity { get; internal set; }

    public ProductItemMetadata? ProductMetadata { get; }

    public IReadOnlyDictionary<string, string> Metadata { get; }

    public bool CanStackWith(ItemStack other)
    {
        if (other == null)
        {
            throw new ArgumentNullException(nameof(other));
        }

        return ItemId == other.ItemId
            && Equals(ProductMetadata, other.ProductMetadata)
            && Metadata.Count == other.Metadata.Count
            && Metadata.All(pair =>
                other.Metadata.TryGetValue(pair.Key, out string? value)
                && string.Equals(pair.Value, value, StringComparison.Ordinal));
    }

    public ItemStack Clone()
    {
        return new ItemStack(ItemId, Quantity, ProductMetadata, Metadata);
    }

    public ItemStack CloneWithQuantity(int quantity)
    {
        return new ItemStack(ItemId, quantity, ProductMetadata, Metadata);
    }
}
