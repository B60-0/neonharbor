using System;
using System.Collections.Generic;
using NeonHarbor.Gameplay.Player;

namespace NeonHarbor.Gameplay.Interaction
{
    public sealed class InteractionController
    {
        private readonly InteractionResolver _resolver;
        private IHoldInteractable? _activeHold;
        private float _heldSeconds;

        public InteractionController(InteractionResolver? resolver = null)
        {
            _resolver = resolver ?? new InteractionResolver();
        }

        public InteractionPromptState Prompt { get; private set; } = InteractionPromptState.Hidden;
        public IInteractable? FocusedTarget { get; private set; }

        public void Step(
            PlayerContext player,
            IEnumerable<InteractionCandidate> candidates,
            PlayerInputFrame input,
            float deltaSeconds)
        {
            if (deltaSeconds < 0.0f)
            {
                throw new ArgumentOutOfRangeException(nameof(deltaSeconds));
            }

            InteractionCandidate? focus = _resolver.Resolve(player, candidates);
            FocusedTarget = focus == null ? null : focus.Target;

            if (FocusedTarget == null)
            {
                CancelActiveHold(player);
                Prompt = InteractionPromptState.Hidden;
                return;
            }

            if (!ReferenceEquals(_activeHold, FocusedTarget))
            {
                CancelActiveHold(player);
            }

            IHoldInteractable? holdTarget = FocusedTarget as IHoldInteractable;
            if (holdTarget != null)
            {
                StepHold(player, holdTarget, input, deltaSeconds);
            }
            else if (input.InteractPressed)
            {
                FocusedTarget.Interact(player);
            }

            Prompt = BuildPrompt(player, FocusedTarget);
        }

        private void StepHold(PlayerContext player, IHoldInteractable holdTarget, PlayerInputFrame input, float deltaSeconds)
        {
            if (!input.InteractHeld)
            {
                CancelActiveHold(player);
                return;
            }

            if (_activeHold == null)
            {
                _activeHold = holdTarget;
                _heldSeconds = 0.0f;
                holdTarget.BeginHold(player);
            }

            _heldSeconds += deltaSeconds;
            if (_heldSeconds >= holdTarget.HoldDurationSeconds)
            {
                holdTarget.CompleteHold(player);
                _activeHold = null;
                _heldSeconds = 0.0f;
            }
        }

        private InteractionPromptState BuildPrompt(PlayerContext player, IInteractable target)
        {
            IInteractionMetadata? metadata = target as IInteractionMetadata;
            IInspectable? inspectable = target as IInspectable;
            IHoldInteractable? holdTarget = target as IHoldInteractable;
            float progress = 0.0f;

            if (holdTarget != null && ReferenceEquals(_activeHold, holdTarget) && holdTarget.HoldDurationSeconds > 0.0f)
            {
                progress = Math.Min(1.0f, _heldSeconds / holdTarget.HoldDurationSeconds);
            }

            return new InteractionPromptState(
                true,
                target.InteractionLabel,
                metadata == null ? null : metadata.StableId,
                progress,
                inspectable == null ? null : inspectable.Inspect(player));
        }

        private void CancelActiveHold(PlayerContext player)
        {
            if (_activeHold != null)
            {
                _activeHold.CancelHold(player);
                _activeHold = null;
                _heldSeconds = 0.0f;
            }
        }
    }
}
