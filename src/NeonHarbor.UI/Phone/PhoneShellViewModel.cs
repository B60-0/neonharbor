using NeonHarbor.Core.Contracts;
using NeonHarbor.UI.Apps;

namespace NeonHarbor.UI.Phone;

public sealed class PhoneShellViewModel
{
    private readonly PhoneSessionContext _session;
    private readonly IPhoneTimeControl _timeControl;

    public PhoneShellViewModel(
        PhoneSessionContext session,
        IPhoneTimeControl? timeControl = null,
        PhoneAppCatalog? catalog = null,
        IPhoneServices? services = null)
    {
        _session = session;
        _timeControl = timeControl ?? new MemoryPhoneTimeControl();
        Catalog = catalog ?? new PhoneAppCatalog();
        Services = services ?? new MockPhoneServices();
        Navigation = new PhoneNavigationViewModel(Catalog);
        Launcher = new AppLauncherViewModel(Catalog);
        Messages = new MessagesAppViewModel(Services.Messages);
        ProductManager = new ProductManagerAppViewModel(Services.Products);
        BrokerBoard = new BrokerBoardAppViewModel(Services.Brokers);
        Map = new PlaceholderAppViewModel(PhoneAppIds.Map, "Map", "District markers will appear here.");
        PropertyManager = new PlaceholderAppViewModel(PhoneAppIds.PropertyManager, "Properties", "Owned spaces will appear here.");
        Supplier = new PlaceholderAppViewModel(PhoneAppIds.Supplier, "Suppliers", "Vendor orders will appear here.");
        BusinessLedger = new BusinessLedgerAppViewModel(Services.Businesses);
        RankProfile = new PlaceholderAppViewModel(PhoneAppIds.RankProfile, "Profile", "Rank and unlocks will appear here.");
        Settings = new PlaceholderAppViewModel(PhoneAppIds.Settings, "Settings", "Phone settings will appear here.");
    }

    public PhoneAppCatalog Catalog { get; }

    public IPhoneServices Services { get; }

    public PhoneNavigationViewModel Navigation { get; }

    public AppLauncherViewModel Launcher { get; }

    public MessagesAppViewModel Messages { get; }

    public ProductManagerAppViewModel ProductManager { get; }

    public BrokerBoardAppViewModel BrokerBoard { get; }

    public PlaceholderAppViewModel Map { get; }

    public PlaceholderAppViewModel PropertyManager { get; }

    public PlaceholderAppViewModel Supplier { get; }

    public BusinessLedgerAppViewModel BusinessLedger { get; }

    public PlaceholderAppViewModel RankProfile { get; }

    public PlaceholderAppViewModel Settings { get; }

    public bool IsOpen { get; private set; }

    public bool IsTimePaused => _timeControl.IsPaused;

    public object CurrentAppViewModel => GetAppViewModel(Navigation.CurrentApp.AppId);

    public void Open()
    {
        if (IsOpen)
        {
            return;
        }

        IsOpen = true;
        ApplyPauseState();
    }

    public void Close()
    {
        if (!IsOpen)
        {
            return;
        }

        IsOpen = false;
        _timeControl.SetPaused(false);
        Navigation.GoHome();
    }

    public void Toggle()
    {
        if (IsOpen)
        {
            Close();
            return;
        }

        Open();
    }

    public void OpenApp(StableId appId)
    {
        Navigation.Open(appId);
    }

    public bool TryGoBack()
    {
        return Navigation.TryGoBack();
    }

    public void GoHome()
    {
        Navigation.GoHome();
    }

    private void ApplyPauseState()
    {
        _timeControl.SetPaused(_session.CanPauseTime);
    }

    private object GetAppViewModel(StableId appId)
    {
        if (appId == PhoneAppIds.Launcher)
        {
            return Launcher;
        }

        if (appId == PhoneAppIds.Messages)
        {
            return Messages;
        }

        if (appId == PhoneAppIds.ProductManager)
        {
            return ProductManager;
        }

        if (appId == PhoneAppIds.BrokerBoard)
        {
            return BrokerBoard;
        }

        if (appId == PhoneAppIds.Map)
        {
            return Map;
        }

        if (appId == PhoneAppIds.PropertyManager)
        {
            return PropertyManager;
        }

        if (appId == PhoneAppIds.Supplier)
        {
            return Supplier;
        }

        if (appId == PhoneAppIds.BusinessLedger)
        {
            return BusinessLedger;
        }

        if (appId == PhoneAppIds.RankProfile)
        {
            return RankProfile;
        }

        if (appId == PhoneAppIds.Settings)
        {
            return Settings;
        }

        throw new InvalidOperationException($"No view-model registered for phone app '{appId}'.");
    }
}
