using System.Collections.Generic;
using System.Linq;

namespace NeonHarbor.UI.BusinessLedger
{
    public sealed class BusinessLedgerViewModel
    {
        public BusinessLedgerViewModel(IEnumerable<BusinessLedgerEntryViewModel> entries)
        {
            Entries = entries?.ToArray() ?? System.Array.Empty<BusinessLedgerEntryViewModel>();
            TotalCapacity = Entries.Sum(entry => entry.MaxLaunderingAmount);
            PurchasedCapacity = Entries
                .Where(entry => entry.Status != BusinessLedgerStatus.AvailableToPurchase)
                .Sum(entry => entry.MaxLaunderingAmount);
            QueuedTotal = Entries.Sum(entry => entry.QueuedAmount);
            ReadyTotal = Entries.Sum(entry => entry.ReadyAmount);
            InProcessTotal = Entries.Sum(entry => entry.InProcessAmount);
        }

        public IReadOnlyList<BusinessLedgerEntryViewModel> Entries { get; }

        public int TotalCapacity { get; }

        public int PurchasedCapacity { get; }

        public int QueuedTotal { get; }

        public int ReadyTotal { get; }

        public int InProcessTotal { get; }
    }
}
