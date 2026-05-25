using System;
using NeonHarbor.Gameplay.Shared;

namespace NeonHarbor.Gameplay.Player
{
    public sealed class FirstPersonPlayerController
    {
        private readonly PlayerControllerConfig _config;

        public FirstPersonPlayerController(PlayerControllerConfig? config = null)
        {
            _config = config ?? new PlayerControllerConfig();
        }

        public PlayerControllerState Step(PlayerControllerState state, PlayerInputFrame input, float deltaSeconds)
        {
            if (state == null)
            {
                throw new ArgumentNullException(nameof(state));
            }

            if (deltaSeconds < 0.0f)
            {
                throw new ArgumentOutOfRangeException(nameof(deltaSeconds));
            }

            state.YawDegrees = WrapDegrees(state.YawDegrees + input.LookX * _config.LookSensitivity);
            state.PitchDegrees = Clamp(
                state.PitchDegrees - input.LookY * _config.LookSensitivity,
                _config.MinPitchDegrees,
                _config.MaxPitchDegrees);

            state.IsCrouching = input.CrouchHeld;
            state.IsSprinting = input.SprintHeld && !state.IsCrouching && input.MoveY > 0.0f;
            state.CapsuleHeight = state.IsCrouching ? _config.CrouchingHeight : _config.StandingHeight;

            float speed = state.IsCrouching
                ? _config.CrouchSpeed
                : state.IsSprinting
                    ? _config.SprintSpeed
                    : _config.WalkSpeed;

            Vector3f localMove = ClampMagnitude(new Vector3f(input.MoveX, 0.0f, input.MoveY), 1.0f);
            Vector3f forward = state.Forward;
            Vector3f right = new Vector3f(forward.Z, 0.0f, -forward.X);
            Vector3f horizontalVelocity = (right * localMove.X + forward * localMove.Z) * speed;

            float verticalVelocity = state.Velocity.Y;
            if (state.IsGrounded && verticalVelocity < 0.0f)
            {
                verticalVelocity = 0.0f;
            }

            if (input.JumpPressed && state.IsGrounded && !state.IsCrouching)
            {
                verticalVelocity = _config.JumpVelocity;
                state.IsGrounded = false;
            }
            else
            {
                verticalVelocity += _config.Gravity * deltaSeconds;
            }

            state.Velocity = new Vector3f(horizontalVelocity.X, verticalVelocity, horizontalVelocity.Z);
            state.Position += state.Velocity * deltaSeconds;

            if (state.Position.Y <= 0.0f)
            {
                state.Position = new Vector3f(state.Position.X, 0.0f, state.Position.Z);
                state.Velocity = new Vector3f(state.Velocity.X, 0.0f, state.Velocity.Z);
                state.IsGrounded = true;
            }

            return state;
        }

        private static Vector3f ClampMagnitude(Vector3f value, float maxMagnitude)
        {
            float magnitude = value.Magnitude;
            if (magnitude <= maxMagnitude || magnitude <= 0.0f)
            {
                return value;
            }

            return value / magnitude * maxMagnitude;
        }

        private static float Clamp(float value, float min, float max)
        {
            if (value < min)
            {
                return min;
            }

            return value > max ? max : value;
        }

        private static float WrapDegrees(float degrees)
        {
            while (degrees > 180.0f)
            {
                degrees -= 360.0f;
            }

            while (degrees < -180.0f)
            {
                degrees += 360.0f;
            }

            return degrees;
        }
    }
}
