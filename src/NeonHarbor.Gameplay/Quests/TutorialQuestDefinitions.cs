namespace NeonHarbor.Gameplay.Quests;

public static class TutorialQuestDefinitions
{
    public const string OnboardingQuestId = "quest.tutorial.raincheck";

    public static QuestDefinition CreateOnboardingQuest()
    {
        return new QuestDefinition(
            OnboardingQuestId,
            "Raincheck at Tide Motel",
            "Jetty leaves a cracked phone and a Tide Motel keycard envelope under the harbor rain sign.",
            new[]
            {
                Step(
                    "step.tutorial.move",
                    "Find Your Feet",
                    "Move around the Rust Quay motel lot.",
                    TutorialQuestSignals.Moved,
                    "Use the movement controls before checking the phone.",
                    "Jetty: Start with your shoes. The city can wait ten seconds."),
                Step(
                    "step.tutorial.phone",
                    "Answer the Borrowed Phone",
                    "Open the phone and read Jetty's pinned message.",
                    TutorialQuestSignals.PhoneOpened,
                    "Open the phone from the motel lot.",
                    "Jetty: If the screen flickers, tap the corner. It likes encouragement."),
                Step(
                    "step.tutorial.collect_cash",
                    "Collect the Tide Envelope",
                    "Collect the starting cash hidden at the Tide Motel desk.",
                    TutorialQuestSignals.StartingCashCollected,
                    "The envelope is at the motel desk. Pick it up before shopping.",
                    "Jetty: I left enough for a starter kit, supplies, and one bad coffee.",
                    new[] { new QuestRewardDefinition("reward.tutorial.starting_cash", QuestRewardKind.Cash, 220) }),
                Step(
                    "step.tutorial.buy_supplies",
                    "Buy Starter Supplies",
                    "Buy a fictional Bloom starter kit and pouches from the Quaystop counter.",
                    TutorialQuestSignals.SuppliesBought,
                    "Bring cash to Quaystop and buy the fictional Bloom starter kit plus pouches.",
                    "Mara: The seafoam kit is legal-ish as long as nobody asks poetic questions."),
                Step(
                    "step.tutorial.produce_bloom",
                    "Start the First Bloom",
                    "Use the starter station to produce your first Seafoam Bloom Goods.",
                    TutorialQuestSignals.FirstBloomProduced,
                    "Load the starter kit into the grow pod and wait for the fictional Bloom output.",
                    "Jetty: Keep it simple. Bloom Goods are a game system, not a chemistry lesson."),
                Step(
                    "step.tutorial.package_bloom",
                    "Package the Goods",
                    "Package the first Bloom Goods into pouches.",
                    TutorialQuestSignals.BloomPackaged,
                    "Use the packaging bench with empty pouches and the finished Bloom Goods.",
                    "Mara: Loose goods make people nervous. Pouches make people organized."),
                Step(
                    "step.tutorial.free_sample",
                    "Offer a Free Sample",
                    "Give Mira Ash a free sample to unlock her as a customer.",
                    TutorialQuestSignals.FreeSampleGiven,
                    "Find Mira near the vending lights and give a packaged free sample.",
                    "Mira: First one is a handshake. After that, I pay like everybody else.",
                    new[] { new QuestRewardDefinition("reward.tutorial.mira_known", QuestRewardKind.CustomerKnown, targetId: "mira_ash") }),
                Step(
                    "step.tutorial.first_sale",
                    "Complete the First Sale",
                    "Complete Mira's first paid order.",
                    TutorialQuestSignals.FirstSaleCompleted,
                    "Wait for Mira's order message, bring a pouch, and complete the sale.",
                    "Mira: Not bad. Rust Quay may have standards after all.",
                    new[] { new QuestRewardDefinition("reward.tutorial.sale_bonus", QuestRewardKind.Cash, 40) }),
                Step(
                    "step.tutorial.deposit_cash",
                    "Deposit Cash",
                    "Deposit cash at an ATM so it becomes account balance.",
                    TutorialQuestSignals.CashDeposited,
                    "Use the motel row ATM and deposit enough cash for the room purchase.",
                    "Jetty: Cash buys snacks. Account balance buys doors."),
                Step(
                    "step.tutorial.buy_tide_room",
                    "Buy the Tide Motel Room",
                    "Buy the Tide Motel Room as your first safehouse.",
                    TutorialQuestSignals.TideMotelPurchased,
                    "Deposit enough funds, then buy the Tide Motel Room from the property screen.",
                    "Jetty: Congratulations. The rain has somewhere to knock now.",
                    new[] { new QuestRewardDefinition("reward.tutorial.complete_flag", QuestRewardKind.StoryFlag, targetId: "story.tutorial_complete") })
            });
    }

    private static QuestStepDefinition Step(
        string id,
        string title,
        string objectiveText,
        string signalId,
        string blockedHint,
        string dialogue,
        IEnumerable<QuestRewardDefinition>? rewards = null)
    {
        return new QuestStepDefinition(
            id,
            title,
            objectiveText,
            signalId,
            blockedHint: blockedHint,
            placeholderDialogue: dialogue,
            rewards: rewards);
    }
}

public static class TutorialQuestSignals
{
    public const string Moved = "tutorial.moved";
    public const string PhoneOpened = "tutorial.phone_opened";
    public const string StartingCashCollected = "tutorial.starting_cash_collected";
    public const string SuppliesBought = "tutorial.supplies_bought";
    public const string FirstBloomProduced = "tutorial.first_bloom_produced";
    public const string BloomPackaged = "tutorial.bloom_packaged";
    public const string FreeSampleGiven = "tutorial.free_sample_given";
    public const string FirstSaleCompleted = "tutorial.first_sale_completed";
    public const string CashDeposited = "tutorial.cash_deposited";
    public const string TideMotelPurchased = "tutorial.tide_motel_purchased";
}
