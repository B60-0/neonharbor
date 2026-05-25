using System;
using NeonHarbor.Gameplay.Economy;

namespace NeonHarbor.Gameplay.Debug
{
    public static class MoneyDebugCommands
    {
        public static void Register(DebugCommandRouter router, MoneyWallet wallet)
        {
            if (router == null)
            {
                throw new ArgumentNullException("router");
            }

            if (wallet == null)
            {
                throw new ArgumentNullException("wallet");
            }

            router.Register("nh_set_cash", "nh_set_cash <amount>", "Set cash balance.", delegate(string[] args)
            {
                int amount;
                if (!TryReadAmount(args, out amount))
                {
                    return DebugCommandResult.Fail("usage: nh_set_cash <amount>");
                }

                EconomyResult result = wallet.SetCash(amount);
                return result.Success
                    ? DebugCommandResult.Ok("cash=" + wallet.Cash)
                    : DebugCommandResult.Fail(result.Error);
            });

            router.Register("nh_set_account", "nh_set_account <amount>", "Set account balance.", delegate(string[] args)
            {
                int amount;
                if (!TryReadAmount(args, out amount))
                {
                    return DebugCommandResult.Fail("usage: nh_set_account <amount>");
                }

                EconomyResult result = wallet.SetAccountBalance(amount);
                return result.Success
                    ? DebugCommandResult.Ok("account=" + wallet.AccountBalance)
                    : DebugCommandResult.Fail(result.Error);
            });
        }

        private static bool TryReadAmount(string[] args, out int amount)
        {
            amount = 0;
            if (args == null || args.Length != 1)
            {
                return false;
            }

            return int.TryParse(args[0], out amount);
        }
    }
}
