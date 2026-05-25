using System;

namespace NeonHarbor.Gameplay.Economy
{
    public sealed class EconomyResult
    {
        private EconomyResult(bool success, string error, int amount)
        {
            Success = success;
            Error = error ?? string.Empty;
            Amount = amount;
        }

        public bool Success { get; private set; }

        public string Error { get; private set; }

        public int Amount { get; private set; }

        public static EconomyResult Ok(int amount)
        {
            return new EconomyResult(true, string.Empty, amount);
        }

        public static EconomyResult Fail(string error)
        {
            if (string.IsNullOrWhiteSpace(error))
            {
                throw new ArgumentException("Failure results require an error.", "error");
            }

            return new EconomyResult(false, error, 0);
        }
    }
}
