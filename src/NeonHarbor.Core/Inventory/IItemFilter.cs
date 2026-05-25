using System;
using System.Collections.Generic;
using System.Linq;
using NeonHarbor.Core.Contracts;

namespace NeonHarbor.Core.Inventory;

public interface IItemFilter
{
    bool Accepts(ItemStack stack, ItemDefinition definition);
}

public sealed class AcceptAllItemFilter : IItemFilter
{
    public static readonly AcceptAllItemFilter Instance = new();

    private AcceptAllItemFilter()
    {
    }

    public bool Accepts(ItemStack stack, ItemDefinition definition)
    {
        return true;
    }
}

public sealed class ItemCategoryFilter : IItemFilter
{
    private readonly HashSet<ItemCategory> acceptedCategories;

    public ItemCategoryFilter(IEnumerable<ItemCategory> acceptedCategories)
    {
        if (acceptedCategories == null)
        {
            throw new ArgumentNullException(nameof(acceptedCategories));
        }

        this.acceptedCategories = acceptedCategories.ToHashSet();
    }

    public bool Accepts(ItemStack stack, ItemDefinition definition)
    {
        return acceptedCategories.Contains(definition.Category);
    }
}

public sealed class ItemIdFilter : IItemFilter
{
    private readonly HashSet<string> acceptedItemIds;

    public ItemIdFilter(IEnumerable<string> acceptedItemIds)
    {
        if (acceptedItemIds == null)
        {
            throw new ArgumentNullException(nameof(acceptedItemIds));
        }

        this.acceptedItemIds = acceptedItemIds.ToHashSet(StringComparer.Ordinal);
        if (this.acceptedItemIds.Any(itemId => !StableId.IsValid(itemId)))
        {
            throw new ArgumentException("Accepted item IDs must be stable IDs.", nameof(acceptedItemIds));
        }
    }

    public bool Accepts(ItemStack stack, ItemDefinition definition)
    {
        return acceptedItemIds.Contains(stack.ItemId);
    }
}
