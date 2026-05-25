using System;
using System.Collections.Generic;
using NeonHarbor.Gameplay.Economy;

namespace NeonHarbor.Gameplay.Businesses
{
    public sealed class BusinessLaunderingService
    {
        public EconomyResult StartLaundering(
            MoneyWallet wallet,
            BusinessDefinition definition,
            BusinessState state,
            int amount,
            long currentMinute)
        {
            ValidateInputs(wallet, definition, state);

            if (currentMinute < 0)
            {
                throw new ArgumentOutOfRangeException("currentMinute", "Current time must not be negative.");
            }

            if (!state.IsPurchased)
            {
                return EconomyResult.Fail("business_not_purchased");
            }

            if (amount <= 0)
            {
                return EconomyResult.Fail("laundering_amount_must_be_positive");
            }

            int capacityRemaining = definition.MaxLaunderingAmount - state.GetQueuedFunds();
            if (amount > capacityRemaining)
            {
                return EconomyResult.Fail("business_laundering_capacity_exceeded");
            }

            EconomyResult spendResult = wallet.SpendCash(amount);
            if (!spendResult.Success)
            {
                return spendResult;
            }

            string batchId = CreateBatchId(definition.Id, currentMinute, state.LaunderingQueue.Count);
            state.LaunderingQueue.Add(new LaunderingBatch(
                batchId,
                amount,
                currentMinute,
                currentMinute + definition.ProcessingMinutes));

            return EconomyResult.Ok(amount);
        }

        public EconomyResult CompleteReadyBatches(
            MoneyWallet wallet,
            BusinessDefinition definition,
            BusinessState state,
            long currentMinute)
        {
            ValidateInputs(wallet, definition, state);

            if (currentMinute < 0)
            {
                throw new ArgumentOutOfRangeException("currentMinute", "Current time must not be negative.");
            }

            int completedAmount = 0;
            List<LaunderingBatch> remaining = new List<LaunderingBatch>();
            foreach (LaunderingBatch batch in state.LaunderingQueue)
            {
                if (batch.IsComplete(currentMinute))
                {
                    completedAmount += batch.Amount;
                }
                else
                {
                    remaining.Add(batch);
                }
            }

            if (completedAmount <= 0)
            {
                return EconomyResult.Fail("no_laundering_batches_ready");
            }

            state.LaunderingQueue.Clear();
            foreach (LaunderingBatch batch in remaining)
            {
                state.LaunderingQueue.Add(batch);
            }

            wallet.AddAccountBalance(completedAmount);
            return EconomyResult.Ok(completedAmount);
        }

        public int GetUnavailableInProcessFunds(IEnumerable<BusinessState> businessStates, long currentMinute)
        {
            if (currentMinute < 0)
            {
                throw new ArgumentOutOfRangeException("currentMinute", "Current time must not be negative.");
            }

            if (businessStates == null)
            {
                return 0;
            }

            int total = 0;
            foreach (BusinessState state in businessStates)
            {
                if (state != null)
                {
                    total += state.GetInProcessFunds(currentMinute);
                }
            }

            return total;
        }

        private static void ValidateInputs(MoneyWallet wallet, BusinessDefinition definition, BusinessState state)
        {
            if (wallet == null)
            {
                throw new ArgumentNullException("wallet");
            }

            if (definition == null)
            {
                throw new ArgumentNullException("definition");
            }

            if (state == null)
            {
                throw new ArgumentNullException("state");
            }

            if (!string.Equals(definition.Id, state.BusinessId, StringComparison.Ordinal))
            {
                throw new InvalidOperationException("Business definition/state ID mismatch.");
            }
        }

        private static string CreateBatchId(string businessId, long currentMinute, int queueIndex)
        {
            return businessId + ":launder:" + currentMinute + ":" + queueIndex;
        }
    }
}
