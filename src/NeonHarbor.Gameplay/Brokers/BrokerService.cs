using System;
using System.Collections.Generic;
using System.Linq;
using NeonHarbor.Gameplay.Shared;

namespace NeonHarbor.Gameplay.Brokers
{
    public sealed class BrokerService
    {
        public BrokerActionResult Hire(BrokerDefinition definition, BrokerState state, int playerCash)
        {
            EnsureMatchingBroker(definition, state);

            if (state.IsHired)
            {
                return BrokerActionResult.Fail("broker_already_hired");
            }

            if (playerCash < definition.HireCost)
            {
                return BrokerActionResult.Fail("insufficient_cash");
            }

            state.IsHired = true;
            return BrokerActionResult.Ok(playerCash - definition.HireCost);
        }

        public BrokerActionResult AssignCustomer(BrokerDefinition definition, BrokerState state, string customerId)
        {
            EnsureUsableBroker(definition, state);
            string validCustomerId = StableId.Require(customerId, nameof(customerId));

            if (state.AssignedCustomerIds.Contains(validCustomerId, StringComparer.Ordinal))
            {
                return BrokerActionResult.Ok();
            }

            if (state.AssignedCustomerIds.Count >= definition.CustomerCap)
            {
                return BrokerActionResult.Fail("customer_cap_reached");
            }

            state.AssignedCustomerIds.Add(validCustomerId);
            return BrokerActionResult.Ok();
        }

        public BrokerActionResult UnassignCustomer(BrokerDefinition definition, BrokerState state, string customerId)
        {
            EnsureUsableBroker(definition, state);
            string validCustomerId = StableId.Require(customerId, nameof(customerId));
            state.AssignedCustomerIds.RemoveAll(id => string.Equals(id, validCustomerId, StringComparison.Ordinal));
            return BrokerActionResult.Ok();
        }

        public BrokerActionResult StockInventory(BrokerDefinition definition, BrokerState state, BrokerStockRequest request)
        {
            EnsureUsableBroker(definition, state);

            BrokerInventoryStack? existing = state.Inventory.FirstOrDefault(stack =>
                string.Equals(stack.ProductId, request.ProductId, StringComparison.Ordinal) &&
                string.Equals(stack.VariantId, request.VariantId, StringComparison.Ordinal) &&
                stack.UnitPrice == request.UnitPrice &&
                stack.IsListed == request.IsListed &&
                SameEffects(stack.EffectIds, request.EffectIds));

            if (existing != null)
            {
                existing.SaleUnitCount = checked(existing.SaleUnitCount + request.SaleUnitCount);
                return BrokerActionResult.Ok(request.SaleUnitCount);
            }

            if (state.Inventory.Count >= definition.InventorySlots)
            {
                return BrokerActionResult.Fail("inventory_full");
            }

            state.Inventory.Add(new BrokerInventoryStack(
                request.StackId,
                request.ProductId,
                request.VariantId,
                request.SaleUnitCount,
                request.UnitPrice,
                request.IsListed,
                request.EffectIds));

            return BrokerActionResult.Ok(request.SaleUnitCount);
        }

        public BrokerActionResult CollectCash(BrokerDefinition definition, BrokerState state)
        {
            EnsureUsableBroker(definition, state);
            int collected = state.StoredCash;
            state.StoredCash = 0;
            return BrokerActionResult.Ok(collected);
        }

        public BrokerSalesTickResult SimulateSalesTick(
            BrokerDefinition definition,
            BrokerState state,
            IEnumerable<BrokerCustomerDemand> customerDemands)
        {
            EnsureUsableBroker(definition, state);

            var demandByCustomer = customerDemands.ToDictionary(demand => demand.CustomerId, StringComparer.Ordinal);
            var result = new BrokerSalesTickResult();

            foreach (string customerId in state.AssignedCustomerIds)
            {
                if (!demandByCustomer.TryGetValue(customerId, out BrokerCustomerDemand demand) ||
                    !demand.IsUnlocked ||
                    demand.UnitsRequested <= 0)
                {
                    continue;
                }

                for (int unitIndex = 0; unitIndex < demand.UnitsRequested; unitIndex++)
                {
                    BrokerInventoryStack? stack = FindBestMatchingStack(state.Inventory, demand);
                    if (stack == null)
                    {
                        break;
                    }

                    SellOneUnit(definition, state, stack, customerId, result);
                }
            }

            state.Inventory.RemoveAll(stack => stack.SaleUnitCount <= 0);
            return result;
        }

        private static void SellOneUnit(
            BrokerDefinition definition,
            BrokerState state,
            BrokerInventoryStack stack,
            string customerId,
            BrokerSalesTickResult result)
        {
            int brokerCut = CalculateBrokerCut(stack.UnitPrice, definition.RevenueCutRate);
            int playerEarnings = stack.UnitPrice - brokerCut;

            stack.SaleUnitCount--;
            state.StoredCash = checked(state.StoredCash + playerEarnings);

            result.UnitsSold++;
            result.GrossRevenue = checked(result.GrossRevenue + stack.UnitPrice);
            result.BrokerCut = checked(result.BrokerCut + brokerCut);
            result.PlayerEarnings = checked(result.PlayerEarnings + playerEarnings);
            result.Sales.Add(new BrokerSaleRecord(customerId, stack.ProductId, stack.VariantId, stack.UnitPrice, brokerCut, playerEarnings));
        }

        private static BrokerInventoryStack? FindBestMatchingStack(IEnumerable<BrokerInventoryStack> inventory, BrokerCustomerDemand demand)
        {
            BrokerInventoryStack? best = null;
            int bestScore = int.MinValue;

            foreach (BrokerInventoryStack stack in inventory)
            {
                if (stack.SaleUnitCount <= 0 || !MatchesProduct(stack, demand))
                {
                    continue;
                }

                int score = MatchingEffectCount(stack, demand);
                if (score > bestScore)
                {
                    best = stack;
                    bestScore = score;
                }
            }

            return best;
        }

        private static bool MatchesProduct(BrokerInventoryStack stack, BrokerCustomerDemand demand)
        {
            return demand.AcceptedProductIds.Count == 0 ||
                demand.AcceptedProductIds.Contains(stack.ProductId, StringComparer.Ordinal);
        }

        private static int MatchingEffectCount(BrokerInventoryStack stack, BrokerCustomerDemand demand)
        {
            int matches = 0;
            foreach (string effectId in demand.FavoriteEffectIds)
            {
                if (stack.EffectIds.Contains(effectId, StringComparer.Ordinal))
                {
                    matches++;
                }
            }

            return matches;
        }

        private static int CalculateBrokerCut(int unitPrice, decimal revenueCutRate)
        {
            return (int)Math.Floor(unitPrice * revenueCutRate);
        }

        private static bool SameEffects(IReadOnlyList<string> left, IReadOnlyList<string> right)
        {
            if (left.Count != right.Count)
            {
                return false;
            }

            for (int index = 0; index < left.Count; index++)
            {
                if (!string.Equals(left[index], right[index], StringComparison.Ordinal))
                {
                    return false;
                }
            }

            return true;
        }

        private static void EnsureUsableBroker(BrokerDefinition definition, BrokerState state)
        {
            EnsureMatchingBroker(definition, state);

            if (!state.IsHired)
            {
                throw new InvalidOperationException("Broker must be hired before management actions are available.");
            }
        }

        private static void EnsureMatchingBroker(BrokerDefinition definition, BrokerState state)
        {
            if (!string.Equals(definition.BrokerId, state.BrokerId, StringComparison.Ordinal))
            {
                throw new InvalidOperationException("Broker definition and state IDs do not match.");
            }
        }
    }
}
