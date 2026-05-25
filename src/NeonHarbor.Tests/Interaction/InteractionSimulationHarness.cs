using System;
using System.Collections.Generic;
using NeonHarbor.Gameplay.Interaction;
using NeonHarbor.Gameplay.Interaction.Placeholders;
using NeonHarbor.Gameplay.Player;
using NeonHarbor.Gameplay.Shared;

namespace NeonHarbor.Tests.Interaction
{
    public static class InteractionSimulationHarness
    {
        public static void RunAll()
        {
            SelectsHighestPriorityInRange();
            RejectsTargetsOutsideRange();
            RejectsTargetsOutsideLookCone();
            RaycasterProducesDistanceAndAlignment();
            CompletesHoldInteractionOnlyAfterDuration();
        }

        private static void SelectsHighestPriorityInRange()
        {
            PlayerContext player = new PlayerContext("player_test");
            InteractionResolver resolver = new InteractionResolver();
            DoorInteractable door = new DoorInteractable("door_rust_quay_01", "Service Door");
            PickupItemInteractable item = new PickupItemInteractable("item_seafoam_sample_01", "Seafoam Sample");

            InteractionCandidate? resolved = resolver.Resolve(
                player,
                new List<InteractionCandidate>
                {
                    new InteractionCandidate(door, 1.0f),
                    new InteractionCandidate(item, 2.4f)
                });

            AssertSame(item, resolved == null ? null : resolved.Target, "Pickup item should outrank nearby door while both are in range.");
        }

        private static void RejectsTargetsOutsideRange()
        {
            PlayerContext player = new PlayerContext("player_test");
            InteractionResolver resolver = new InteractionResolver();
            PickupItemInteractable item = new PickupItemInteractable("item_far_sample_01", "Far Sample");

            InteractionCandidate? resolved = resolver.Resolve(
                player,
                new[] { new InteractionCandidate(item, item.InteractionRange + 0.1f) });

            AssertNull(resolved, "Target beyond its range should not resolve.");
        }

        private static void RejectsTargetsOutsideLookCone()
        {
            PlayerContext player = new PlayerContext("player_test");
            InteractionResolver resolver = new InteractionResolver();
            NpcInteractable npc = new NpcInteractable("npc_mara_voss", "Mara Voss");

            InteractionCandidate? resolved = resolver.Resolve(
                player,
                new[] { new InteractionCandidate(npc, 1.5f, 0.2f) });

            AssertNull(resolved, "Target outside the look cone should not resolve.");
        }

        private static void RaycasterProducesDistanceAndAlignment()
        {
            PickupItemInteractable item = new PickupItemInteractable("item_ray_sample_01", "Ray Sample");
            InteractionRaycaster raycaster = new InteractionRaycaster();
            List<InteractionCandidate> candidates = new List<InteractionCandidate>(
                raycaster.GatherCandidates(
                    Vector3f.Zero,
                    Vector3f.Forward,
                    new[] { new InteractionRaycastTarget(item, new Vector3f(0.0f, 0.0f, 2.0f)) }));

            AssertEqual("1", candidates.Count.ToString(), "Raycaster should produce one candidate for one target.");
            AssertTrue(candidates[0].Distance > 1.99f && candidates[0].Distance < 2.01f, "Raycaster should preserve target distance.");
            AssertTrue(candidates[0].Alignment > 0.99f, "Raycaster should report forward target alignment.");
        }

        private static void CompletesHoldInteractionOnlyAfterDuration()
        {
            PlayerContext player = new PlayerContext("player_test");
            InteractionController controller = new InteractionController();
            HidingSpotInteractable spot = new HidingSpotInteractable("hide_laundry_cart_01", "Laundry Cart", 1.0f);
            InteractionCandidate[] candidates = { new InteractionCandidate(spot, 1.0f) };

            controller.Step(player, candidates, new PlayerInputFrame { InteractHeld = true }, 0.4f);
            AssertFalse(player.IsHidden, "Player should not hide before hold duration completes.");
            AssertTrue(controller.Prompt.HoldProgress01 > 0.0f, "Prompt should expose hold progress.");

            controller.Step(player, candidates, new PlayerInputFrame { InteractHeld = true }, 0.6f);
            AssertTrue(player.IsHidden, "Player should hide when hold duration completes.");
            AssertEqual("hide_laundry_cart_01", player.HidingSpotId, "Hiding spot stable ID should be recorded on player context.");
        }

        private static void AssertSame(object expected, object? actual, string message)
        {
            if (!ReferenceEquals(expected, actual))
            {
                throw new InvalidOperationException(message);
            }
        }

        private static void AssertNull(object? actual, string message)
        {
            if (actual != null)
            {
                throw new InvalidOperationException(message);
            }
        }

        private static void AssertTrue(bool actual, string message)
        {
            if (!actual)
            {
                throw new InvalidOperationException(message);
            }
        }

        private static void AssertFalse(bool actual, string message)
        {
            if (actual)
            {
                throw new InvalidOperationException(message);
            }
        }

        private static void AssertEqual(string expected, string? actual, string message)
        {
            if (!string.Equals(expected, actual, StringComparison.Ordinal))
            {
                throw new InvalidOperationException(message);
            }
        }
    }
}
