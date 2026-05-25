using System;
using NeonHarbor.Gameplay.Economy;
using NeonHarbor.Gameplay.Shared;

namespace NeonHarbor.Gameplay.SideActivities
{
    public sealed class PawnableItemDefinition
    {
        public PawnableItemDefinition(string id, string displayName, int basePawnValue)
        {
            Id = StableId.Require(id, nameof(id));
            DisplayName = RequireText(displayName, nameof(displayName));

            if (basePawnValue <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(basePawnValue), "Base pawn value must be positive.");
            }

            BasePawnValue = basePawnValue;
        }

        public string Id { get; }

        public string DisplayName { get; }

        public int BasePawnValue { get; }

        private static string RequireText(string value, string parameterName)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Display text is required.", parameterName);
            }

            return value;
        }
    }

    public sealed class PawnShopDefinition
    {
        public PawnShopDefinition(string id, string displayName, string districtId, float valuationMultiplier)
        {
            Id = StableId.Require(id, nameof(id));
            DisplayName = RequireText(displayName, nameof(displayName));
            DistrictId = StableId.Require(districtId, nameof(districtId));

            if (valuationMultiplier <= 0.0f)
            {
                throw new ArgumentOutOfRangeException(nameof(valuationMultiplier), "Valuation multiplier must be positive.");
            }

            ValuationMultiplier = valuationMultiplier;
        }

        public string Id { get; }

        public string DisplayName { get; }

        public string DistrictId { get; }

        public float ValuationMultiplier { get; }

        private static string RequireText(string value, string parameterName)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Display text is required.", parameterName);
            }

            return value;
        }
    }

    public sealed class PawnSaleQuote
    {
        private PawnSaleQuote(bool success, string error, int unitValue, int quantity, int totalValue)
        {
            Success = success;
            Error = error;
            UnitValue = unitValue;
            Quantity = quantity;
            TotalValue = totalValue;
        }

        public bool Success { get; }

        public string Error { get; }

        public int UnitValue { get; }

        public int Quantity { get; }

        public int TotalValue { get; }

        public static PawnSaleQuote Ok(int unitValue, int quantity, int totalValue)
        {
            return new PawnSaleQuote(true, string.Empty, unitValue, quantity, totalValue);
        }

        public static PawnSaleQuote Fail(string error)
        {
            if (string.IsNullOrWhiteSpace(error))
            {
                throw new ArgumentException("Failure results require an error.", nameof(error));
            }

            return new PawnSaleQuote(false, error, 0, 0, 0);
        }
    }

    public sealed class PawnShopService
    {
        public PawnSaleQuote Quote(PawnShopDefinition shop, PawnableItemDefinition item, int quantity, float condition01)
        {
            if (shop == null)
            {
                throw new ArgumentNullException(nameof(shop));
            }

            if (item == null)
            {
                throw new ArgumentNullException(nameof(item));
            }

            if (quantity <= 0)
            {
                return PawnSaleQuote.Fail("pawn_quantity_must_be_positive");
            }

            if (condition01 < 0.0f || condition01 > 1.0f)
            {
                return PawnSaleQuote.Fail("pawn_condition_out_of_range");
            }

            int unitValue = Math.Max(1, (int)MathF.Round(item.BasePawnValue * shop.ValuationMultiplier * condition01));
            int totalValue = CheckedMultiply(unitValue, quantity);
            return PawnSaleQuote.Ok(unitValue, quantity, totalValue);
        }

        public PawnSaleQuote Sell(
            MoneyWallet wallet,
            PawnShopDefinition shop,
            PawnableItemDefinition item,
            int quantity,
            float condition01)
        {
            if (wallet == null)
            {
                throw new ArgumentNullException(nameof(wallet));
            }

            PawnSaleQuote quote = Quote(shop, item, quantity, condition01);
            if (!quote.Success)
            {
                return quote;
            }

            EconomyResult cashResult = wallet.AddCash(quote.TotalValue);
            if (!cashResult.Success)
            {
                return PawnSaleQuote.Fail(cashResult.Error);
            }

            return quote;
        }

        private static int CheckedMultiply(int value, int quantity)
        {
            long total = (long)value * quantity;
            if (total > int.MaxValue)
            {
                throw new OverflowException("Pawn sale value exceeds Int32.MaxValue.");
            }

            return (int)total;
        }
    }
}
