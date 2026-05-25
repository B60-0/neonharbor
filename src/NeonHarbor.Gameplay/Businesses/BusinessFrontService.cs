using System;
using System.Collections.Generic;
using System.Linq;
using NeonHarbor.Gameplay.Economy;

namespace NeonHarbor.Gameplay.Businesses
{
    public sealed class BusinessFrontService
    {
        private readonly BusinessLaunderingService _launderingService;

        public BusinessFrontService()
            : this(new BusinessLaunderingService())
        {
        }

        public BusinessFrontService(BusinessLaunderingService launderingService)
        {
            if (launderingService == null)
            {
                throw new ArgumentNullException("launderingService");
            }

            _launderingService = launderingService;
        }

        public EconomyResult Purchase(MoneyWallet wallet, BusinessDefinition definition, BusinessState state)
        {
            ValidateInputs(wallet, definition, state);

            if (state.IsPurchased)
            {
                return EconomyResult.Fail("business_already_purchased");
            }

            if (definition.PurchasePrice > 0)
            {
                EconomyResult spendResult = wallet.SpendAccountBalance(definition.PurchasePrice);
                if (!spendResult.Success)
                {
                    return spendResult;
                }
            }

            state.IsPurchased = true;
            if (string.IsNullOrWhiteSpace(state.StorageContainerId) && definition.HasBuildableStorageArea)
            {
                state.StorageContainerId = CreateStorageContainerId(definition.Id);
            }

            return EconomyResult.Ok(definition.PurchasePrice);
        }

        public EconomyResult StartLaundering(
            MoneyWallet wallet,
            BusinessDefinition definition,
            BusinessState state,
            int amount,
            long currentMinute)
        {
            return _launderingService.StartLaundering(wallet, definition, state, amount, currentMinute);
        }

        public EconomyResult CollectLaundering(
            MoneyWallet wallet,
            BusinessDefinition definition,
            BusinessState state,
            long currentMinute)
        {
            return _launderingService.CompleteReadyBatches(wallet, definition, state, currentMinute);
        }

        public BusinessStatus GetStatus(BusinessState state, long currentMinute)
        {
            if (state == null)
            {
                throw new ArgumentNullException("state");
            }

            if (currentMinute < 0)
            {
                throw new ArgumentOutOfRangeException("currentMinute", "Current time must not be negative.");
            }

            if (!state.IsPurchased)
            {
                return BusinessStatus.NotPurchased;
            }

            bool hasProcessing = false;
            foreach (LaunderingBatch batch in state.LaunderingQueue)
            {
                if (batch.IsComplete(currentMinute))
                {
                    return BusinessStatus.ReadyToCollect;
                }

                hasProcessing = true;
            }

            return hasProcessing ? BusinessStatus.Processing : BusinessStatus.Idle;
        }

        public BusinessStorageArea? GetStorageArea(BusinessDefinition definition, BusinessState state)
        {
            ValidateDefinitionState(definition, state);

            if (!state.IsPurchased || !definition.HasBuildableStorageArea)
            {
                return null;
            }

            string containerId = string.IsNullOrWhiteSpace(state.StorageContainerId)
                ? CreateStorageContainerId(definition.Id)
                : state.StorageContainerId;

            return new BusinessStorageArea(definition.Id, containerId, definition.BuildableSize, definition.EmployeeCapacity);
        }

        public int GetTotalDailyCapacity(IEnumerable<BusinessDefinition> definitions)
        {
            return SumCapacities(definitions);
        }

        public int GetPurchasedDailyCapacity(IEnumerable<BusinessDefinition> definitions, IEnumerable<BusinessState> states)
        {
            if (definitions == null || states == null)
            {
                return 0;
            }

            HashSet<string> purchasedIds = states
                .Where(state => state != null && state.IsPurchased)
                .Select(state => state.BusinessId)
                .ToHashSet(StringComparer.Ordinal);

            return SumCapacities(definitions.Where(definition => definition != null && purchasedIds.Contains(definition.Id)));
        }

        public IEnumerable<INetWorthValueSource> GetPurchasedBusinessValues(
            IEnumerable<BusinessDefinition> definitions,
            IEnumerable<BusinessState> states)
        {
            if (definitions == null || states == null)
            {
                return Array.Empty<INetWorthValueSource>();
            }

            HashSet<string> purchasedIds = states
                .Where(state => state != null && state.IsPurchased)
                .Select(state => state.BusinessId)
                .ToHashSet(StringComparer.Ordinal);

            return definitions
                .Where(definition => definition != null && purchasedIds.Contains(definition.Id))
                .Cast<INetWorthValueSource>()
                .ToArray();
        }

        public static string CreateStorageContainerId(string businessId)
        {
            if (string.IsNullOrWhiteSpace(businessId))
            {
                throw new ArgumentException("Business ID is required.", "businessId");
            }

            return businessId + ":storage";
        }

        private static int SumCapacities(IEnumerable<BusinessDefinition> definitions)
        {
            if (definitions == null)
            {
                return 0;
            }

            long total = 0;
            foreach (BusinessDefinition definition in definitions)
            {
                if (definition == null)
                {
                    continue;
                }

                total += definition.MaxLaunderingAmount;
                if (total > int.MaxValue)
                {
                    throw new OverflowException("Business laundering capacity exceeds Int32.MaxValue.");
                }
            }

            return (int)total;
        }

        private static void ValidateInputs(MoneyWallet wallet, BusinessDefinition definition, BusinessState state)
        {
            if (wallet == null)
            {
                throw new ArgumentNullException("wallet");
            }

            ValidateDefinitionState(definition, state);
        }

        private static void ValidateDefinitionState(BusinessDefinition definition, BusinessState state)
        {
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
    }
}
