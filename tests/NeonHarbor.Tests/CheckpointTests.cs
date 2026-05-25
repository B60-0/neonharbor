using NeonHarbor.Core;
using NeonHarbor.World.Checkpoints;

namespace NeonHarbor.Tests
{
    internal static class CheckpointTests
    {
        public static void CheckpointActiveWindowsDriveBarriers()
        {
            CheckpointDefinition checkpoint = new CheckpointDefinition(
                "checkpoint.rust_quay_night",
                "Rust Quay Night Check",
                new[] { new CheckpointActiveWindow(22 * 60, 2 * 60) },
                CheckpointBarrierMode.SearchWhenActive);
            CheckpointBarrierController controller = new CheckpointBarrierController();

            CheckpointBarrierState lateNight = controller.Evaluate(checkpoint, new GameTimestamp(1, 23 * 60));
            CheckpointBarrierState afterMidnight = controller.Evaluate(checkpoint, new GameTimestamp(2, 60));
            CheckpointBarrierState midday = controller.Evaluate(checkpoint, new GameTimestamp(1, 12 * 60));

            TestAssert.True(lateNight.IsActive, "Checkpoint should be active inside same-day night window.");
            TestAssert.True(afterMidnight.IsActive, "Checkpoint should remain active after midnight for wrapping windows.");
            TestAssert.True(lateNight.BarrierLowered, "Active search checkpoint should lower barriers.");
            TestAssert.True(lateNight.RequiresSearch, "Active search checkpoint should request search hook.");
            TestAssert.False(midday.IsActive, "Checkpoint should be inactive outside its window.");
            TestAssert.False(midday.BarrierLowered, "Inactive checkpoint should leave barriers open.");
        }
    }
}
