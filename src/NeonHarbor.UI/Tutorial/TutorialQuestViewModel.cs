using NeonHarbor.Gameplay.Quests;

namespace NeonHarbor.UI.Tutorial;

public sealed class TutorialQuestViewModel
{
    private readonly QuestProgressService questService;
    private readonly string questId;

    public TutorialQuestViewModel(QuestProgressService questService, string questId = TutorialQuestDefinitions.OnboardingQuestId)
    {
        this.questService = questService ?? throw new ArgumentNullException(nameof(questService));
        this.questId = questId;
    }

    public TutorialStepCard GetCurrentCard()
    {
        QuestStepDefinition? step = questService.GetCurrentStep(questId);
        if (step is null)
        {
            return TutorialStepCard.Hidden;
        }

        return new TutorialStepCard(
            true,
            questId,
            step.Id,
            step.Title,
            step.ObjectiveText,
            step.PlaceholderDialogue,
            step.BlockedHint);
    }

    public string GetHintForBlockedStep()
    {
        return questService.GetBlockedHint(questId);
    }
}

public sealed record TutorialStepCard(
    bool Visible,
    string QuestId,
    string StepId,
    string Title,
    string ObjectiveText,
    string PlaceholderDialogue,
    string BlockedHint)
{
    public static TutorialStepCard Hidden { get; } = new(false, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);
}
