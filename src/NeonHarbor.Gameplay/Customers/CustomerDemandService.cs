using System;
using System.Collections.Generic;
using System.Linq;

namespace NeonHarbor.Gameplay.Customers
{
    public sealed class CustomerDemandService
    {
        public const int MinutesPerDay = 24 * 60;
        public const int DaysPerWeek = 7;
        public const int OrderWindowMinutes = 120;
        public const double DefaultBudgetMultiplierCap = 10.0;

        public double CalculateInterest(CustomerDefinition definition, CustomerState state)
        {
            return CustomerMath.Clamp01(Math.Max(state.Relationship, state.Dependence));
        }

        public double CalculateOrdersPerWeek(CustomerDefinition definition, CustomerState state)
        {
            double interest = CalculateInterest(definition, state);
            return definition.MinOrdersPerWeek + (definition.MaxOrdersPerWeek - definition.MinOrdersPerWeek) * interest;
        }

        public int CalculateWeeklyOrderLimit(CustomerDefinition definition, CustomerState state)
        {
            return (int)Math.Ceiling(CalculateOrdersPerWeek(definition, state));
        }

        public int CalculateBudget(CustomerDefinition definition, double playerRankBudgetMultiplier, double multiplierCap = DefaultBudgetMultiplierCap)
        {
            double multiplier = Math.Max(0.0, Math.Min(multiplierCap, playerRankBudgetMultiplier));
            return (int)Math.Round(definition.BaseBudget * multiplier, MidpointRounding.AwayFromZero);
        }

        public bool IsInsideOrderWindow(int minuteOfDay, int orderTimeMinute)
        {
            if (minuteOfDay < 0 || minuteOfDay >= MinutesPerDay)
            {
                throw new ArgumentOutOfRangeException(nameof(minuteOfDay));
            }

            if (orderTimeMinute < 0 || orderTimeMinute >= MinutesPerDay)
            {
                throw new ArgumentOutOfRangeException(nameof(orderTimeMinute));
            }

            int elapsed = minuteOfDay - orderTimeMinute;
            if (elapsed < 0)
            {
                elapsed += MinutesPerDay;
            }

            return elapsed <= OrderWindowMinutes;
        }

        public CustomerOrderGenerationResult TryGenerateOrder(
            CustomerDefinition definition,
            CustomerState state,
            long currentWorldMinute,
            double playerRankBudgetMultiplier,
            double budgetMultiplierCap = DefaultBudgetMultiplierCap)
        {
            if (definition.Id != state.CustomerId)
            {
                return CustomerOrderGenerationResult.Skipped("customer_mismatch");
            }

            if (!state.IsUnlocked)
            {
                return CustomerOrderGenerationResult.Skipped("customer_locked");
            }

            if (state.IsBlocked)
            {
                return CustomerOrderGenerationResult.Skipped("customer_blocked");
            }

            int currentWeek = GetWeek(currentWorldMinute);
            if (state.LastOrderWeek != currentWeek)
            {
                state.LastOrderWeek = currentWeek;
                state.OrdersGeneratedThisWeek = 0;
            }

            int weeklyLimit = CalculateWeeklyOrderLimit(definition, state);
            if (state.OrdersGeneratedThisWeek >= weeklyLimit)
            {
                return CustomerOrderGenerationResult.Skipped("weekly_cap_reached");
            }

            long? activeWindowStart = GetActiveWindowStartWorldMinute(definition, currentWorldMinute);
            if (!activeWindowStart.HasValue)
            {
                return CustomerOrderGenerationResult.Skipped("outside_order_window");
            }

            if (state.LastOrderWindowStartWorldMinute == activeWindowStart.Value)
            {
                return CustomerOrderGenerationResult.Skipped("order_already_generated_for_window");
            }

            int budget = CalculateBudget(definition, playerRankBudgetMultiplier, budgetMultiplierCap);
            string productId = PickPreferredProduct(definition.ProductAffinities);
            string orderId = BuildOrderId(definition.Id, activeWindowStart.Value, state.OrdersGeneratedThisWeek + 1);
            long expires = activeWindowStart.Value + OrderWindowMinutes;
            string body = BuildOrderMessage(definition, productId, budget, expires);
            var order = new CustomerOrder(orderId, definition.Id, productId, budget, currentWorldMinute, expires, body);

            state.OrdersGeneratedThisWeek++;
            state.LastOrderWindowStartWorldMinute = activeWindowStart.Value;

            return CustomerOrderGenerationResult.Success(order);
        }

        public long? GetActiveWindowStartWorldMinute(CustomerDefinition definition, long currentWorldMinute)
        {
            if (currentWorldMinute < 0L)
            {
                throw new ArgumentOutOfRangeException(nameof(currentWorldMinute));
            }

            long dayStart = currentWorldMinute - GetMinuteOfDay(currentWorldMinute);
            long todayStart = dayStart + definition.OrderTimeMinute;
            if (IsInsideWindowForStart(definition, currentWorldMinute, todayStart))
            {
                return todayStart;
            }

            long yesterdayStart = todayStart - MinutesPerDay;
            if (IsInsideWindowForStart(definition, currentWorldMinute, yesterdayStart))
            {
                return yesterdayStart;
            }

            return null;
        }

        public static int GetMinuteOfDay(long worldMinute)
        {
            return (int)(worldMinute % MinutesPerDay);
        }

        public static int GetWeek(long worldMinute)
        {
            return (int)(worldMinute / (MinutesPerDay * DaysPerWeek)) + 1;
        }

        public static GameWeekDay GetDayOfWeek(long worldMinute)
        {
            int dayIndex = (int)((worldMinute / MinutesPerDay) % DaysPerWeek) + 1;
            return (GameWeekDay)dayIndex;
        }

        private static bool IsInsideWindowForStart(CustomerDefinition definition, long currentWorldMinute, long windowStartWorldMinute)
        {
            if (currentWorldMinute < windowStartWorldMinute || currentWorldMinute > windowStartWorldMinute + OrderWindowMinutes)
            {
                return false;
            }

            if (definition.PreferredDay == GameWeekDay.Any)
            {
                return true;
            }

            return GetDayOfWeek(windowStartWorldMinute) == definition.PreferredDay;
        }

        private static string PickPreferredProduct(IReadOnlyDictionary<string, double> productAffinities)
        {
            if (productAffinities.Count == 0)
            {
                return "product.any";
            }

            return productAffinities
                .OrderByDescending(pair => pair.Value)
                .ThenBy(pair => pair.Key, StringComparer.Ordinal)
                .First()
                .Key;
        }

        private static string BuildOrderId(string customerId, long windowStartWorldMinute, int weeklySequence)
        {
            return customerId + ".order." + windowStartWorldMinute.ToString("D8") + "." + weeklySequence.ToString("D2");
        }

        private static string BuildOrderMessage(CustomerDefinition definition, string productId, int budget, long expiresWorldMinute)
        {
            return definition.DisplayName + " wants " + productId + " before minute " + expiresWorldMinute + ". Budget: " + budget + ".";
        }
    }
}
