using NeonHarbor.Core.Contracts;

namespace NeonHarbor.UI.Phone;

public sealed class PhoneNavigationViewModel
{
    private readonly PhoneAppCatalog _catalog;
    private readonly Stack<StableId> _backStack = new();

    public PhoneNavigationViewModel(PhoneAppCatalog? catalog = null)
    {
        _catalog = catalog ?? new PhoneAppCatalog();
        CurrentApp = _catalog.Launcher;
    }

    public PhoneAppDefinition CurrentApp { get; private set; }

    public bool CanGoBack => _backStack.Count > 0;

    public event Action<PhoneAppDefinition>? CurrentAppChanged;

    public void Open(StableId appId)
    {
        PhoneAppDefinition next = _catalog.GetRequired(appId);
        if (next.AppId == CurrentApp.AppId)
        {
            return;
        }

        _backStack.Push(CurrentApp.AppId);
        SetCurrent(next);
    }

    public bool TryGoBack()
    {
        if (_backStack.Count == 0)
        {
            return false;
        }

        SetCurrent(_catalog.GetRequired(_backStack.Pop()));
        return true;
    }

    public void GoHome()
    {
        _backStack.Clear();
        SetCurrent(_catalog.Launcher);
    }

    private void SetCurrent(PhoneAppDefinition app)
    {
        CurrentApp = app;
        CurrentAppChanged?.Invoke(CurrentApp);
    }
}
