using System;
using System.Collections.Generic;
using NeonHarbor.World.Districts;

namespace NeonHarbor.Tests;

internal static class DistrictUnlockTests
{
    public static void UnlocksRespectProgression()
    {
        var manager = new DistrictManager(new[]
        {
            TestWorldFactory.RustQuay(),
            TestWorldFactory.LanternRow(),
            TestWorldFactory.StormDrains()
        });

        manager.EvaluateUnlocks(new DistrictProgressionState());
        TestAssert.True(manager.IsUnlocked("rust_quay"), "Rust Quay should be unlocked for a new save.");
        TestAssert.False(manager.IsUnlocked("lantern_row"), "Lantern Row should remain locked before contact and rank.");
        TestAssert.False(manager.IsUnlocked("storm_drains"), "Storm Drains should remain locked before story flag.");

        manager.EvaluateUnlocks(new DistrictProgressionState
        {
            RankBand = "Drifter",
            RankTier = 3,
            ContactIds = new HashSet<string>(new[] { "contact_mara" }, StringComparer.Ordinal)
        });
        TestAssert.True(manager.IsUnlocked("lantern_row"), "Lantern Row should unlock once contact and rank are present.");

        var laterRankManager = new DistrictManager(new[] { TestWorldFactory.LanternRow() });
        laterRankManager.EvaluateUnlocks(new DistrictProgressionState
        {
            RankBand = "Fixer",
            RankTier = 1,
            ContactIds = new HashSet<string>(new[] { "contact_mara" }, StringComparer.Ordinal)
        });
        TestAssert.True(laterRankManager.IsUnlocked("lantern_row"), "Later rank bands should satisfy earlier district rank gates.");

        manager.EvaluateUnlocks(new DistrictProgressionState
        {
            StoryFlagIds = new HashSet<string>(new[] { "story_found_drain_key" }, StringComparer.Ordinal)
        });
        TestAssert.True(manager.IsUnlocked("storm_drains"), "Storm Drains should unlock from the story flag.");

        var manualManager = new DistrictManager(new[] { TestWorldFactory.LanternRow() });
        manualManager.EvaluateUnlocks(new DistrictProgressionState
        {
            ManuallyUnlockedDistrictIds = new HashSet<string>(new[] { "lantern_row" }, StringComparer.Ordinal)
        });
        TestAssert.True(manualManager.IsUnlocked("lantern_row"), "Manual unlocks should support debug and migration recovery.");
    }

    public static void PressureAndInfluenceClamp()
    {
        var manager = new DistrictManager(new[] { TestWorldFactory.RustQuay() });

        manager.SetPolicePressure("rust_quay", 4f);
        manager.SetRivalInfluence("rust_quay", -3f);

        TestAssert.Equal(1f, manager.GetState("rust_quay").PolicePressure, "Police pressure should clamp high values.");
        TestAssert.Equal(0f, manager.GetState("rust_quay").RivalInfluence, "Rival influence should clamp low values.");
    }
}
