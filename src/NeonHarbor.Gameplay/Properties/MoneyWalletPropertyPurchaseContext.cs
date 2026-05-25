using NeonHarbor.Gameplay.Economy;

namespace NeonHarbor.Gameplay.Properties;

public sealed class MoneyWalletPropertyPurchaseContext : IPropertyPurchaseContext
{
    private readonly MoneyWallet wallet;
    private readonly HashSet<string> unlockedDistrictIds;

    public MoneyWalletPropertyPurchaseContext(MoneyWallet wallet, IEnumerable<string>? unlockedDistrictIds = null)
    {
        this.wallet = wallet ?? throw new ArgumentNullException(nameof(wallet));
        this.unlockedDistrictIds = new HashSet<string>(unlockedDistrictIds ?? Array.Empty<string>(), StringComparer.Ordinal);
    }

    public int AccountBalance => wallet.AccountBalance;

    public bool IsDistrictUnlocked(string districtId)
    {
        return string.IsNullOrWhiteSpace(districtId) || unlockedDistrictIds.Contains(districtId);
    }

    public bool TrySpendAccount(int amount)
    {
        return wallet.SpendAccountBalance(amount).Success;
    }
}
