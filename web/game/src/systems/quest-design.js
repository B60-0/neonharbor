export const TUTORIAL_QUEST_ID = "quest.web.first_person_tutorial";

export const TUTORIAL_SIGNALS = Object.freeze({
  movement: "tutorial.movement_complete",
  phone: "tutorial.phone_opened",
  makeBatch: "tutorial.batch_made",
  firstSale: "tutorial.first_sale_complete",
  supplierDrop: "tutorial.supplier_drop_collected",
  brokerTick: "tutorial.broker_tick_complete",
  vehicleEnter: "tutorial.vehicle_entered",
  save: "tutorial.save_complete",
});

export const TUTORIAL_QUESTS = deepFreeze([
  {
    id: TUTORIAL_QUEST_ID,
    displayName: "First Night in Neon Harbor",
    summary: "A deterministic first-person onboarding chain for the browser slice.",
    startsActive: true,
    steps: [
      {
        id: "step.web_tutorial.movement",
        title: "Find Your Feet",
        objectiveText: "Move, look around, and interact with the starter lot.",
        completionSignalId: TUTORIAL_SIGNALS.movement,
        blockedHint: "Use the movement controls in the motel lot before opening other systems.",
        teaches: ["walk", "look", "interact"],
      },
      {
        id: "step.web_tutorial.phone",
        title: "Check the Phone",
        objectiveText: "Open the phone and review the active orders screen.",
        completionSignalId: TUTORIAL_SIGNALS.phone,
        blockedHint: "Open the phone from the first-person view.",
        teaches: ["phone", "orders"],
      },
      {
        id: "step.web_tutorial.make_batch",
        title: "Make a Starter Batch",
        objectiveText: "Use the starter station to make a batch of fictional Neon Goods.",
        completionSignalId: TUTORIAL_SIGNALS.makeBatch,
        blockedHint: "Use the safehouse station with starter supplies. Keep all product logic fictional.",
        teaches: ["station", "inventory", "fictional_goods"],
      },
      {
        id: "step.web_tutorial.first_sale",
        title: "Make the First Sale",
        objectiveText: "Complete the first customer order from the phone.",
        completionSignalId: TUTORIAL_SIGNALS.firstSale,
        blockedHint: "Bring one finished unit to the active customer order marker.",
        teaches: ["customer_order", "cash"],
      },
      {
        id: "step.web_tutorial.supplier_drop",
        title: "Collect a Supplier Drop",
        objectiveText: "Collect a fictional supplier drop and add it to inventory.",
        completionSignalId: TUTORIAL_SIGNALS.supplierDrop,
        blockedHint: "Use the map marker from the supplier message and collect the drop.",
        teaches: ["supplier", "drop_marker", "inventory"],
      },
      {
        id: "step.web_tutorial.broker_tick",
        title: "Let a Broker Work",
        objectiveText: "Run one broker sales tick and collect the result.",
        completionSignalId: TUTORIAL_SIGNALS.brokerTick,
        blockedHint: "Stock the broker, then advance one broker tick.",
        teaches: ["broker", "automation", "revenue_cut"],
      },
      {
        id: "step.web_tutorial.vehicle_enter",
        title: "Enter a Vehicle",
        objectiveText: "Enter the starter vehicle from first-person view.",
        completionSignalId: TUTORIAL_SIGNALS.vehicleEnter,
        blockedHint: "Find the starter vehicle marker and use interact to enter it.",
        teaches: ["vehicle", "enter_exit"],
      },
      {
        id: "step.web_tutorial.save",
        title: "Save the Night",
        objectiveText: "Save the game after completing the starter loop.",
        completionSignalId: TUTORIAL_SIGNALS.save,
        blockedHint: "Use the save command or save UI once the starter loop is complete.",
        teaches: ["save"],
      },
    ],
    rewards: [
      {
        id: "reward.web_tutorial.complete_flag",
        kind: "storyFlag",
        targetId: "story.web_first_person_tutorial_complete",
      },
    ],
  },
]);

export const DEFAULT_QUEST_STATE = deepFreeze({
  activeQuestId: TUTORIAL_QUEST_ID,
  completedStepIds: [],
  completedQuestIds: [],
  completedSignalIds: [],
  lastSignalId: null,
});

export function getCurrentStep(state = DEFAULT_QUEST_STATE, quests = TUTORIAL_QUESTS) {
  const quest = findQuest(state, quests);
  if (!quest || hasId(state?.completedQuestIds, quest.id)) {
    return null;
  }

  const completedStepIds = toSet(state?.completedStepIds);
  return quest.steps.find((step) => !completedStepIds.has(step.id)) || null;
}

export function applySignal(state = DEFAULT_QUEST_STATE, signal, quests = TUTORIAL_QUESTS) {
  const signalId = normalizeSignal(signal);
  const baseState = normalizeState(state, quests);
  const currentStep = getCurrentStep(baseState, quests);

  if (!signalId || !currentStep || currentStep.completionSignalId !== signalId) {
    return freezeQuestState({
      ...baseState,
      lastSignalId: signalId || baseState.lastSignalId,
    });
  }

  const completedStepIds = appendUnique(baseState.completedStepIds, currentStep.id);
  const completedSignalIds = appendUnique(baseState.completedSignalIds, signalId);
  const quest = findQuest(baseState, quests);
  const questComplete = quest.steps.every((step) => completedStepIds.includes(step.id));

  return freezeQuestState({
    ...baseState,
    completedStepIds,
    completedSignalIds,
    completedQuestIds: questComplete
      ? appendUnique(baseState.completedQuestIds, quest.id)
      : baseState.completedQuestIds.slice(),
    lastSignalId: signalId,
  });
}

function normalizeState(state, quests) {
  const defaultQuest = quests.find((quest) => quest.startsActive) || quests[0] || null;

  return {
    activeQuestId: state?.activeQuestId || defaultQuest?.id || null,
    completedStepIds: normalizeIdArray(state?.completedStepIds),
    completedQuestIds: normalizeIdArray(state?.completedQuestIds),
    completedSignalIds: normalizeIdArray(state?.completedSignalIds),
    lastSignalId: state?.lastSignalId || null,
  };
}

function findQuest(state, quests) {
  const questId = state?.activeQuestId || TUTORIAL_QUEST_ID;
  return quests.find((quest) => quest.id === questId) || null;
}

function normalizeSignal(signal) {
  if (typeof signal === "string") {
    return signal.trim();
  }

  if (signal && typeof signal === "object" && typeof signal.id === "string") {
    return signal.id.trim();
  }

  if (signal && typeof signal === "object" && typeof signal.signalId === "string") {
    return signal.signalId.trim();
  }

  return "";
}

function normalizeIdArray(value) {
  if (!Array.isArray(value)) {
    return [];
  }

  return value
    .filter((id) => typeof id === "string" && id.trim())
    .map((id) => id.trim());
}

function appendUnique(values, id) {
  return values.includes(id) ? values.slice() : [...values, id];
}

function hasId(values, id) {
  return Array.isArray(values) && values.includes(id);
}

function toSet(values) {
  return new Set(normalizeIdArray(values));
}

function freezeQuestState(state) {
  return Object.freeze({
    activeQuestId: state.activeQuestId,
    completedStepIds: Object.freeze(state.completedStepIds.slice()),
    completedQuestIds: Object.freeze(state.completedQuestIds.slice()),
    completedSignalIds: Object.freeze(state.completedSignalIds.slice()),
    lastSignalId: state.lastSignalId,
  });
}

function deepFreeze(value) {
  if (Array.isArray(value)) {
    value.forEach(deepFreeze);
  } else if (value && typeof value === "object") {
    Object.values(value).forEach(deepFreeze);
  }

  return Object.freeze(value);
}
