using System;
using System.Collections.Generic;
using NeonHarbor.Gameplay.Economy;
using NeonHarbor.Gameplay.Shared;

namespace NeonHarbor.Gameplay.SideActivities
{
    public sealed class TrashItemDefinition
    {
        public TrashItemDefinition(string id, string displayName, int cashValue)
        {
            Id = StableId.Require(id, nameof(id));
            DisplayName = RequireText(displayName, nameof(displayName));

            if (cashValue <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(cashValue), "Trash cash value must be positive.");
            }

            CashValue = cashValue;
        }

        public string Id { get; }

        public string DisplayName { get; }

        public int CashValue { get; }

        private static string RequireText(string value, string parameterName)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Display text is required.", parameterName);
            }

            return value;
        }
    }

    public sealed class TrashForCashMachineDefinition
    {
        public TrashForCashMachineDefinition(
            string id,
            string displayName,
            string districtId,
            IEnumerable<string> acceptedTrashItemIds)
        {
            Id = StableId.Require(id, nameof(id));
            DisplayName = RequireText(displayName, nameof(displayName));
            DistrictId = StableId.Require(districtId, nameof(districtId));

            if (acceptedTrashItemIds == null)
            {
                throw new ArgumentNullException(nameof(acceptedTrashItemIds));
            }

            AcceptedTrashItemIds = new HashSet<string>(StringComparer.Ordinal);
            foreach (string itemId in acceptedTrashItemIds)
            {
                AcceptedTrashItemIds.Add(StableId.Require(itemId, nameof(acceptedTrashItemIds)));
            }
        }

        public string Id { get; }

        public string DisplayName { get; }

        public string DistrictId { get; }

        public HashSet<string> AcceptedTrashItemIds { get; }

        public bool Accepts(string trashItemId)
        {
            return AcceptedTrashItemIds.Contains(trashItemId);
        }

        private static string RequireText(string value, string parameterName)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Display text is required.", parameterName);
            }

            return value;
        }
    }

    public sealed class TrashForCashMachineState
    {
        public const int CurrentSchemaVersion = 1;

        public TrashForCashMachineState(string machineId)
        {
            SchemaVersion = CurrentSchemaVersion;
            MachineId = StableId.Require(machineId, nameof(machineId));
        }

        public int SchemaVersion { get; private set; }

        public string MachineId { get; }

        public int TotalItemsDeposited { get; private set; }

        public int TotalCashPaid { get; private set; }

        public long LastDepositMinute { get; private set; } = -1;

        public void RecordDeposit(int quantity, int cashPaid, long currentMinute)
        {
            if (quantity <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be positive.");
            }

            if (cashPaid <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(cashPaid), "Cash paid must be positive.");
            }

            if (currentMinute < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(currentMinute), "Current time must not be negative.");
            }

            TotalItemsDeposited = CheckedAdd(TotalItemsDeposited, quantity);
            TotalCashPaid = CheckedAdd(TotalCashPaid, cashPaid);
            LastDepositMinute = currentMinute;
        }

        private static int CheckedAdd(int current, int amount)
        {
            long total = (long)current + amount;
            if (total > int.MaxValue)
            {
                throw new OverflowException("Trash machine counters exceed Int32.MaxValue.");
            }

            return (int)total;
        }
    }

    public sealed class TrashDepositResult
    {
        private TrashDepositResult(bool success, string error, int quantity, int cashPaid)
        {
            Success = success;
            Error = error;
            Quantity = quantity;
            CashPaid = cashPaid;
        }

        public bool Success { get; }

        public string Error { get; }

        public int Quantity { get; }

        public int CashPaid { get; }

        public static TrashDepositResult Ok(int quantity, int cashPaid)
        {
            return new TrashDepositResult(true, string.Empty, quantity, cashPaid);
        }

        public static TrashDepositResult Fail(string error)
        {
            if (string.IsNullOrWhiteSpace(error))
            {
                throw new ArgumentException("Failure results require an error.", nameof(error));
            }

            return new TrashDepositResult(false, error, 0, 0);
        }
    }

    public sealed class TrashForCashService
    {
        public TrashDepositResult Deposit(
            MoneyWallet wallet,
            TrashForCashMachineDefinition machine,
            TrashForCashMachineState state,
            TrashItemDefinition trashItem,
            int quantity,
            long currentMinute)
        {
            Validate(wallet, machine, state);

            if (trashItem == null)
            {
                throw new ArgumentNullException(nameof(trashItem));
            }

            if (currentMinute < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(currentMinute), "Current time must not be negative.");
            }

            if (quantity <= 0)
            {
                return TrashDepositResult.Fail("trash_quantity_must_be_positive");
            }

            if (!machine.Accepts(trashItem.Id))
            {
                return TrashDepositResult.Fail("trash_item_not_accepted");
            }

            int cashPaid = CheckedMultiply(trashItem.CashValue, quantity);
            EconomyResult cashResult = wallet.AddCash(cashPaid);
            if (!cashResult.Success)
            {
                return TrashDepositResult.Fail(cashResult.Error);
            }

            state.RecordDeposit(quantity, cashPaid, currentMinute);
            return TrashDepositResult.Ok(quantity, cashPaid);
        }

        private static void Validate(MoneyWallet wallet, TrashForCashMachineDefinition machine, TrashForCashMachineState state)
        {
            if (wallet == null)
            {
                throw new ArgumentNullException(nameof(wallet));
            }

            if (machine == null)
            {
                throw new ArgumentNullException(nameof(machine));
            }

            if (state == null)
            {
                throw new ArgumentNullException(nameof(state));
            }

            if (!string.Equals(machine.Id, state.MachineId, StringComparison.Ordinal))
            {
                throw new InvalidOperationException("Trash machine definition/state ID mismatch.");
            }
        }

        private static int CheckedMultiply(int value, int quantity)
        {
            long total = (long)value * quantity;
            if (total > int.MaxValue)
            {
                throw new OverflowException("Trash deposit payout exceeds Int32.MaxValue.");
            }

            return (int)total;
        }
    }
}
