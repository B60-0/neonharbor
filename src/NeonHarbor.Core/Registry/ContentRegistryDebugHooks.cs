using System;
using NeonHarbor.Core.Debug;

namespace NeonHarbor.Core.Registry;

public static class ContentRegistryDebugHooks
{
    public static void RegisterReloadDataCommand(DebugCommandRouter router, Func<ContentRegistryBuildResult> reload)
    {
        router.Register("nh_reload_data", _ =>
        {
            var result = reload();
            return result.IsValid
                ? "nh_reload_data: content registry reloaded successfully."
                : "nh_reload_data: content registry reload failed." + Environment.NewLine + result.Log.Format();
        });
    }
}
