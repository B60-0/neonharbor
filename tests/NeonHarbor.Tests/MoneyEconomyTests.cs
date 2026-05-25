using System.Collections.Generic;
using NeonHarbor.Gameplay.Businesses;
using NeonHarbor.Gameplay.Debug;
using NeonHarbor.Gameplay.Economy;

namespace NeonHarbor.Tests
{
    internal static class MoneyEconomyTests
    {
        public static void DepositsRespectWeeklyCapAndWithdrawalsDoNotReduceCap()
        {
            MoneyWallet wallet = new MoneyWallet();
            wallet.AddCash(15000);

            EconomyResult deposit = wallet.DepositAtm(9000, 2);
            TestAssert.True(deposit.Success, "ATM deposit should succeed under weekly cap.");
            TestAssert.Equal(6000, wallet.Cash, "Deposit should remove cash.");
            TestAssert.Equal(9000, wallet.AccountBalance, "Deposit should increase account balance.");
            TestAssert.Equal(1000, wallet.GetRemainingAtmDepositCap(2), "Remaining cap should reflect deposits.");

            EconomyResult withdrawal = wallet.WithdrawAtm(2000);
            TestAssert.True(withdrawal.Success, "ATM withdrawal should succeed from account balance.");
            TestAssert.Equal(8000, wallet.Cash, "Withdrawal should add cash.");
            TestAssert.Equal(7000, wallet.AccountBalance, "Withdrawal should remove account balance.");
            TestAssert.Equal(1000, wallet.GetRemainingAtmDepositCap(2), "Withdrawal must not restore the deposit cap.");

            EconomyResult overCapDeposit = wallet.DepositAtm(1001, 2);
            TestAssert.False(overCapDeposit.Success, "Deposit above remaining weekly cap should fail.");
            TestAssert.Equal("weekly_atm_deposit_cap_exceeded", overCapDeposit.Error, "Over-cap failure should be explicit.");
            TestAssert.Equal(8000, wallet.Cash, "Failed deposit must not mutate cash.");
            TestAssert.Equal(7000, wallet.AccountBalance, "Failed deposit must not mutate account balance.");
        }

        public static void CapResetsOnNewWeek()
        {
            MoneyWallet wallet = new MoneyWallet();
            wallet.AddCash(25000);
            wallet.DepositAtm(10000, 0);

            TestAssert.Equal(0, wallet.GetRemainingAtmDepositCap(0), "Week 0 cap should be exhausted.");
            TestAssert.Equal(10000, wallet.GetRemainingAtmDepositCap(1), "New week should reset cap.");

            EconomyResult deposit = wallet.DepositAtm(7500, 1);
            TestAssert.True(deposit.Success, "Deposit after cap reset should succeed.");
            TestAssert.Equal(7500, wallet.AtmDepositedThisWeek, "Week 1 deposit usage should be tracked separately.");
            TestAssert.Equal(1, wallet.AtmDepositWeek, "Wallet should remember current ATM cap week.");
        }

        public static void LaunderingStartAndComplete()
        {
            MoneyWallet wallet = new MoneyWallet();
            wallet.AddCash(5000);
            BusinessDefinition definition = NewBusiness("biz_laundry", 2000);
            BusinessState state = new BusinessState(definition.Id);
            state.IsPurchased = true;
            BusinessLaunderingService service = new BusinessLaunderingService();

            EconomyResult start = service.StartLaundering(wallet, definition, state, 1500, 60);
            TestAssert.True(start.Success, "Starting laundering should succeed for purchased business.");
            TestAssert.Equal(3500, wallet.Cash, "Started laundering should remove cash immediately.");
            TestAssert.Equal(0, wallet.AccountBalance, "Started laundering should not credit account immediately.");
            TestAssert.Equal(1500, service.GetUnavailableInProcessFunds(new[] { state }, 61), "Processing cash should be unavailable.");

            EconomyResult earlyComplete = service.CompleteReadyBatches(wallet, definition, state, 60 + BusinessDefinition.DefaultProcessingMinutes - 1);
            TestAssert.False(earlyComplete.Success, "Batch should not complete before 24 in-game hours.");
            TestAssert.Equal(0, wallet.AccountBalance, "Early completion attempt must not credit account.");

            EconomyResult complete = service.CompleteReadyBatches(wallet, definition, state, 60 + BusinessDefinition.DefaultProcessingMinutes);
            TestAssert.True(complete.Success, "Batch should complete after 24 in-game hours.");
            TestAssert.Equal(1500, wallet.AccountBalance, "Completed laundering should move funds to account balance.");
            TestAssert.Equal(0, state.LaunderingQueue.Count, "Completed batches should leave the queue.");
            TestAssert.Equal(0, service.GetUnavailableInProcessFunds(new[] { state }, 60 + BusinessDefinition.DefaultProcessingMinutes), "Completed funds should no longer be unavailable.");
        }

        public static void InsufficientCashCannotDepositOrLaunder()
        {
            MoneyWallet wallet = new MoneyWallet();
            wallet.AddCash(500);

            EconomyResult deposit = wallet.DepositAtm(750, 0);
            TestAssert.False(deposit.Success, "ATM deposit with insufficient cash should fail.");
            TestAssert.Equal("insufficient_cash", deposit.Error, "Deposit failure should identify insufficient cash.");

            BusinessDefinition definition = NewBusiness("biz_mail", 4000);
            BusinessState state = new BusinessState(definition.Id);
            state.IsPurchased = true;
            BusinessLaunderingService service = new BusinessLaunderingService();
            EconomyResult start = service.StartLaundering(wallet, definition, state, 750, 0);
            TestAssert.False(start.Success, "Laundering with insufficient cash should fail.");
            TestAssert.Equal("insufficient_cash", start.Error, "Laundering failure should identify insufficient cash.");
            TestAssert.Equal(500, wallet.Cash, "Failed laundering must not mutate cash.");
            TestAssert.Equal(0, state.LaunderingQueue.Count, "Failed laundering must not enqueue a batch.");
        }

        public static void LaunderingCapacityIsEnforcedAcrossQueue()
        {
            MoneyWallet wallet = new MoneyWallet();
            wallet.AddCash(10000);
            BusinessDefinition definition = NewBusiness("biz_wash", 2000);
            BusinessState state = new BusinessState(definition.Id);
            state.IsPurchased = true;
            BusinessLaunderingService service = new BusinessLaunderingService();

            TestAssert.True(service.StartLaundering(wallet, definition, state, 1200, 0).Success, "First batch should fit.");
            EconomyResult second = service.StartLaundering(wallet, definition, state, 801, 10);
            TestAssert.False(second.Success, "Queued batches should not exceed business capacity.");
            TestAssert.Equal("business_laundering_capacity_exceeded", second.Error, "Capacity failure should be explicit.");
            TestAssert.Equal(8800, wallet.Cash, "Failed over-capacity batch should not spend cash.");
        }

        public static void NetWorthIncludesInventoryPropertyBusinessValues()
        {
            MoneyWallet wallet = new MoneyWallet();
            wallet.AddCash(300);
            wallet.AddAccountBalance(700);

            List<INetWorthValueSource> inventory = new List<INetWorthValueSource>();
            inventory.Add(new FixedNetWorthValueSource("item_packaged_goods", 1200));
            inventory.Add(new CashStack(250));

            List<INetWorthValueSource> properties = new List<INetWorthValueSource>();
            properties.Add(new FixedNetWorthValueSource("prop_tide_motel", 1500));

            List<INetWorthValueSource> businesses = new List<INetWorthValueSource>();
            businesses.Add(NewBusiness("biz_laundry", 4000));

            NetWorthService service = new NetWorthService();
            NetWorthBreakdown breakdown = service.Calculate(
                wallet,
                600,
                inventory,
                properties,
                businesses,
                new INetWorthValueSource[0],
                new INetWorthValueSource[0]);

            TestAssert.Equal(300, breakdown.Cash, "Net worth should include wallet cash.");
            TestAssert.Equal(700, breakdown.AccountBalance, "Net worth should include account balance.");
            TestAssert.Equal(600, breakdown.InProcessFunds, "Net worth should include laundering funds in process.");
            TestAssert.Equal(1450, breakdown.InventoryValue, "Net worth should include inventory and physical cash stacks.");
            TestAssert.Equal(1500, breakdown.PropertyValue, "Net worth should include property hooks.");
            TestAssert.Equal(4000, breakdown.BusinessValue, "Net worth should include business hooks.");
            TestAssert.Equal(8550, breakdown.Total, "Net worth total should sum every bucket.");
        }

        public static void DebugCommandsSetCashAndAccount()
        {
            MoneyWallet wallet = new MoneyWallet();
            DebugCommandRouter router = new DebugCommandRouter();
            MoneyDebugCommands.Register(router, wallet);

            DebugCommandResult setCash = router.Execute("nh_set_cash 1234");
            DebugCommandResult setAccount = router.Execute("nh_set_account 5678");

            TestAssert.True(setCash.Success, "nh_set_cash should execute.");
            TestAssert.True(setAccount.Success, "nh_set_account should execute.");
            TestAssert.Equal("cash=1234", setCash.Message, "nh_set_cash should report the new cash amount.");
            TestAssert.Equal("account=5678", setAccount.Message, "nh_set_account should report the new account amount.");
            TestAssert.Equal(1234, wallet.Cash, "nh_set_cash should mutate wallet cash.");
            TestAssert.Equal(5678, wallet.AccountBalance, "nh_set_account should mutate account balance.");

            DebugCommandResult badCash = router.Execute("nh_set_cash -1");
            TestAssert.False(badCash.Success, "Debug command should reject negative cash.");
            TestAssert.Equal("cash_amount_cannot_be_negative", badCash.Message, "Debug command should reject negative cash.");
            TestAssert.Equal(1234, wallet.Cash, "Rejected debug command must not mutate cash.");
        }

        private static BusinessDefinition NewBusiness(string id, int capacity)
        {
            return new BusinessDefinition(
                id,
                "Test Front",
                "district_test",
                4000,
                36,
                capacity,
                BusinessDefinition.DefaultProcessingMinutes);
        }
    }
}
