using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using NeonHarbor.Core.Inventory;
using NeonHarbor.Gameplay.Economy;
using NeonHarbor.Gameplay.Shared;

namespace NeonHarbor.Gameplay.Debug
{
    public sealed class DebugCommandState
    {
        private readonly Dictionary<string, int> _items = new Dictionary<string, int>(StringComparer.Ordinal);
        private readonly List<DebugProductStack> _products = new List<DebugProductStack>();
        private readonly HashSet<string> _activeEffects = new HashSet<string>(StringComparer.Ordinal);
        private readonly Dictionary<string, DebugCustomerState> _customers = new Dictionary<string, DebugCustomerState>(StringComparer.Ordinal);
        private readonly List<DebugGeneratedOrder> _orders = new List<DebugGeneratedOrder>();
        private readonly HashSet<string> _ownedProperties = new HashSet<string>(StringComparer.Ordinal);
        private readonly HashSet<string> _ownedVehicles = new HashSet<string>(StringComparer.Ordinal);
        private readonly HashSet<string> _savedSlots = new HashSet<string>(StringComparer.Ordinal);

        public DebugCommandState(MoneyWallet? wallet = null)
        {
            Wallet = wallet ?? new MoneyWallet();
        }

        public MoneyWallet Wallet { get; }
        public string RankId { get; private set; } = "rank.drifter_1";
        public int WantedLevel { get; private set; }
        public string WeatherId { get; private set; } = "weather.clear";
        public int DataReloadCount { get; private set; }
        public string? LastLoadedSlot { get; private set; }

        public IReadOnlyDictionary<string, int> Items => new ReadOnlyDictionary<string, int>(_items);
        public IReadOnlyList<DebugProductStack> Products => new ReadOnlyCollection<DebugProductStack>(_products);
        public IReadOnlyCollection<string> ActiveEffects => new ReadOnlyCollection<string>(new List<string>(_activeEffects));
        public IReadOnlyDictionary<string, DebugCustomerState> Customers => new ReadOnlyDictionary<string, DebugCustomerState>(_customers);
        public IReadOnlyList<DebugGeneratedOrder> Orders => new ReadOnlyCollection<DebugGeneratedOrder>(_orders);
        public IReadOnlyCollection<string> OwnedProperties => new ReadOnlyCollection<string>(new List<string>(_ownedProperties));
        public IReadOnlyCollection<string> OwnedVehicles => new ReadOnlyCollection<string>(new List<string>(_ownedVehicles));
        public IReadOnlyCollection<string> SavedSlots => new ReadOnlyCollection<string>(new List<string>(_savedSlots));

        public int AddItem(string itemId, int quantity)
        {
            itemId = StableId.Require(itemId, "itemId");
            if (quantity <= 0)
            {
                throw new ArgumentOutOfRangeException("quantity", "Quantity must be positive.");
            }

            int current;
            _items.TryGetValue(itemId, out current);
            _items[itemId] = checked(current + quantity);
            return _items[itemId];
        }

        public DebugProductStack SpawnProduct(string productId, QualityTier quality, int quantity)
        {
            productId = StableId.Require(productId, "productId");
            if (quantity <= 0)
            {
                throw new ArgumentOutOfRangeException("quantity", "Quantity must be positive.");
            }

            var stack = new DebugProductStack(productId, quality, quantity);
            _products.Add(stack);
            return stack;
        }

        public void ApplyEffect(string effectId)
        {
            _activeEffects.Add(StableId.Require(effectId, "effectId"));
        }

        public void SetRank(string rankId)
        {
            RankId = StableId.Require(rankId, "rankId");
        }

        public DebugCustomerState UnlockCustomer(string customerId)
        {
            DebugCustomerState customer = GetOrCreateCustomer(customerId);
            customer.IsUnlocked = true;
            return customer;
        }

        public DebugCustomerState SetRelationship(string customerId, double value)
        {
            DebugCustomerState customer = GetOrCreateCustomer(customerId);
            customer.Relationship = Math.Max(0.0, Math.Min(1.0, value));
            return customer;
        }

        public DebugGeneratedOrder GenerateOrder(string customerId)
        {
            DebugCustomerState customer = UnlockCustomer(customerId);
            string orderId = customer.CustomerId + ".debug_order." + (_orders.Count + 1).ToString("D4");
            var order = new DebugGeneratedOrder(orderId, customer.CustomerId, _orders.Count + 1);
            _orders.Add(order);
            return order;
        }

        public void SetWantedLevel(int level)
        {
            if (level < 0)
            {
                throw new ArgumentOutOfRangeException("level", "Wanted level must not be negative.");
            }

            WantedLevel = level;
        }

        public void SetWeather(string weatherId)
        {
            WeatherId = StableId.Require(weatherId, "weatherId");
        }

        public bool BuyProperty(string propertyId)
        {
            return _ownedProperties.Add(StableId.Require(propertyId, "propertyId"));
        }

        public bool BuyVehicle(string vehicleId)
        {
            return _ownedVehicles.Add(StableId.Require(vehicleId, "vehicleId"));
        }

        public void SaveSlot(string slot)
        {
            _savedSlots.Add(StableId.Require(slot, "slot"));
        }

        public bool LoadSlot(string slot)
        {
            slot = StableId.Require(slot, "slot");
            LastLoadedSlot = slot;
            return _savedSlots.Contains(slot);
        }

        public int ReloadData()
        {
            DataReloadCount++;
            return DataReloadCount;
        }

        private DebugCustomerState GetOrCreateCustomer(string customerId)
        {
            customerId = StableId.Require(customerId, "customerId");
            DebugCustomerState? customer;
            if (!_customers.TryGetValue(customerId, out customer))
            {
                customer = new DebugCustomerState(customerId);
                _customers.Add(customerId, customer);
            }

            return customer;
        }
    }

    public sealed class DebugCommandCallbacks
    {
        public Func<string, DebugCommandResult>? Save { get; set; }
        public Func<string, DebugCommandResult>? Load { get; set; }
        public Func<DebugCommandResult>? ReloadData { get; set; }
    }

    public sealed class DebugCustomerState
    {
        public DebugCustomerState(string customerId)
        {
            CustomerId = StableId.Require(customerId, "customerId");
        }

        public string CustomerId { get; }
        public bool IsUnlocked { get; set; }
        public double Relationship { get; set; }
    }

    public sealed class DebugProductStack
    {
        public DebugProductStack(string productId, QualityTier quality, int quantity)
        {
            ProductId = StableId.Require(productId, "productId");
            Quality = quality;
            Quantity = quantity;
        }

        public string ProductId { get; }
        public QualityTier Quality { get; }
        public int Quantity { get; }
    }

    public sealed class DebugGeneratedOrder
    {
        public DebugGeneratedOrder(string orderId, string customerId, int sequence)
        {
            OrderId = StableId.Require(orderId, "orderId");
            CustomerId = StableId.Require(customerId, "customerId");
            Sequence = sequence;
        }

        public string OrderId { get; }
        public string CustomerId { get; }
        public int Sequence { get; }
    }
}
