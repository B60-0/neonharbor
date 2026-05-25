using System;
using System.Collections.Generic;
using System.Linq;

namespace NeonHarbor.UI.BusinessLedger
{
    public sealed class BusinessLedgerViewModelFactory
    {
        public BusinessLedgerViewModel Create(IEnumerable<BusinessLedgerEntrySource> sources, long currentWorldMinute)
        {
            if (currentWorldMinute < 0)
            {
                throw new ArgumentOutOfRangeException("currentWorldMinute", "Current world minute must not be negative.");
            }

            BusinessLedgerEntryViewModel[] entries = (sources ?? Array.Empty<BusinessLedgerEntrySource>())
                .Select(source => CreateEntry(source, currentWorldMinute))
                .OrderBy(entry => entry.DisplayName, StringComparer.Ordinal)
                .ToArray();

            return new BusinessLedgerViewModel(entries);
        }

        private static BusinessLedgerEntryViewModel CreateEntry(BusinessLedgerEntrySource source, long currentWorldMinute)
        {
            if (source == null)
            {
                throw new ArgumentNullException("source");
            }

            BusinessLedgerStatus status = GetStatus(source);
            int minutesUntilReady = 0;
            if (source.NextReadyAtWorldMinute.HasValue && source.NextReadyAtWorldMinute.Value > currentWorldMinute)
            {
                minutesUntilReady = (int)Math.Min(int.MaxValue, source.NextReadyAtWorldMinute.Value - currentWorldMinute);
            }

            return new BusinessLedgerEntryViewModel
            {
                BusinessId = source.BusinessId,
                DisplayName = source.DisplayName,
                DistrictId = source.DistrictId,
                PurchasePrice = Math.Max(0, source.PurchasePrice),
                BuildableSize = Math.Max(0, source.BuildableSize),
                EmployeeCapacity = Math.Max(0, source.EmployeeCapacity),
                MaxLaunderingAmount = Math.Max(0, source.MaxLaunderingAmount),
                QueuedAmount = Math.Max(0, source.QueuedAmount),
                ReadyAmount = Math.Max(0, source.ReadyAmount),
                InProcessAmount = Math.Max(0, source.InProcessAmount),
                CapacityRemaining = Math.Max(0, source.MaxLaunderingAmount - source.QueuedAmount),
                MinutesUntilReady = minutesUntilReady,
                StorageContainerId = source.StorageContainerId,
                Status = status,
                StatusText = GetStatusText(status, minutesUntilReady),
                PrimaryActionText = GetPrimaryActionText(status)
            };
        }

        private static BusinessLedgerStatus GetStatus(BusinessLedgerEntrySource source)
        {
            if (!source.IsPurchased)
            {
                return BusinessLedgerStatus.AvailableToPurchase;
            }

            if (source.ReadyAmount > 0)
            {
                return BusinessLedgerStatus.ReadyToCollect;
            }

            if (source.InProcessAmount > 0 || source.QueuedAmount > 0)
            {
                return BusinessLedgerStatus.Processing;
            }

            return BusinessLedgerStatus.Idle;
        }

        private static string GetStatusText(BusinessLedgerStatus status, int minutesUntilReady)
        {
            switch (status)
            {
                case BusinessLedgerStatus.AvailableToPurchase:
                    return "Available";
                case BusinessLedgerStatus.ReadyToCollect:
                    return "Ready";
                case BusinessLedgerStatus.Processing:
                    return minutesUntilReady > 0 ? "Processing" : "Queued";
                default:
                    return "Idle";
            }
        }

        private static string GetPrimaryActionText(BusinessLedgerStatus status)
        {
            switch (status)
            {
                case BusinessLedgerStatus.AvailableToPurchase:
                    return "Purchase";
                case BusinessLedgerStatus.ReadyToCollect:
                    return "Collect";
                case BusinessLedgerStatus.Processing:
                    return "View Queue";
                default:
                    return "Start Laundering";
            }
        }
    }
}
