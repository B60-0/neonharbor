using System;
using NeonHarbor.Gameplay.Shared;

namespace NeonHarbor.Gameplay.Brokers
{
    public sealed class BrokerDefinition
    {
        public BrokerDefinition(
            string brokerId,
            string displayName,
            string districtId,
            int hireCost,
            decimal revenueCutRate,
            int inventorySlots,
            int customerCap)
        {
            BrokerId = StableId.Require(brokerId, nameof(brokerId));
            DisplayName = string.IsNullOrWhiteSpace(displayName)
                ? throw new ArgumentException("Display name is required.", nameof(displayName))
                : displayName;
            DistrictId = StableId.Require(districtId, nameof(districtId));

            if (hireCost < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(hireCost), "Hire cost cannot be negative.");
            }

            if (revenueCutRate < 0m || revenueCutRate >= 1m)
            {
                throw new ArgumentOutOfRangeException(nameof(revenueCutRate), "Revenue cut must be between 0 and less than 1.");
            }

            if (inventorySlots <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(inventorySlots), "Inventory slots must be positive.");
            }

            if (customerCap <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(customerCap), "Customer cap must be positive.");
            }

            HireCost = hireCost;
            RevenueCutRate = revenueCutRate;
            InventorySlots = inventorySlots;
            CustomerCap = customerCap;
        }

        public string BrokerId { get; }

        public string DisplayName { get; }

        public string DistrictId { get; }

        public int HireCost { get; }

        public decimal RevenueCutRate { get; }

        public int InventorySlots { get; }

        public int CustomerCap { get; }
    }
}
