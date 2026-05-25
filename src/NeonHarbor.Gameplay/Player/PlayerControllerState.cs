using NeonHarbor.Gameplay.Shared;

namespace NeonHarbor.Gameplay.Player
{
    public sealed class PlayerControllerState
    {
        public Vector3f Position { get; set; }
        public Vector3f Velocity { get; set; }
        public float YawDegrees { get; set; }
        public float PitchDegrees { get; set; }
        public bool IsGrounded { get; set; } = true;
        public bool IsCrouching { get; set; }
        public bool IsSprinting { get; set; }
        public float CapsuleHeight { get; set; } = 1.8f;

        public Vector3f Forward
        {
            get { return Vector3f.FromYaw(YawDegrees); }
        }
    }
}
