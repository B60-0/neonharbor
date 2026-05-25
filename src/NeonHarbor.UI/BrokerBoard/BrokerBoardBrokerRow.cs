namespace NeonHarbor.UI.BrokerBoard
{
    public sealed class BrokerBoardBrokerRow
    {
        public BrokerBoardBrokerRow(
            string brokerId,
            string displayName,
            string districtId,
            bool isHired,
            int hireCost,
            int assignedCustomers,
            int customerCap,
            int inventoryUnits,
            int inventorySlotsUsed,
            int inventorySlotCap,
            int storedCash)
        {
            BrokerId = brokerId;
            DisplayName = displayName;
            DistrictId = districtId;
            IsHired = isHired;
            HireCost = hireCost;
            AssignedCustomers = assignedCustomers;
            CustomerCap = customerCap;
            InventoryUnits = inventoryUnits;
            InventorySlotsUsed = inventorySlotsUsed;
            InventorySlotCap = inventorySlotCap;
            StoredCash = storedCash;
        }

        public string BrokerId { get; }

        public string DisplayName { get; }

        public string DistrictId { get; }

        public bool IsHired { get; }

        public int HireCost { get; }

        public int AssignedCustomers { get; }

        public int CustomerCap { get; }

        public int InventoryUnits { get; }

        public int InventorySlotsUsed { get; }

        public int InventorySlotCap { get; }

        public int StoredCash { get; }
    }
}
