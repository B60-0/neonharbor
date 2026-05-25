using System;

namespace NeonHarbor.Gameplay.Economy
{
    public sealed class MoneyWallet
    {
        public const int DefaultWeeklyAtmDepositCap = 10000;

        public MoneyWallet()
            : this(new MoneySnapshot())
        {
        }

        public MoneyWallet(MoneySnapshot snapshot)
        {
            if (snapshot == null)
            {
                throw new ArgumentNullException("snapshot");
            }

            Cash = Math.Max(0, snapshot.Cash);
            AccountBalance = Math.Max(0, snapshot.AccountBalance);
            AtmDepositedThisWeek = Math.Max(0, snapshot.AtmDepositedThisWeek);
            AtmDepositWeek = Math.Max(0, snapshot.AtmDepositWeek);
        }

        public int Cash { get; private set; }

        public int AccountBalance { get; private set; }

        public int AtmDepositedThisWeek { get; private set; }

        public int AtmDepositWeek { get; private set; }

        public MoneySnapshot ToSnapshot()
        {
            return new MoneySnapshot
            {
                Cash = Cash,
                AccountBalance = AccountBalance,
                AtmDepositedThisWeek = AtmDepositedThisWeek,
                AtmDepositWeek = AtmDepositWeek
            };
        }

        public EconomyResult AddCash(int amount)
        {
            if (amount <= 0)
            {
                return EconomyResult.Fail("cash_amount_must_be_positive");
            }

            Cash = CheckedAdd(Cash, amount);
            return EconomyResult.Ok(amount);
        }

        public EconomyResult SpendCash(int amount)
        {
            if (amount <= 0)
            {
                return EconomyResult.Fail("cash_amount_must_be_positive");
            }

            if (Cash < amount)
            {
                return EconomyResult.Fail("insufficient_cash");
            }

            Cash -= amount;
            return EconomyResult.Ok(amount);
        }

        public EconomyResult AddAccountBalance(int amount)
        {
            if (amount <= 0)
            {
                return EconomyResult.Fail("account_amount_must_be_positive");
            }

            AccountBalance = CheckedAdd(AccountBalance, amount);
            return EconomyResult.Ok(amount);
        }

        public EconomyResult SpendAccountBalance(int amount)
        {
            if (amount <= 0)
            {
                return EconomyResult.Fail("account_amount_must_be_positive");
            }

            if (AccountBalance < amount)
            {
                return EconomyResult.Fail("insufficient_account_balance");
            }

            AccountBalance -= amount;
            return EconomyResult.Ok(amount);
        }

        public EconomyResult DepositAtm(int amount, int currentWeek)
        {
            if (amount <= 0)
            {
                return EconomyResult.Fail("deposit_amount_must_be_positive");
            }

            EnsureAtmWeek(currentWeek);

            if (Cash < amount)
            {
                return EconomyResult.Fail("insufficient_cash");
            }

            if (amount > GetRemainingAtmDepositCap(currentWeek))
            {
                return EconomyResult.Fail("weekly_atm_deposit_cap_exceeded");
            }

            Cash -= amount;
            AccountBalance = CheckedAdd(AccountBalance, amount);
            AtmDepositedThisWeek = CheckedAdd(AtmDepositedThisWeek, amount);
            return EconomyResult.Ok(amount);
        }

        public EconomyResult WithdrawAtm(int amount)
        {
            if (amount <= 0)
            {
                return EconomyResult.Fail("withdrawal_amount_must_be_positive");
            }

            if (AccountBalance < amount)
            {
                return EconomyResult.Fail("insufficient_account_balance");
            }

            AccountBalance -= amount;
            Cash = CheckedAdd(Cash, amount);
            return EconomyResult.Ok(amount);
        }

        public EconomyResult SetCash(int amount)
        {
            if (amount < 0)
            {
                return EconomyResult.Fail("cash_amount_cannot_be_negative");
            }

            Cash = amount;
            return EconomyResult.Ok(amount);
        }

        public EconomyResult SetAccountBalance(int amount)
        {
            if (amount < 0)
            {
                return EconomyResult.Fail("account_amount_cannot_be_negative");
            }

            AccountBalance = amount;
            return EconomyResult.Ok(amount);
        }

        public int GetRemainingAtmDepositCap(int currentWeek)
        {
            EnsureAtmWeek(currentWeek);
            return Math.Max(0, DefaultWeeklyAtmDepositCap - AtmDepositedThisWeek);
        }

        public void EnsureAtmWeek(int currentWeek)
        {
            if (currentWeek < 0)
            {
                throw new ArgumentOutOfRangeException("currentWeek", "Week must not be negative.");
            }

            if (currentWeek != AtmDepositWeek)
            {
                AtmDepositWeek = currentWeek;
                AtmDepositedThisWeek = 0;
            }
        }

        private static int CheckedAdd(int current, int amount)
        {
            long total = (long)current + amount;
            if (total > int.MaxValue)
            {
                throw new OverflowException("Money amount exceeds Int32.MaxValue.");
            }

            return (int)total;
        }
    }
}
