using System;
using NeonHarbor.Gameplay.Economy;

namespace NeonHarbor.Gameplay.Outcomes
{
    internal static class OutcomePayment
    {
        public static int PayBestEffort(MoneyWallet wallet, int amount)
        {
            if (wallet == null)
            {
                throw new ArgumentNullException(nameof(wallet));
            }

            if (amount <= 0)
            {
                return 0;
            }

            int paid = 0;
            int cashPayment = Math.Min(wallet.Cash, amount);
            if (cashPayment > 0)
            {
                wallet.SpendCash(cashPayment);
                paid += cashPayment;
            }

            int remaining = amount - paid;
            int accountPayment = Math.Min(wallet.AccountBalance, remaining);
            if (accountPayment > 0)
            {
                wallet.SpendAccountBalance(accountPayment);
                paid += accountPayment;
            }

            return paid;
        }
    }
}
