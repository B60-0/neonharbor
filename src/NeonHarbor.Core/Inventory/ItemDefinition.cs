using System;
using NeonHarbor.Core.Contracts;

namespace NeonHarbor.Core.Inventory;

public sealed class ItemDefinition
{
    public ItemDefinition(string id, string displayName, ItemCategory category, int stackLimit)
    {
        if (!StableId.IsValid(id))
        {
            throw new ArgumentException("Item definition IDs must be stable IDs.", nameof(id));
        }

        if (string.IsNullOrWhiteSpace(displayName))
        {
            throw new ArgumentException("Display name is required.", nameof(displayName));
        }

        if (stackLimit <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(stackLimit), "Stack limit must be positive.");
        }

        Id = id;
        DisplayName = displayName;
        Category = category;
        StackLimit = stackLimit;
    }

    public string Id { get; }

    public string DisplayName { get; }

    public ItemCategory Category { get; }

    public int StackLimit { get; }
}
