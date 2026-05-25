using System;
using System.Collections.Generic;
using NeonHarbor.Gameplay.Shared;

namespace NeonHarbor.Gameplay.Vehicles
{
    public sealed class VehicleCargoStack
    {
        public VehicleCargoStack(string stackId, string itemId, int quantity)
        {
            StackId = string.IsNullOrWhiteSpace(stackId) ? Guid.NewGuid().ToString("N") : stackId;
            ItemId = StableId.Require(itemId, nameof(itemId));
            if (quantity <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be positive.");
            }

            Quantity = quantity;
        }

        public string StackId { get; }
        public string ItemId { get; }
        public int Quantity { get; private set; }

        internal void Add(int quantity)
        {
            if (quantity <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be positive.");
            }

            long total = (long)Quantity + quantity;
            if (total > int.MaxValue)
            {
                throw new OverflowException("Cargo stack quantity exceeds Int32.MaxValue.");
            }

            Quantity = (int)total;
        }

        internal void Remove(int quantity)
        {
            if (quantity <= 0 || quantity > Quantity)
            {
                throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be positive and no larger than the stack.");
            }

            Quantity -= quantity;
        }

        public VehicleCargoStackSnapshot ToSnapshot(string slotId)
        {
            return new VehicleCargoStackSnapshot
            {
                StackId = StackId,
                SlotId = slotId,
                ItemId = ItemId,
                Quantity = Quantity
            };
        }
    }

    public sealed class VehicleCargoStackSnapshot
    {
        public string StackId { get; set; } = string.Empty;
        public string SlotId { get; set; } = string.Empty;
        public string ItemId { get; set; } = string.Empty;
        public int Quantity { get; set; }
    }

    public sealed class VehicleCargoResult
    {
        private VehicleCargoResult(bool success, string error)
        {
            Success = success;
            Error = error;
        }

        public bool Success { get; }
        public string Error { get; }

        public static VehicleCargoResult Ok()
        {
            return new VehicleCargoResult(true, string.Empty);
        }

        public static VehicleCargoResult Fail(string error)
        {
            if (string.IsNullOrWhiteSpace(error))
            {
                throw new ArgumentException("Failure results require an error.", nameof(error));
            }

            return new VehicleCargoResult(false, error);
        }
    }

    public sealed class VehicleTrunkInventory
    {
        private readonly List<VehicleCargoStack> _stacks = new List<VehicleCargoStack>();

        public VehicleTrunkInventory(string containerId, int slotCount)
        {
            ContainerId = StableId.Require(containerId, nameof(containerId));
            if (slotCount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(slotCount), "Slot count must be positive.");
            }

            SlotCount = slotCount;
        }

        public string ContainerId { get; }
        public int SlotCount { get; }
        public IReadOnlyList<VehicleCargoStack> Stacks
        {
            get { return _stacks; }
        }

        public VehicleCargoResult Add(string itemId, int quantity)
        {
            if (quantity <= 0)
            {
                return VehicleCargoResult.Fail("quantity_must_be_positive");
            }

            string stableItemId;
            try
            {
                stableItemId = StableId.Require(itemId, nameof(itemId));
            }
            catch (ArgumentException)
            {
                return VehicleCargoResult.Fail("invalid_item_id");
            }

            VehicleCargoStack? existing = FindStack(stableItemId);
            if (existing != null)
            {
                existing.Add(quantity);
                return VehicleCargoResult.Ok();
            }

            if (_stacks.Count >= SlotCount)
            {
                return VehicleCargoResult.Fail("trunk_full");
            }

            _stacks.Add(new VehicleCargoStack(CreateStackId(stableItemId), stableItemId, quantity));
            return VehicleCargoResult.Ok();
        }

        public VehicleCargoResult Remove(string itemId, int quantity)
        {
            if (quantity <= 0)
            {
                return VehicleCargoResult.Fail("quantity_must_be_positive");
            }

            VehicleCargoStack? existing = FindStack(itemId);
            if (existing == null || existing.Quantity < quantity)
            {
                return VehicleCargoResult.Fail("insufficient_cargo");
            }

            existing.Remove(quantity);
            if (existing.Quantity == 0)
            {
                _stacks.Remove(existing);
            }

            return VehicleCargoResult.Ok();
        }

        public VehicleCargoResult TransferTo(VehicleTrunkInventory destination, string itemId, int quantity)
        {
            if (destination == null)
            {
                throw new ArgumentNullException(nameof(destination));
            }

            VehicleCargoStack? existing = FindStack(itemId);
            if (existing == null || existing.Quantity < quantity)
            {
                return VehicleCargoResult.Fail("insufficient_cargo");
            }

            VehicleCargoResult canAdd = destination.CanAdd(itemId, quantity);
            if (!canAdd.Success)
            {
                return canAdd;
            }

            VehicleCargoResult removed = Remove(itemId, quantity);
            if (!removed.Success)
            {
                return removed;
            }

            VehicleCargoResult added = destination.Add(itemId, quantity);
            if (!added.Success)
            {
                Add(itemId, quantity);
            }

            return added;
        }

        public VehicleCargoResult CanAdd(string itemId, int quantity)
        {
            if (quantity <= 0)
            {
                return VehicleCargoResult.Fail("quantity_must_be_positive");
            }

            string stableItemId;
            try
            {
                stableItemId = StableId.Require(itemId, nameof(itemId));
            }
            catch (ArgumentException)
            {
                return VehicleCargoResult.Fail("invalid_item_id");
            }

            if (FindStack(stableItemId) != null || _stacks.Count < SlotCount)
            {
                return VehicleCargoResult.Ok();
            }

            return VehicleCargoResult.Fail("trunk_full");
        }

        public VehicleTrunkInventorySnapshot ToSnapshot()
        {
            var snapshot = new VehicleTrunkInventorySnapshot
            {
                ContainerId = ContainerId,
                SlotCount = SlotCount
            };

            for (int index = 0; index < _stacks.Count; index++)
            {
                snapshot.Stacks.Add(_stacks[index].ToSnapshot("slot_" + index));
            }

            return snapshot;
        }

        public static VehicleTrunkInventory FromSnapshot(VehicleTrunkInventorySnapshot snapshot)
        {
            if (snapshot == null)
            {
                throw new ArgumentNullException(nameof(snapshot));
            }

            var inventory = new VehicleTrunkInventory(snapshot.ContainerId, snapshot.SlotCount);
            foreach (VehicleCargoStackSnapshot stack in snapshot.Stacks)
            {
                if (string.IsNullOrWhiteSpace(stack.ItemId) || stack.Quantity <= 0)
                {
                    continue;
                }

                inventory._stacks.Add(new VehicleCargoStack(stack.StackId, stack.ItemId, stack.Quantity));
            }

            return inventory;
        }

        private VehicleCargoStack? FindStack(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return null;
            }

            for (int index = 0; index < _stacks.Count; index++)
            {
                if (string.Equals(_stacks[index].ItemId, itemId, StringComparison.Ordinal))
                {
                    return _stacks[index];
                }
            }

            return null;
        }

        private string CreateStackId(string itemId)
        {
            return ContainerId + "_stack_" + itemId.Replace('.', '_');
        }
    }

    public sealed class VehicleTrunkInventorySnapshot
    {
        public string ContainerId { get; set; } = string.Empty;
        public int SlotCount { get; set; }
        public List<VehicleCargoStackSnapshot> Stacks { get; set; } = new List<VehicleCargoStackSnapshot>();
    }
}
