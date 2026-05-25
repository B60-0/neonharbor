using System;
using System.Collections.Generic;

namespace NeonHarbor.Gameplay.Economy
{
    public sealed class CashStack : INetWorthValueSource
    {
        public const string StableItemId = "currency_cash_stack";
        public const int DefaultMaxStackValue = 1000;

        public CashStack(int amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentOutOfRangeException("amount", "Cash stacks must have positive value.");
            }

            Amount = amount;
        }

        public string SourceId
        {
            get { return StableItemId; }
        }

        public int Amount { get; private set; }

        public int GetNetWorthValue()
        {
            return Amount;
        }

        public static IList<CashStack> Split(int amount, int maxStackValue)
        {
            if (amount < 0)
            {
                throw new ArgumentOutOfRangeException("amount", "Cash amount must not be negative.");
            }

            if (maxStackValue <= 0)
            {
                throw new ArgumentOutOfRangeException("maxStackValue", "Max stack value must be positive.");
            }

            List<CashStack> stacks = new List<CashStack>();
            int remaining = amount;
            while (remaining > 0)
            {
                int stackAmount = Math.Min(maxStackValue, remaining);
                stacks.Add(new CashStack(stackAmount));
                remaining -= stackAmount;
            }

            return stacks;
        }
    }
}
