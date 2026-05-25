using NeonHarbor.Core.Contracts;

namespace NeonHarbor.UI.Phone;

public sealed class PhoneAppCatalog
{
    private readonly IReadOnlyList<PhoneAppDefinition> _apps;

    public PhoneAppCatalog(IEnumerable<PhoneAppDefinition>? apps = null)
    {
        _apps = (apps ?? CreateDefaultApps())
            .OrderBy(app => app.SortOrder)
            .ThenBy(app => app.DisplayName, StringComparer.Ordinal)
            .ToArray();
    }

    public IReadOnlyList<PhoneAppDefinition> Apps => _apps;

    public PhoneAppDefinition Launcher { get; } = new(
        PhoneAppIds.Launcher,
        "Launcher",
        "Phone app launcher.",
        0);

    public PhoneAppDefinition GetRequired(StableId appId)
    {
        if (appId == PhoneAppIds.Launcher)
        {
            return Launcher;
        }

        PhoneAppDefinition? app = _apps.FirstOrDefault(candidate => candidate.AppId == appId);
        if (app is null)
        {
            throw new InvalidOperationException($"Unknown phone app '{appId}'.");
        }

        return app;
    }

    public static IReadOnlyList<PhoneAppDefinition> CreateDefaultApps()
    {
        return new[]
        {
            new PhoneAppDefinition(PhoneAppIds.Messages, "Messages", "Contacts and order updates.", 10),
            new PhoneAppDefinition(PhoneAppIds.ProductManager, "Products", "Listed Neon Goods and prices.", 20),
            new PhoneAppDefinition(PhoneAppIds.BrokerBoard, "Broker Board", "Broker assignments and earnings.", 30),
            new PhoneAppDefinition(PhoneAppIds.Map, "Map", "District markers and routes.", 40, IsPlaceholder: true),
            new PhoneAppDefinition(PhoneAppIds.PropertyManager, "Properties", "Owned spaces and build status.", 50, IsPlaceholder: true),
            new PhoneAppDefinition(PhoneAppIds.Supplier, "Suppliers", "Vendor catalogs and drops.", 60, IsPlaceholder: true),
            new PhoneAppDefinition(PhoneAppIds.BusinessLedger, "Ledger", "Front business cash flow.", 70),
            new PhoneAppDefinition(PhoneAppIds.RankProfile, "Profile", "Rank, XP, and unlocks.", 80, IsPlaceholder: true),
            new PhoneAppDefinition(PhoneAppIds.Settings, "Settings", "Phone preferences.", 90, IsPlaceholder: true)
        };
    }
}
