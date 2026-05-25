namespace NeonHarbor.Gameplay.Player
{
    public sealed class PlayerControllerConfig
    {
        public float WalkSpeed { get; set; } = 4.2f;
        public float SprintSpeed { get; set; } = 6.7f;
        public float CrouchSpeed { get; set; } = 2.1f;
        public float JumpVelocity { get; set; } = 5.4f;
        public float Gravity { get; set; } = -18.0f;
        public float LookSensitivity { get; set; } = 0.11f;
        public float MinPitchDegrees { get; set; } = -85.0f;
        public float MaxPitchDegrees { get; set; } = 85.0f;
        public float StandingHeight { get; set; } = 1.8f;
        public float CrouchingHeight { get; set; } = 1.15f;
    }
}
