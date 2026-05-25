using NeonHarbor.Core.Save;
using NeonHarbor.Gameplay.State;

namespace NeonHarbor.Tests;

internal static class SaveDebugCommandTests
{
    public static void RegistersNhSaveAndNhLoadHooks()
    {
        var service = new SaveService(new InMemorySaveStore());
        var state = new GameStateSnapshot(SaveGameTestFactory.CreatePopulatedSave());
        var registry = new InMemoryDebugCommandRegistry();

        new SaveDebugCommands(service, state).Register(registry);

        TestAssert.True(registry.Commands.ContainsKey("nh_save"), "nh_save should be registered.");
        TestAssert.True(registry.Commands.ContainsKey("nh_load"), "nh_load should be registered.");
    }

    public static void NhSaveAndNhLoadRoundTripThroughCallableHooks()
    {
        var store = new InMemorySaveStore();
        var service = new SaveService(store);
        var state = new GameStateSnapshot(SaveGameTestFactory.CreatePopulatedSave("debug_slot"));
        var registry = new InMemoryDebugCommandRegistry();
        new SaveDebugCommands(service, state).Register(registry);

        var saveResult = registry.Execute("nh_save debug_slot");
        state.Current.Money.Cash = 0;
        var loadResult = registry.Execute("nh_load debug_slot");

        TestAssert.True(saveResult.Succeeded, "nh_save should succeed.");
        TestAssert.True(loadResult.Succeeded, "nh_load should succeed.");
        TestAssert.Equal(500, state.Current.Money.Cash, "nh_load should restore saved cash.");
    }
}
