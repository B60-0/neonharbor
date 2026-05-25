namespace NeonHarbor.UI.BusinessLedger
{
    public sealed class BusinessLedgerEntryViewModel
    {
        public string BusinessId { get; init; } = string.Empty;
        public string DisplayName { get; init; } = string.Empty;
        public string DistrictId { get; init; } = string.Empty;
        public int PurchasePrice { get; init; }
        public int BuildableSize { get; init; }
        public int EmployeeCapacity { get; init; }
        public int MaxLaunderingAmount { get; init; }
        public int QueuedAmount { get; init; }
        public int ReadyAmount { get; init; }
        public int InProcessAmount { get; init; }
        public int CapacityRemaining { get; init; }
        public int MinutesUntilReady { get; init; }
        public string StorageContainerId { get; init; } = string.Empty;
        public BusinessLedgerStatus Status { get; init; }
        public string StatusText { get; init; } = string.Empty;
        public string PrimaryActionText { get; init; } = string.Empty;

        public bool HasStorageArea
        {
            get { return BuildableSize > 0 && !string.IsNullOrWhiteSpace(StorageContainerId); }
        }

        public bool SupportsEmployees
        {
            get { return EmployeeCapacity > 0; }
        }
    }
}
