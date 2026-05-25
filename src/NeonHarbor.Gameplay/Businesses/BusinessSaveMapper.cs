using System;
using System.Collections.Generic;
using System.Linq;
using NeonHarbor.Core.Save;

namespace NeonHarbor.Gameplay.Businesses
{
    public static class BusinessSaveMapper
    {
        public static IReadOnlyList<BusinessState> FromSaveGame(SaveGame saveGame)
        {
            if (saveGame == null)
            {
                throw new ArgumentNullException("saveGame");
            }

            return saveGame.Businesses.Entries
                .Select(FromSaveState)
                .ToArray();
        }

        public static void WriteToSaveGame(SaveGame saveGame, IEnumerable<BusinessState> states, long currentMinute)
        {
            if (saveGame == null)
            {
                throw new ArgumentNullException("saveGame");
            }

            if (currentMinute < 0)
            {
                throw new ArgumentOutOfRangeException("currentMinute", "Current time must not be negative.");
            }

            saveGame.Businesses.Entries.Clear();
            int inProcessFunds = 0;
            foreach (BusinessState state in states ?? Array.Empty<BusinessState>())
            {
                if (state == null)
                {
                    continue;
                }

                saveGame.Businesses.Entries.Add(ToSaveState(state));
                inProcessFunds += state.GetInProcessFunds(currentMinute);
            }

            saveGame.Money.LaunderingInProcess = inProcessFunds;
        }

        public static BusinessState FromSaveState(BusinessSaveState saveState)
        {
            if (saveState == null)
            {
                throw new ArgumentNullException("saveState");
            }

            if (string.IsNullOrWhiteSpace(saveState.BusinessId))
            {
                throw new InvalidOperationException("Saved business is missing a business ID.");
            }

            BusinessState state = new BusinessState(saveState.BusinessId)
            {
                IsPurchased = saveState.IsOwned,
                StorageContainerId = saveState.StorageContainerId ?? string.Empty
            };

            if (saveState.LaunderingQueue != null && saveState.LaunderingQueue.Count > 0)
            {
                foreach (LaunderingBatchSaveState batch in saveState.LaunderingQueue)
                {
                    if (batch.Amount <= 0)
                    {
                        continue;
                    }

                    long startedAt = Math.Max(0, batch.StartedAtWorldMinute);
                    long completesAt = Math.Max(startedAt + 1, batch.CompletesAtWorldMinute);
                    state.LaunderingQueue.Add(new LaunderingBatch(
                        string.IsNullOrWhiteSpace(batch.BatchId) ? CreateFallbackBatchId(saveState.BusinessId, batch) : batch.BatchId,
                        batch.Amount,
                        startedAt,
                        completesAt));
                }

                return state;
            }

            if (saveState.PendingLaunderingAmount > 0 && saveState.LaunderingReadyAtWorldMinute > 0)
            {
                long startedAt = Math.Max(0, saveState.LaunderingReadyAtWorldMinute - BusinessDefinition.DefaultProcessingMinutes);
                state.LaunderingQueue.Add(new LaunderingBatch(
                    saveState.BusinessId + ":legacy-launder:" + saveState.LaunderingReadyAtWorldMinute,
                    saveState.PendingLaunderingAmount,
                    startedAt,
                    saveState.LaunderingReadyAtWorldMinute));
            }

            return state;
        }

        public static BusinessSaveState ToSaveState(BusinessState state)
        {
            if (state == null)
            {
                throw new ArgumentNullException("state");
            }

            BusinessSaveState saveState = new BusinessSaveState
            {
                BusinessId = state.BusinessId,
                IsOwned = state.IsPurchased,
                PendingLaunderingAmount = state.GetQueuedFunds(),
                LaunderingReadyAtWorldMinute = GetEarliestReadyAt(state),
                StorageContainerId = state.StorageContainerId ?? string.Empty
            };

            foreach (LaunderingBatch batch in state.LaunderingQueue)
            {
                saveState.LaunderingQueue.Add(new LaunderingBatchSaveState
                {
                    BatchId = batch.Id,
                    Amount = batch.Amount,
                    StartedAtWorldMinute = batch.StartedAtMinute,
                    CompletesAtWorldMinute = batch.CompletesAtMinute
                });
            }

            return saveState;
        }

        private static long GetEarliestReadyAt(BusinessState state)
        {
            long readyAt = 0;
            foreach (LaunderingBatch batch in state.LaunderingQueue)
            {
                if (readyAt == 0 || batch.CompletesAtMinute < readyAt)
                {
                    readyAt = batch.CompletesAtMinute;
                }
            }

            return readyAt;
        }

        private static string CreateFallbackBatchId(string businessId, LaunderingBatchSaveState batch)
        {
            return businessId + ":launder:" + batch.StartedAtWorldMinute + ":" + batch.CompletesAtWorldMinute;
        }
    }
}
