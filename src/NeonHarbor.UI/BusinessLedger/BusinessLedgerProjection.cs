using System;
using System.Collections.Generic;
using System.Linq;
using NeonHarbor.Gameplay.Businesses;

namespace NeonHarbor.UI.BusinessLedger
{
    public sealed class BusinessLedgerProjection
    {
        public IReadOnlyList<BusinessLedgerEntrySource> CreateSources(
            IEnumerable<BusinessDefinition> definitions,
            IEnumerable<BusinessState> states,
            long currentWorldMinute)
        {
            if (currentWorldMinute < 0)
            {
                throw new ArgumentOutOfRangeException("currentWorldMinute", "Current world minute must not be negative.");
            }

            Dictionary<string, BusinessState> stateByBusinessId = (states ?? Array.Empty<BusinessState>())
                .Where(state => state != null)
                .ToDictionary(state => state.BusinessId, StringComparer.Ordinal);

            return (definitions ?? Array.Empty<BusinessDefinition>())
                .Where(definition => definition != null)
                .Select(definition => CreateSource(definition, stateByBusinessId, currentWorldMinute))
                .ToArray();
        }

        private static BusinessLedgerEntrySource CreateSource(
            BusinessDefinition definition,
            IReadOnlyDictionary<string, BusinessState> stateByBusinessId,
            long currentWorldMinute)
        {
            stateByBusinessId.TryGetValue(definition.Id, out BusinessState? state);

            int queuedAmount = 0;
            int readyAmount = 0;
            int inProcessAmount = 0;
            long? nextReadyAt = null;

            if (state != null)
            {
                queuedAmount = state.GetQueuedFunds();
                foreach (LaunderingBatch batch in state.LaunderingQueue)
                {
                    if (batch.IsComplete(currentWorldMinute))
                    {
                        readyAmount += batch.Amount;
                    }
                    else
                    {
                        inProcessAmount += batch.Amount;
                        if (!nextReadyAt.HasValue || batch.CompletesAtMinute < nextReadyAt.Value)
                        {
                            nextReadyAt = batch.CompletesAtMinute;
                        }
                    }
                }
            }

            return new BusinessLedgerEntrySource
            {
                BusinessId = definition.Id,
                DisplayName = definition.DisplayName,
                DistrictId = definition.DistrictId,
                PurchasePrice = definition.PurchasePrice,
                BuildableSize = definition.BuildableSize,
                EmployeeCapacity = definition.EmployeeCapacity,
                MaxLaunderingAmount = definition.MaxLaunderingAmount,
                IsPurchased = state?.IsPurchased ?? false,
                StorageContainerId = state?.StorageContainerId ?? string.Empty,
                QueuedAmount = queuedAmount,
                ReadyAmount = readyAmount,
                InProcessAmount = inProcessAmount,
                NextReadyAtWorldMinute = nextReadyAt
            };
        }
    }
}
