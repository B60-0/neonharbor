using System;
using NeonHarbor.Gameplay.Player;

namespace NeonHarbor.Tests.Player
{
    public static class PlayerControllerSimulationHarness
    {
        public static void RunAll()
        {
            WalkSprintAndCrouchUseExpectedSpeeds();
            JumpAppliesVerticalImpulse();
            LookClampsPitch();
        }

        private static void WalkSprintAndCrouchUseExpectedSpeeds()
        {
            FirstPersonPlayerController controller = new FirstPersonPlayerController();
            PlayerControllerState state = new PlayerControllerState();

            controller.Step(state, new PlayerInputFrame { MoveY = 1.0f }, 1.0f);
            AssertNear(4.2f, state.Position.Z, 0.001f, "Walking forward for one second should use walk speed.");

            state = new PlayerControllerState();
            controller.Step(state, new PlayerInputFrame { MoveY = 1.0f, SprintHeld = true }, 1.0f);
            AssertNear(6.7f, state.Position.Z, 0.001f, "Sprinting forward for one second should use sprint speed.");

            state = new PlayerControllerState();
            controller.Step(state, new PlayerInputFrame { MoveY = 1.0f, CrouchHeld = true, SprintHeld = true }, 1.0f);
            AssertNear(2.1f, state.Position.Z, 0.001f, "Crouching should use crouch speed and suppress sprint.");
        }

        private static void JumpAppliesVerticalImpulse()
        {
            FirstPersonPlayerController controller = new FirstPersonPlayerController();
            PlayerControllerState state = new PlayerControllerState();

            controller.Step(state, new PlayerInputFrame { JumpPressed = true }, 0.1f);

            AssertTrue(state.Position.Y > 0.0f, "Jump should move the grounded player upward.");
            AssertFalse(state.IsGrounded, "Jump should leave grounded state.");
        }

        private static void LookClampsPitch()
        {
            FirstPersonPlayerController controller = new FirstPersonPlayerController();
            PlayerControllerState state = new PlayerControllerState();

            controller.Step(state, new PlayerInputFrame { LookY = -10000.0f }, 0.0f);

            AssertNear(85.0f, state.PitchDegrees, 0.001f, "Look pitch should clamp to configured max.");
        }

        private static void AssertNear(float expected, float actual, float tolerance, string message)
        {
            if (Math.Abs(expected - actual) > tolerance)
            {
                throw new InvalidOperationException(message + " Expected " + expected + " but saw " + actual + ".");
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
    }
}
