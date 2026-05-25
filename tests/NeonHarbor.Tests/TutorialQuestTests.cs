using System.Linq;
using NeonHarbor.Core.Save;
using NeonHarbor.Gameplay.Quests;
using NeonHarbor.UI.Tutorial;

namespace NeonHarbor.Tests;

internal static class TutorialQuestTests
{
    public static void ProgressesThroughOnboardingSteps()
    {
        QuestProgressService service = CreateStartedService();
        QuestRewardLedger rewards = new();

        TestAssert.Equal("step.tutorial.move", service.GetCurrentStep(TutorialQuestDefinitions.OnboardingQuestId)?.Id, "Tutorial should start with movement.");

        Complete(service, TutorialQuestSignals.Moved, rewards);
        TestAssert.Equal("step.tutorial.phone", service.GetCurrentStep(TutorialQuestDefinitions.OnboardingQuestId)?.Id, "Phone step should follow movement.");

        Complete(service, TutorialQuestSignals.PhoneOpened, rewards);
        Complete(service, TutorialQuestSignals.StartingCashCollected, rewards);
        Complete(service, TutorialQuestSignals.SuppliesBought, rewards);
        Complete(service, TutorialQuestSignals.FirstBloomProduced, rewards);
        Complete(service, TutorialQuestSignals.BloomPackaged, rewards);
        Complete(service, TutorialQuestSignals.FreeSampleGiven, rewards);
        Complete(service, TutorialQuestSignals.FirstSaleCompleted, rewards);
        Complete(service, TutorialQuestSignals.CashDeposited, rewards);

        QuestSignalResult final = service.RecordSignal(TutorialQuestSignals.TideMotelPurchased, rewards);

        TestAssert.True(final.Accepted, "Final motel purchase signal should be accepted.");
        TestAssert.True(final.CompletedStep, "Final signal should complete a step.");
        TestAssert.True(final.CompletedQuest, "Final signal should complete the tutorial quest.");
        TestAssert.Equal(null, service.GetCurrentStep(TutorialQuestDefinitions.OnboardingQuestId), "Completed tutorial should not expose a current step.");
    }

    public static void PersistsQuestProgressThroughSaveRoundTrip()
    {
        QuestProgressService service = CreateStartedService();
        QuestRewardLedger rewards = new();
        Complete(service, TutorialQuestSignals.Moved, rewards);
        Complete(service, TutorialQuestSignals.PhoneOpened, rewards);
        Complete(service, TutorialQuestSignals.StartingCashCollected, rewards);

        var serializer = new SaveGameSerializer();
        var save = new SaveGame { Quests = service.State.ToSaveState() };
        SaveGame restoredSave = serializer.Deserialize(serializer.Serialize(save));
        QuestProgressService restoredService = new(
            QuestCatalog.CreateDefaultTutorialCatalog(),
            QuestProgressState.FromSaveState(restoredSave.Quests));

        TestAssert.Equal("step.tutorial.buy_supplies", restoredService.GetCurrentStep(TutorialQuestDefinitions.OnboardingQuestId)?.Id, "Save/load should preserve the next tutorial step.");
        TestAssert.True(restoredSave.Quests.Entries.Single().CompletedStepIds.Contains("step.tutorial.collect_cash"), "Completed step IDs should persist.");
        TestAssert.True(restoredSave.Quests.Entries.Single().GrantedRewardIds.Contains("reward.tutorial.starting_cash"), "Granted reward IDs should persist.");
    }

    public static void GrantsTutorialRewardsOnce()
    {
        QuestProgressService service = CreateStartedService();
        QuestRewardLedger rewards = new();

        Complete(service, TutorialQuestSignals.Moved, rewards);
        Complete(service, TutorialQuestSignals.PhoneOpened, rewards);
        QuestSignalResult cashStep = service.RecordSignal(TutorialQuestSignals.StartingCashCollected, rewards);

        TestAssert.True(cashStep.GrantedRewardIds.Contains("reward.tutorial.starting_cash"), "Collecting the envelope should grant its reward ID.");
        TestAssert.Equal(220, rewards.Cash, "Collecting starting cash should grant cash through the reward sink.");

        QuestSignalResult duplicateCashSignal = service.RecordSignal(TutorialQuestSignals.StartingCashCollected, rewards);
        TestAssert.False(duplicateCashSignal.Accepted, "Repeating an already completed signal should not be accepted for the next step.");
        TestAssert.Equal(220, rewards.Cash, "Completed step rewards must not be granted twice.");

        Complete(service, TutorialQuestSignals.SuppliesBought, rewards);
        Complete(service, TutorialQuestSignals.FirstBloomProduced, rewards);
        Complete(service, TutorialQuestSignals.BloomPackaged, rewards);
        QuestSignalResult sampleStep = service.RecordSignal(TutorialQuestSignals.FreeSampleGiven, rewards);

        TestAssert.True(sampleStep.GrantedRewardIds.Contains("reward.tutorial.mira_known"), "Free sample step should grant the customer-known reward.");
        TestAssert.True(rewards.KnownCustomerIds.Contains("mira_ash"), "Mira should be marked known by the reward sink.");
    }

    public static void ReturnsBlockedStepHintsAndTutorialCard()
    {
        QuestProgressService service = CreateStartedService();
        TutorialQuestViewModel viewModel = new(service);

        QuestSignalResult blocked = service.RecordSignal(TutorialQuestSignals.SuppliesBought);
        TutorialStepCard card = viewModel.GetCurrentCard();

        TestAssert.False(blocked.Accepted, "Buying supplies before movement should be blocked.");
        TestAssert.Equal("quest.step_blocked", blocked.Reason, "Blocked steps should return an explicit reason.");
        TestAssert.Equal("Use the movement controls before checking the phone.", blocked.BlockedHint, "Blocked result should include the current hint.");
        TestAssert.True(card.Visible, "Tutorial UI card should be visible while a step is active.");
        TestAssert.Equal("Find Your Feet", card.Title, "Tutorial UI card should mirror the current step title.");
        TestAssert.Equal(blocked.BlockedHint, viewModel.GetHintForBlockedStep(), "View model should expose the same blocked hint.");
    }

    private static QuestProgressService CreateStartedService()
    {
        QuestProgressService service = new(QuestCatalog.CreateDefaultTutorialCatalog());
        service.StartQuest(TutorialQuestDefinitions.OnboardingQuestId);
        return service;
    }

    private static void Complete(QuestProgressService service, string signalId, QuestRewardLedger rewards)
    {
        QuestSignalResult result = service.RecordSignal(signalId, rewards);
        TestAssert.True(result.Accepted, "Signal should be accepted: " + signalId);
        TestAssert.True(result.CompletedStep, "Signal should complete its step: " + signalId);
    }
}
