using System;
using System.Collections.Generic;

namespace NeonHarbor.Gameplay.Economy
{
    public interface INetWorthValueSource
    {
        string SourceId { get; }

        int GetNetWorthValue();
    }

    public sealed class FixedNetWorthValueSource : INetWorthValueSource
    {
        public FixedNetWorthValueSource(string sourceId, int value)
        {
            if (string.IsNullOrWhiteSpace(sourceId))
            {
                throw new ArgumentException("Source ID is required.", "sourceId");
            }

            if (value < 0)
            {
                throw new ArgumentOutOfRangeException("value", "Net worth values must not be negative.");
            }

            SourceId = sourceId;
            Value = value;
        }

        public string SourceId { get; private set; }

        public int Value { get; private set; }

        public int GetNetWorthValue()
        {
            return Value;
        }
    }

    public sealed class NetWorthBreakdown
    {
        public int Cash { get; set; }

        public int AccountBalance { get; set; }

        public int InProcessFunds { get; set; }

        public int InventoryValue { get; set; }

        public int PropertyValue { get; set; }

        public int BusinessValue { get; set; }

        public int VehicleValue { get; set; }

        public int OtherValue { get; set; }

        public int Total
        {
            get
            {
                return Cash
                    + AccountBalance
                    + InProcessFunds
                    + InventoryValue
                    + PropertyValue
                    + BusinessValue
                    + VehicleValue
                    + OtherValue;
            }
        }
    }

    public sealed class NetWorthService
    {
        public NetWorthBreakdown Calculate(
            MoneyWallet wallet,
            int inProcessFunds,
            IEnumerable<INetWorthValueSource> inventoryValues,
            IEnumerable<INetWorthValueSource> propertyValues,
            IEnumerable<INetWorthValueSource> businessValues,
            IEnumerable<INetWorthValueSource> vehicleValues,
            IEnumerable<INetWorthValueSource> otherValues)
        {
            if (wallet == null)
            {
                throw new ArgumentNullException("wallet");
            }

            if (inProcessFunds < 0)
            {
                throw new ArgumentOutOfRangeException("inProcessFunds", "In-process funds must not be negative.");
            }

            return new NetWorthBreakdown
            {
                Cash = wallet.Cash,
                AccountBalance = wallet.AccountBalance,
                InProcessFunds = inProcessFunds,
                InventoryValue = Sum(inventoryValues),
                PropertyValue = Sum(propertyValues),
                BusinessValue = Sum(businessValues),
                VehicleValue = Sum(vehicleValues),
                OtherValue = Sum(otherValues)
            };
        }

        private static int Sum(IEnumerable<INetWorthValueSource> sources)
        {
            if (sources == null)
            {
                return 0;
            }

            long total = 0;
            foreach (INetWorthValueSource source in sources)
            {
                if (source == null)
                {
                    continue;
                }

                int value = source.GetNetWorthValue();
                if (value < 0)
                {
                    throw new InvalidOperationException("Net worth source '" + source.SourceId + "' returned a negative value.");
                }

                total += value;
                if (total > int.MaxValue)
                {
                    throw new OverflowException("Net worth exceeds Int32.MaxValue.");
                }
            }

            return (int)total;
        }
    }
}
