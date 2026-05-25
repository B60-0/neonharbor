using NeonHarbor.Gameplay.Shared;
using CoreStableId = NeonHarbor.Core.Contracts.StableId;

namespace NeonHarbor.Gameplay.Player
{
    public sealed class PlayerContext
    {
        public PlayerContext(string playerId)
        {
            PlayerId = new CoreStableId(playerId).Value;
        }

        public string PlayerId { get; }
        public string? ActiveVehicleId { get; private set; }
        public string? HidingSpotId { get; private set; }
        public Vector3f Position { get; set; }
        public Vector3f Forward { get; set; } = Vector3f.Forward;
        public bool IsCrouching { get; set; }
        public bool IsGrounded { get; set; } = true;

        public bool IsInVehicle
        {
            get { return ActiveVehicleId != null; }
        }

        public bool IsHidden
        {
            get { return HidingSpotId != null; }
        }

        public void EnterVehicle(string vehicleId)
        {
            ActiveVehicleId = new CoreStableId(vehicleId).Value;
            HidingSpotId = null;
        }

        public void ExitVehicle()
        {
            ActiveVehicleId = null;
        }

        public void EnterHidingSpot(string hidingSpotId)
        {
            HidingSpotId = new CoreStableId(hidingSpotId).Value;
        }

        public void ExitHidingSpot()
        {
            HidingSpotId = null;
        }
    }
}
