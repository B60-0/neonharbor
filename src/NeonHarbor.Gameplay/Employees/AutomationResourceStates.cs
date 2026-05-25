using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using NeonHarbor.Core.Contracts;

namespace NeonHarbor.Gameplay.Employees
{
    public enum AutomationStationKind
    {
        GrowPod,
        DryingRack,
        SporeBed,
        MixingStation,
        ProcessorStation
    }

    public sealed class AutomationContainerState
    {
        private readonly Dictionary<string, int> _items = new(StringComparer.Ordinal);

        public AutomationContainerState(string containerId, string propertyId, int capacity)
        {
            if (capacity <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(capacity), "Container capacity must be positive.");
            }

            ContainerId = new StableId(containerId).Value;
            PropertyId = new StableId(propertyId).Value;
            Capacity = capacity;
        }

        public string ContainerId { get; }
        public string PropertyId { get; }
        public int Capacity { get; }
        public int TotalQuantity => _items.Values.Sum();
        public IReadOnlyDictionary<string, int> Items => new ReadOnlyDictionary<string, int>(_items);

        public int GetQuantity(string itemId)
        {
            itemId = new StableId(itemId).Value;
            return _items.TryGetValue(itemId, out int quantity) ? quantity : 0;
        }

        public int GetAvailableSpace() => Math.Max(0, Capacity - TotalQuantity);

        public bool CanAdd(string itemId, int quantity)
        {
            _ = new StableId(itemId);
            return quantity > 0 && GetAvailableSpace() >= quantity;
        }

        public bool CanRemove(string itemId, int quantity)
        {
            return quantity > 0 && GetQuantity(itemId) >= quantity;
        }

        public void Add(string itemId, int quantity)
        {
            itemId = new StableId(itemId).Value;
            if (!CanAdd(itemId, quantity))
            {
                throw new InvalidOperationException("Container does not have enough free space.");
            }

            _items[itemId] = GetQuantity(itemId) + quantity;
        }

        public void Remove(string itemId, int quantity)
        {
            itemId = new StableId(itemId).Value;
            if (!CanRemove(itemId, quantity))
            {
                throw new InvalidOperationException("Container does not have enough matching items.");
            }

            int remaining = _items[itemId] - quantity;
            if (remaining == 0)
            {
                _items.Remove(itemId);
            }
            else
            {
                _items[itemId] = remaining;
            }
        }
    }

    public sealed class AutomationStationState
    {
        public AutomationStationState(
            string stationId,
            string propertyId,
            AutomationStationKind kind,
            string requiredInputItemId,
            string outputItemId,
            int inputCapacity = 5,
            int outputCapacity = 5,
            int requiredInputQuantity = 1,
            int outputQuantityPerOperation = 1)
        {
            if (inputCapacity <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(inputCapacity));
            }

            if (outputCapacity <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(outputCapacity));
            }

            if (requiredInputQuantity <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(requiredInputQuantity));
            }

            if (outputQuantityPerOperation <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(outputQuantityPerOperation));
            }

            StationId = new StableId(stationId).Value;
            PropertyId = new StableId(propertyId).Value;
            Kind = kind;
            RequiredInputItemId = new StableId(requiredInputItemId).Value;
            OutputItemId = new StableId(outputItemId).Value;
            InputCapacity = inputCapacity;
            OutputCapacity = outputCapacity;
            RequiredInputQuantity = requiredInputQuantity;
            OutputQuantityPerOperation = outputQuantityPerOperation;
        }

        public string StationId { get; }
        public string PropertyId { get; }
        public AutomationStationKind Kind { get; }
        public string RequiredInputItemId { get; }
        public string OutputItemId { get; }
        public int InputCapacity { get; }
        public int OutputCapacity { get; }
        public int RequiredInputQuantity { get; }
        public int OutputQuantityPerOperation { get; }
        public int InputQuantity { get; private set; }
        public int OutputQuantity { get; private set; }

        public bool HasRequiredInput => InputQuantity >= RequiredInputQuantity;
        public bool HasOutputSpace => OutputQuantity + OutputQuantityPerOperation <= OutputCapacity;

        public int GetInputSpaceFor(string itemId)
        {
            itemId = new StableId(itemId).Value;
            return itemId == RequiredInputItemId ? Math.Max(0, InputCapacity - InputQuantity) : 0;
        }

        public int GetOutputQuantityFor(string itemId)
        {
            itemId = new StableId(itemId).Value;
            return itemId == OutputItemId ? OutputQuantity : 0;
        }

        public void AddInput(string itemId, int quantity)
        {
            itemId = new StableId(itemId).Value;
            if (itemId != RequiredInputItemId || quantity <= 0 || InputQuantity + quantity > InputCapacity)
            {
                throw new InvalidOperationException("Station input cannot accept that transfer.");
            }

            InputQuantity += quantity;
        }

        public void RemoveOutput(string itemId, int quantity)
        {
            itemId = new StableId(itemId).Value;
            if (itemId != OutputItemId || quantity <= 0 || OutputQuantity < quantity)
            {
                throw new InvalidOperationException("Station output does not contain that transfer.");
            }

            OutputQuantity -= quantity;
        }

        public void SeedInput(int quantity)
        {
            if (quantity < 0 || quantity > InputCapacity)
            {
                throw new ArgumentOutOfRangeException(nameof(quantity));
            }

            InputQuantity = quantity;
        }

        public void SeedOutput(int quantity)
        {
            if (quantity < 0 || quantity > OutputCapacity)
            {
                throw new ArgumentOutOfRangeException(nameof(quantity));
            }

            OutputQuantity = quantity;
        }

        public void Operate()
        {
            if (!HasRequiredInput)
            {
                throw new InvalidOperationException("Station is missing required input.");
            }

            if (!HasOutputSpace)
            {
                throw new InvalidOperationException("Station output is full.");
            }

            InputQuantity -= RequiredInputQuantity;
            OutputQuantity += OutputQuantityPerOperation;
        }
    }

    public sealed class AutomationPropertyState
    {
        public AutomationPropertyState(string propertyId, int bedSlots = 0, int lockerSlots = 0, int dumpsterCapacity = 0)
        {
            if (bedSlots < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(bedSlots));
            }

            if (lockerSlots < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(lockerSlots));
            }

            if (dumpsterCapacity < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(dumpsterCapacity));
            }

            PropertyId = new StableId(propertyId).Value;
            BedSlots = bedSlots;
            LockerSlots = lockerSlots;
            DumpsterCapacity = dumpsterCapacity;
        }

        public string PropertyId { get; }
        public int BedSlots { get; private set; }
        public int LockerSlots { get; private set; }
        public int TrashQuantity { get; private set; }
        public int DumpsterCapacity { get; private set; }
        public int DumpsterQuantity { get; private set; }
        public int AccommodationSlots => BedSlots + LockerSlots;
        public int DumpsterSpace => Math.Max(0, DumpsterCapacity - DumpsterQuantity);

        public void SetAccommodation(int bedSlots, int lockerSlots)
        {
            if (bedSlots < 0 || lockerSlots < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(bedSlots), "Accommodation counts cannot be negative.");
            }

            BedSlots = bedSlots;
            LockerSlots = lockerSlots;
        }

        public void AddTrash(int quantity)
        {
            if (quantity <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(quantity));
            }

            TrashQuantity += quantity;
        }

        public void SetDumpsterCapacity(int capacity)
        {
            if (capacity < 0 || capacity < DumpsterQuantity)
            {
                throw new ArgumentOutOfRangeException(nameof(capacity));
            }

            DumpsterCapacity = capacity;
        }

        public void CollectTrashToDumpster(int quantity)
        {
            if (quantity <= 0 || TrashQuantity < quantity || DumpsterQuantity + quantity > DumpsterCapacity)
            {
                throw new InvalidOperationException("Trash cannot be moved to the dumpster.");
            }

            TrashQuantity -= quantity;
            DumpsterQuantity += quantity;
        }
    }
}
