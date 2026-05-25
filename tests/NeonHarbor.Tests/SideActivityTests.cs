using NeonHarbor.Gameplay.Economy;
using NeonHarbor.Gameplay.Rivals;
using NeonHarbor.Gameplay.SideActivities;
using NeonHarbor.UI.Minigames;

namespace NeonHarbor.Tests
{
    internal static class SideActivityTests
    {
        public static void PickpocketTimingOutcomesDriveNpcAndPolice()
        {
            PickpocketService service = new PickpocketService();
            PickpocketTargetItem target = new PickpocketTargetItem("valuable_lumen_watch", "Lumen Watch", 140, 0.35f);
            PickpocketTimingConfig timing = new PickpocketTimingConfig(
                baseGreenZoneSize: 0.50f,
                itemValueDifficulty: 0.25f,
                playerSkillBonus: 0.125f,
                stealthBonus: 0.125f);

            PickpocketAttemptResult success = service.Attempt(target, timing, tapPosition01: 0.74f, policeCallRoll01: 0.99f);
            PickpocketTimingConfig lowValueTiming = PickpocketTimingConfig.FromTargetValue(
                new PickpocketTargetItem("valuable_pocket_token", "Pocket Token", 0, 0.0f),
                baseGreenZoneSize: 0.50f,
                playerSkillBonus: 0.125f,
                stealthBonus: 0.0f,
                valueAtMaximumDifficulty: 400,
                maximumItemValueDifficulty: 0.50f);
            PickpocketTimingConfig highValueTiming = PickpocketTimingConfig.FromTargetValue(
                new PickpocketTargetItem("valuable_lumen_bracelet", "Lumen Bracelet", 400, 0.0f),
                baseGreenZoneSize: 0.50f,
                playerSkillBonus: 0.125f,
                stealthBonus: 0.0f,
                valueAtMaximumDifficulty: 400,
                maximumItemValueDifficulty: 0.50f);

            TestAssert.True(success.Success, "Tap inside the calculated green-zone should succeed.");
            TestAssert.Equal(0.50f, success.GreenZoneSize, "Green-zone should use base size, value difficulty, skill, and stealth.");
            TestAssert.True(highValueTiming.CalculateGreenZoneSize() < lowValueTiming.CalculateGreenZoneSize(), "Higher item value should shrink the derived green-zone.");
            TestAssert.True(success.ItemAwarded, "Successful pickpocket should award the target item.");
            TestAssert.Equal(PickpocketNpcReaction.None, success.NpcReaction, "Successful pickpocket should not trigger an NPC reaction.");

            PickpocketAttemptResult failure = service.Attempt(target, timing, tapPosition01: 0.95f, policeCallRoll01: 0.20f);

            TestAssert.False(failure.Success, "Tap outside the green-zone should fail.");
            TestAssert.True(string.IsNullOrEmpty(failure.Error), "Timing failure should be a valid failed attempt, not an invalid command.");
            TestAssert.False(failure.ItemAwarded, "Failed pickpocket should not award the target item.");
            TestAssert.Equal(PickpocketNpcReaction.CallsOut, failure.NpcReaction, "Failure with a police call should produce the stronger NPC reaction.");
            TestAssert.True(failure.PoliceCalled, "Police roll below target risk should call police.");
            TestAssert.Equal(0.35f, failure.PoliceRiskChance, "Outcome should expose the configured police risk.");
        }

        public static void UiTimingMinigameEvaluatesGreenZone()
        {
            PickpocketTimingMinigame minigame = new PickpocketTimingMinigame(greenZoneCenter01: 0.25f, greenZoneSize01: 0.50f);

            TestAssert.Equal(0.0f, minigame.GreenZone.Start01, "UI band should clamp the start to the visible timing bar.");
            TestAssert.Equal(0.50f, minigame.GreenZone.End01, "UI band should calculate the visible end.");
            TestAssert.True(minigame.EvaluateTap(0.49f), "Tap in the UI green-zone should succeed.");
            TestAssert.False(minigame.EvaluateTap(0.75f), "Tap outside the UI green-zone should fail.");
        }

        public static void CasinoHighCardHandlesWinPushAndLoss()
        {
            MoneyWallet wallet = new MoneyWallet();
            wallet.AddCash(100);
            CasinoGameDefinition game = new CasinoGameDefinition("casino_high_card", "High Card", minimumWager: 5, maximumWager: 50, winMultiplier: 2);
            SimpleCasinoService service = new SimpleCasinoService();

            CasinoRoundResult win = service.PlayHighCard(wallet, game, wager: 10, playerCard: 12, houseCard: 8);
            CasinoRoundResult push = service.PlayHighCard(wallet, game, wager: 10, playerCard: 7, houseCard: 7);
            CasinoRoundResult loss = service.PlayHighCard(wallet, game, wager: 10, playerCard: 3, houseCard: 11);

            TestAssert.True(win.Success, "Winning casino round should succeed.");
            TestAssert.True(win.Won, "Higher player card should win.");
            TestAssert.Equal(10, win.NetCashDelta, "Two-times payout should net one wager after stake is paid.");
            TestAssert.True(push.Push, "Equal cards should push.");
            TestAssert.Equal(0, push.NetCashDelta, "Push should return the original wager.");
            TestAssert.False(loss.Won, "Lower player card should lose.");
            TestAssert.Equal(-10, loss.NetCashDelta, "Loss should cost the wager.");
            TestAssert.Equal(100, wallet.Cash, "Win, push, and loss sequence should end at the starting cash.");
        }

        public static void PawnValuationPaysConditionAdjustedCash()
        {
            MoneyWallet wallet = new MoneyWallet();
            PawnShopDefinition shop = new PawnShopDefinition("pawn_rust_quay", "Rust Quay Pawn", "rust_quay", valuationMultiplier: 0.60f);
            PawnableItemDefinition item = new PawnableItemDefinition("valuable_sunspoke_radio", "Sunspoke Radio", basePawnValue: 100);
            PawnShopService service = new PawnShopService();

            PawnSaleQuote quote = service.Sell(wallet, shop, item, quantity: 3, condition01: 0.50f);

            TestAssert.True(quote.Success, "Pawn sale should succeed.");
            TestAssert.Equal(30, quote.UnitValue, "Pawn unit value should use base value, shop multiplier, and condition.");
            TestAssert.Equal(90, quote.TotalValue, "Pawn total should multiply unit value by quantity.");
            TestAssert.Equal(90, wallet.Cash, "Pawn sale should add cash to the wallet.");
        }

        public static void TrashDepositsPayAcceptedItems()
        {
            MoneyWallet wallet = new MoneyWallet();
            TrashItemDefinition item = new TrashItemDefinition("trash_glow_can", "Glow Can", cashValue: 3);
            TrashForCashMachineDefinition machine = new TrashForCashMachineDefinition(
                "trash_machine_rust_quay",
                "Rust Quay Recycler",
                "rust_quay",
                new[] { "trash_glow_can" });
            TrashForCashMachineState state = new TrashForCashMachineState("trash_machine_rust_quay");
            TrashForCashService service = new TrashForCashService();
            SideActivityCatalog catalog = new SideActivityCatalog(
                trashItems: new[] { item },
                trashMachines: new[] { machine });

            TestAssert.True(catalog.TryGetTrashItem("trash_glow_can", out TrashItemDefinition catalogItem), "Trash item should be discoverable through the side-activity catalog.");
            TestAssert.True(catalog.TryGetTrashMachine("trash_machine_rust_quay", out TrashForCashMachineDefinition catalogMachine), "Trash machine should be discoverable through the side-activity catalog.");

            TrashDepositResult result = service.Deposit(wallet, catalogMachine, state, catalogItem, quantity: 4, currentMinute: 24);

            TestAssert.True(result.Success, "Trash deposit should accept configured trash item.");
            TestAssert.Equal(12, result.CashPaid, "Trash deposit should pay item value times quantity.");
            TestAssert.Equal(12, wallet.Cash, "Trash deposit should add cash to the wallet.");
            TestAssert.Equal(4, state.TotalItemsDeposited, "Trash machine should persist deposited quantity.");
            TestAssert.Equal(24L, state.LastDepositMinute, "Trash machine should persist the last deposit minute.");
        }

        public static void GraffitiReducesInfluenceAndAwardsXp()
        {
            GraffitiSpotDefinition spot = new GraffitiSpotDefinition(
                "graffiti_rust_quay_billboard",
                "Rust Quay Billboard",
                "rust_quay",
                rivalInfluenceReduction: 20,
                xpReward: 25);
            RivalFactionService rivals = new RivalFactionService();
            rivals.EnsureDistrict("rust_quay", startingInfluence: 15);
            GraffitiService service = new GraffitiService();

            GraffitiActionResult result = service.Tag(spot, rivals, currentMinute: 200);

            TestAssert.True(result.Success, "Graffiti action should succeed in the matching district.");
            TestAssert.Equal(15, result.RivalInfluenceReduced, "Graffiti should reduce only the remaining rival influence.");
            TestAssert.Equal(0, rivals.GetInfluence("rust_quay"), "Rival influence should not go below zero.");
            TestAssert.Equal(25, result.XpAwarded, "Graffiti should award configured XP.");
        }

        public static void VandalismDisablesMachineForADayAndCreatesPoliceRisk()
        {
            VandalizableMachineDefinition atm = new VandalizableMachineDefinition(
                "atm_rust_quay_motel",
                "Motel ATM",
                "rust_quay",
                VandalizableMachineKind.Atm,
                policeRiskChance: 0.40f);
            VandalizableMachineState state = new VandalizableMachineState("atm_rust_quay_motel");
            MachineVandalismService service = new MachineVandalismService();

            VandalismResult result = service.Vandalize(atm, state, currentMinute: 100, policeRiskRoll01: 0.10f);

            TestAssert.True(result.Success, "Vandalism should succeed while the machine is enabled.");
            TestAssert.Equal(1540L, result.DisabledUntilMinute, "Vandalism should disable the machine for one in-game day.");
            TestAssert.True(result.PoliceRiskCreated, "Police roll below configured chance should create police risk.");
            TestAssert.True(state.IsDisabled(1539), "Machine should remain disabled before the timer expires.");
            TestAssert.False(state.IsDisabled(1540), "Machine should re-enable when the disabled timer reaches its end.");
        }
    }
}
