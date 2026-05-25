using System;
using NeonHarbor.Gameplay.Economy;
using NeonHarbor.Gameplay.Shared;

namespace NeonHarbor.Gameplay.SideActivities
{
    public sealed class CasinoGameDefinition
    {
        public CasinoGameDefinition(string id, string displayName, int minimumWager, int maximumWager, int winMultiplier)
        {
            Id = StableId.Require(id, nameof(id));
            DisplayName = RequireText(displayName, nameof(displayName));

            if (minimumWager <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(minimumWager), "Minimum wager must be positive.");
            }

            if (maximumWager < minimumWager)
            {
                throw new ArgumentOutOfRangeException(nameof(maximumWager), "Maximum wager must be at least the minimum wager.");
            }

            if (winMultiplier <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(winMultiplier), "Win multiplier must be positive.");
            }

            MinimumWager = minimumWager;
            MaximumWager = maximumWager;
            WinMultiplier = winMultiplier;
        }

        public string Id { get; }

        public string DisplayName { get; }

        public int MinimumWager { get; }

        public int MaximumWager { get; }

        public int WinMultiplier { get; }

        private static string RequireText(string value, string parameterName)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Display text is required.", parameterName);
            }

            return value;
        }
    }

    public sealed class CasinoRoundResult
    {
        private CasinoRoundResult(bool success, string error, bool won, bool push, int payout, int netCashDelta)
        {
            Success = success;
            Error = error;
            Won = won;
            Push = push;
            Payout = payout;
            NetCashDelta = netCashDelta;
        }

        public bool Success { get; }

        public string Error { get; }

        public bool Won { get; }

        public bool Push { get; }

        public int Payout { get; }

        public int NetCashDelta { get; }

        public static CasinoRoundResult Ok(bool won, bool push, int payout, int netCashDelta)
        {
            return new CasinoRoundResult(true, string.Empty, won, push, payout, netCashDelta);
        }

        public static CasinoRoundResult Fail(string error)
        {
            if (string.IsNullOrWhiteSpace(error))
            {
                throw new ArgumentException("Failure results require an error.", nameof(error));
            }

            return new CasinoRoundResult(false, error, false, false, 0, 0);
        }
    }

    public sealed class SimpleCasinoService
    {
        public CasinoRoundResult PlayHighCard(
            MoneyWallet wallet,
            CasinoGameDefinition definition,
            int wager,
            int playerCard,
            int houseCard)
        {
            if (wallet == null)
            {
                throw new ArgumentNullException(nameof(wallet));
            }

            if (definition == null)
            {
                throw new ArgumentNullException(nameof(definition));
            }

            if (wager < definition.MinimumWager || wager > definition.MaximumWager)
            {
                return CasinoRoundResult.Fail("casino_wager_out_of_range");
            }

            if (playerCard < 1 || playerCard > 13 || houseCard < 1 || houseCard > 13)
            {
                return CasinoRoundResult.Fail("casino_card_out_of_range");
            }

            EconomyResult spendResult = wallet.SpendCash(wager);
            if (!spendResult.Success)
            {
                return CasinoRoundResult.Fail(spendResult.Error);
            }

            if (playerCard == houseCard)
            {
                wallet.AddCash(wager);
                return CasinoRoundResult.Ok(false, true, wager, 0);
            }

            if (playerCard > houseCard)
            {
                int payout = CheckedMultiply(wager, definition.WinMultiplier);
                wallet.AddCash(payout);
                return CasinoRoundResult.Ok(true, false, payout, payout - wager);
            }

            return CasinoRoundResult.Ok(false, false, 0, -wager);
        }

        private static int CheckedMultiply(int value, int multiplier)
        {
            long total = (long)value * multiplier;
            if (total > int.MaxValue)
            {
                throw new OverflowException("Casino payout exceeds Int32.MaxValue.");
            }

            return (int)total;
        }
    }
}
