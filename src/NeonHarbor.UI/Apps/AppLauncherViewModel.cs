using NeonHarbor.UI.Phone;

namespace NeonHarbor.UI.Apps;

public sealed class AppLauncherViewModel
{
    public AppLauncherViewModel(PhoneAppCatalog catalog)
    {
        Apps = catalog.Apps;
    }

    public IReadOnlyList<PhoneAppDefinition> Apps { get; }
}
