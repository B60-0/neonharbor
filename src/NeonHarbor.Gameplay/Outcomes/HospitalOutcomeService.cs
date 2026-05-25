using System;
using NeonHarbor.Gameplay.Combat;
using NeonHarbor.Gameplay.Economy;

namespace NeonHarbor.Gameplay.Outcomes
{
    public sealed class HospitalOutcomeService
    {
        private readonly RespawnPointRegistry respawnPoints;

        public HospitalOutcomeService(RespawnPointRegistry respawnPoints)
        {
            this.respawnPoints = respawnPoints ?? throw new ArgumentNullException(nameof(respawnPoints));
        }

        public HospitalOutcomeResult ResolveHospitalVisit(
            PlayerHealthState player,
            MoneyWallet wallet,
            HospitalOutcomeDefinition definition)
        {
            if (player == null)
            {
                throw new ArgumentNullException(nameof(player));
            }

            if (definition == null)
            {
                throw new ArgumentNullException(nameof(definition));
            }

            int paid = OutcomePayment.PayBestEffort(wallet, definition.BillAmount);
            RespawnPointDefinition respawnPoint = respawnPoints.GetRequired(definition.RespawnPointId);
            player.RestoreToMax();

            return new HospitalOutcomeResult(definition.OutcomeId, definition.BillAmount, paid, respawnPoint);
        }
    }
}
