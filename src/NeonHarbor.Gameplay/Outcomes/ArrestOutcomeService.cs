using System;
using System.Collections.Generic;
using NeonHarbor.Gameplay.Combat;
using NeonHarbor.Gameplay.Economy;

namespace NeonHarbor.Gameplay.Outcomes
{
    public sealed class ArrestOutcomeService
    {
        private readonly RespawnPointRegistry respawnPoints;
        private readonly IReadOnlyList<IConfiscationHook> confiscationHooks;

        public ArrestOutcomeService(
            RespawnPointRegistry respawnPoints,
            IEnumerable<IConfiscationHook>? confiscationHooks = null)
        {
            this.respawnPoints = respawnPoints ?? throw new ArgumentNullException(nameof(respawnPoints));
            this.confiscationHooks = new List<IConfiscationHook>(confiscationHooks ?? Array.Empty<IConfiscationHook>());
        }

        public ArrestOutcomeResult ResolveArrest(
            PlayerHealthState player,
            MoneyWallet wallet,
            ArrestOutcomeDefinition definition)
        {
            if (player == null)
            {
                throw new ArgumentNullException(nameof(player));
            }

            if (definition == null)
            {
                throw new ArgumentNullException(nameof(definition));
            }

            int paid = OutcomePayment.PayBestEffort(wallet, definition.FineAmount);
            var context = new ConfiscationContext(definition.OutcomeId, player.EntityId, definition.ConfiscationReasonId);
            var confiscated = new List<ConfiscationResult>();
            foreach (IConfiscationHook hook in confiscationHooks)
            {
                confiscated.Add(hook.Confiscate(context));
            }

            RespawnPointDefinition respawnPoint = respawnPoints.GetRequired(definition.RespawnPointId);
            player.RestoreToMax();

            return new ArrestOutcomeResult(definition.OutcomeId, definition.FineAmount, paid, respawnPoint, confiscated);
        }
    }
}
