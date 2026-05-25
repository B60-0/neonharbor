namespace NeonHarbor.UI.BusinessLedger
{
    public sealed class BusinessLedgerEntrySource
    {
        public string BusinessId { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string DistrictId { get; set; } = string.Empty;
        public int PurchasePrice { get; set; }
        public int BuildableSize { get; set; }
        public int EmployeeCapacity { get; set; }
        public int MaxLaunderingAmount { get; set; }
        public bool IsPurchased { get; set; }
        public string StorageContainerId { get; set; } = string.Empty;
        public int QueuedAmount { get; set; }
        public int ReadyAmount { get; set; }
        public int InProcessAmount { get; set; }
        public long? NextReadyAtWorldMinute { get; set; }
    }
}
