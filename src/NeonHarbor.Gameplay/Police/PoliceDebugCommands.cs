using System.Globalization;
using System.Linq;
using CoreDebug = NeonHarbor.Core.Debugging;
using GameplayDebugResult = NeonHarbor.Gameplay.Debug.DebugCommandResult;
using NeonHarbor.Gameplay.Debug;

namespace NeonHarbor.Gameplay.Police;

public static class PoliceDebugCommands
{
    public static void Register(DebugCommandRouter router, PoliceStateMachine police)
    {
        ArgumentNullException.ThrowIfNull(router);
        ArgumentNullException.ThrowIfNull(police);

        CoreDebug.DebugCommandDescriptor descriptor = CoreDebug.KnownDebugCommands.Required.First(command => command.Name == "nh_set_wanted");
        router.Register(descriptor.Name, descriptor.Usage, descriptor.Summary, args =>
        {
            if (args.Length != 1 || !int.TryParse(args[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int level))
            {
                return GameplayDebugResult.Fail("usage: nh_set_wanted <level>");
            }

            police.SetWantedLevel(level);
            return GameplayDebugResult.Ok("wanted=" + police.WantedLevel);
        });
    }
}
