using NeonHarbor.Gameplay.Combat;
using NeonHarbor.Gameplay.Economy;
using NeonHarbor.Gameplay.Outcomes;
using NeonHarbor.Gameplay.Shared;

namespace NeonHarbor.Tests.Combat
{
    internal static class CombatOutcomeTests
    {
        public static void DamageReducesPlayerHealth()
        {
            var player = new PlayerHealthState("player.primary", 100);
            var service = new HealthService();
            var damage = new DamageRequest("npc.test", "player.primary", 35, DamageKind.Impact);

            DamageResult result = service.ApplyDamage(player, damage, currentDay: 2, worldMinute: 620);

            TestAssert.Equal(35, result.DamageApplied, "Damage result should report applied damage.");
            TestAssert.Equal(65, player.CurrentHealth, "Player health should be reduced by damage.");
            TestAssert.False(player.IsKnockedOut, "Player should remain active above zero health.");
        }

        public static void KnockoutMarksNpcUnavailableForDay()
        {
            var npc = new NpcHealthState("npc.harbor_patron", 40);
            var service = new HealthService();
            var damage = new DamageRequest("player.primary", "npc.harbor_patron", 45, DamageKind.PlaceholderMelee);

            DamageResult result = service.ApplyDamage(npc, damage, currentDay: 3, worldMinute: 1040);

            TestAssert.True(result.CausedKnockout, "Damage should cause knockout when health reaches zero.");
            TestAssert.Equal(0, npc.CurrentHealth, "NPC health should clamp at zero.");
            TestAssert.True(npc.IsKnockedOut, "NPC should enter knockout state.");
            TestAssert.True(npc.IsUnavailableForDay, "NPC should be unavailable for the current day after knockout.");
            TestAssert.Equal(3, npc.UnavailableDay, "Unavailable day should be recorded deterministically.");
        }

        public static void NonLethalPoliceToolCanKnockOutPlayer()
        {
            var player = new PlayerHealthState("player.primary", 25);
            var registry = new NonLethalPoliceToolRegistry(new[]
            {
                new NonLethalPoliceToolDefinition("police_tool.pulse_cuff", "Pulse Cuff", 30)
            });
            var tools = new NonLethalPoliceToolService(registry, new HealthService());

            DamageResult result = tools.ApplyTool("police_tool.pulse_cuff", "npc.officer_test", player, currentDay: 4, worldMinute: 1440);

            TestAssert.True(result.CausedKnockout, "Non-lethal police tool should use normal knockout rules.");
            TestAssert.True(player.IsKnockedOut, "Player should be knocked out by sufficient non-lethal tool damage.");
        }

        public static void ArrestAppliesFineAndRespawn()
        {
            var player = new PlayerHealthState("player.primary", 100);
            var wallet = new MoneyWallet();
            wallet.SetCash(500);
            var service = new ArrestOutcomeService(CreateRespawns());
            var definition = new ArrestOutcomeDefinition(
                "outcome.arrest.standard",
                fineAmount: 275,
                respawnPointId: "respawn.holding_quay",
                confiscationReasonId: "confiscation.arrest_search");

            ArrestOutcomeResult result = service.ResolveArrest(player, wallet, definition);

            TestAssert.Equal(275, result.FineAssessed, "Arrest should assess configured fine.");
            TestAssert.Equal(275, result.FinePaid, "Arrest should pay fine from available wallet funds.");
            TestAssert.Equal(225, wallet.Cash, "Wallet cash should be reduced by the fine.");
            TestAssert.Equal("respawn.holding_quay", result.RespawnPoint.RespawnPointId, "Arrest should resolve configured respawn point.");
            TestAssert.Equal(0, result.OutstandingFine, "Fully paid fine should not leave outstanding balance.");
        }

        public static void HospitalOutcomeAppliesBillAndRestoresPlayer()
        {
            var player = new PlayerHealthState("player.primary", 80);
            var health = new HealthService();
            health.ApplyDamage(
                player,
                new DamageRequest("world.fall_placeholder", "player.primary", 90, DamageKind.Environmental),
                currentDay: 5,
                worldMinute: 1800);
            var wallet = new MoneyWallet();
            wallet.SetCash(300);
            var service = new HospitalOutcomeService(CreateRespawns());
            var definition = new HospitalOutcomeDefinition(
                "outcome.hospital.standard",
                billAmount: 125,
                respawnPointId: "respawn.clinic_quay");

            HospitalOutcomeResult result = service.ResolveHospitalVisit(player, wallet, definition);

            TestAssert.Equal(125, result.BillAssessed, "Hospital should assess configured bill.");
            TestAssert.Equal(125, result.BillPaid, "Hospital should collect bill from available wallet funds.");
            TestAssert.Equal(175, wallet.Cash, "Wallet cash should be reduced by the bill.");
            TestAssert.Equal(80, player.CurrentHealth, "Hospital outcome should restore player health.");
            TestAssert.False(player.IsKnockedOut, "Hospital outcome should clear player knockout state.");
            TestAssert.Equal("respawn.clinic_quay", result.RespawnPoint.RespawnPointId, "Hospital should resolve configured respawn point.");
        }

        public static void ArrestInvokesConfiscationHook()
        {
            var player = new PlayerHealthState("player.primary", 100);
            var wallet = new MoneyWallet();
            wallet.SetCash(100);
            var hook = new RecordingConfiscationHook("hook.test_inventory", 2);
            var service = new ArrestOutcomeService(CreateRespawns(), new[] { hook });
            var definition = new ArrestOutcomeDefinition(
                "outcome.arrest.standard",
                fineAmount: 10,
                respawnPointId: "respawn.holding_quay",
                confiscationReasonId: "confiscation.arrest_search");

            ArrestOutcomeResult result = service.ResolveArrest(player, wallet, definition);

            TestAssert.True(hook.WasCalled, "Confiscation hook should be called during arrest.");
            TestAssert.Equal("player.primary", hook.LastSubjectEntityId, "Confiscation hook should receive arrested player ID.");
            TestAssert.Equal("confiscation.arrest_search", hook.LastReasonId, "Confiscation hook should receive configured reason ID.");
            TestAssert.Equal(1, result.ConfiscationResults.Count, "Arrest result should expose hook results.");
            TestAssert.Equal(2, result.ConfiscationResults[0].ItemsConfiscated, "Arrest should preserve confiscation result counts.");
        }

        public static void NpcUnavailableForDayResetsOnNextDay()
        {
            var npc = new NpcHealthState("npc.harbor_patron", 35);
            var service = new HealthService();
            service.ApplyDamage(
                npc,
                new DamageRequest("player.primary", "npc.harbor_patron", 50, DamageKind.PlaceholderRanged),
                currentDay: 7,
                worldMinute: 2040);

            bool sameDayReset = npc.ResetAvailabilityForDay(7);
            bool nextDayReset = npc.ResetAvailabilityForDay(8);

            TestAssert.False(sameDayReset, "NPC should remain unavailable on the knockout day.");
            TestAssert.True(nextDayReset, "NPC should become available on the next day.");
            TestAssert.False(npc.IsUnavailableForDay, "NPC unavailable flag should clear after day reset.");
            TestAssert.Equal(35, npc.CurrentHealth, "NPC health should restore when daily availability resets.");
            TestAssert.False(npc.IsKnockedOut, "NPC knockout state should clear when availability resets.");
        }

        private static RespawnPointRegistry CreateRespawns()
        {
            return new RespawnPointRegistry(new[]
            {
                new RespawnPointDefinition(
                    "respawn.holding_quay",
                    "Quay Holding Room",
                    RespawnPointKind.Holding,
                    "district.rust_quay",
                    new Vector3f(3f, 0f, 8f)),
                new RespawnPointDefinition(
                    "respawn.clinic_quay",
                    "Quay Night Clinic",
                    RespawnPointKind.Hospital,
                    "district.rust_quay",
                    new Vector3f(12f, 0f, 2f))
            });
        }

        private sealed class RecordingConfiscationHook : IConfiscationHook
        {
            private readonly int itemsConfiscated;

            public RecordingConfiscationHook(string hookId, int itemsConfiscated)
            {
                HookId = hookId;
                this.itemsConfiscated = itemsConfiscated;
            }

            public string HookId { get; }

            public bool WasCalled { get; private set; }

            public string LastSubjectEntityId { get; private set; } = string.Empty;

            public string LastReasonId { get; private set; } = string.Empty;

            public ConfiscationResult Confiscate(ConfiscationContext context)
            {
                WasCalled = true;
                LastSubjectEntityId = context.SubjectEntityId;
                LastReasonId = context.ReasonId;
                return new ConfiscationResult(HookId, itemsConfiscated, "test hook");
            }
        }
    }
}
