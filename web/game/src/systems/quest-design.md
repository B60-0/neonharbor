# Quest Design Helpers

`quest-design.js` exports deterministic tutorial quest definitions for the first-person browser slice. It is a dependency-free ES module and does not integrate itself into the app; callers own input binding, UI rendering, persistence, rewards, and telemetry.

## Exports

- `TUTORIAL_QUEST_ID`: stable ID for the first-person tutorial quest.
- `TUTORIAL_SIGNALS`: stable signal IDs for tutorial completion events.
- `TUTORIAL_QUESTS`: frozen quest data for movement, phone, make batch, first sale, supplier drop, broker tick, vehicle enter, and save.
- `DEFAULT_QUEST_STATE`: minimal frozen state shape for a new tutorial run.
- `getCurrentStep(state, quests)`: returns the first incomplete step for the active quest, or `null` when complete.
- `applySignal(state, signal, quests)`: returns a new frozen quest state after applying a matching signal to the current step.

## Tutorial Sequence

1. Movement: walk, look, and interact in the starter lot.
2. Phone: open the phone and review the order surface.
3. Make batch: use a starter station to make fictional Neon Goods.
4. First sale: complete the first customer order.
5. Supplier drop: collect a fictional supplier drop from a marker.
6. Broker tick: run one broker sales tick and collect the result.
7. Vehicle enter: enter the starter vehicle from first-person view.
8. Save: save after the starter loop.

## State Shape

Quest state is a plain object:

```js
{
  activeQuestId: "quest.web.first_person_tutorial",
  completedStepIds: [],
  completedQuestIds: [],
  completedSignalIds: [],
  lastSignalId: null
}
```

`applySignal` accepts a string signal ID, `{ id }`, or `{ signalId }`. It only completes the current step when the signal matches that step's `completionSignalId`, keeping progression sequential and deterministic. Unknown or out-of-order signals leave completion lists unchanged while recording `lastSignalId`.

## Example

```js
import {
  DEFAULT_QUEST_STATE,
  TUTORIAL_SIGNALS,
  applySignal,
  getCurrentStep
} from "./systems/quest-design.js";

let questState = DEFAULT_QUEST_STATE;
questState = applySignal(questState, TUTORIAL_SIGNALS.movement);

console.log(getCurrentStep(questState).id);
// step.web_tutorial.phone
```

## Safety Boundary

The make-batch step intentionally describes fictional Neon Goods only. It does not include real-world recipes, chemistry, sourcing, or contraband instructions.
