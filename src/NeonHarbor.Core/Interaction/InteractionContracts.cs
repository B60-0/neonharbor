using NeonHarbor.Core.Contracts;
using NeonHarbor.Core;

namespace NeonHarbor.Core.Interaction;

public interface IInteractable
{
    StableId InteractionId { get; }

    string Prompt { get; }

    InteractionResult Interact(InteractionContext context);
}

public sealed record InteractionContext(string ActorId, StableId TargetId, GameTimestamp Timestamp);

public sealed record InteractionResult(bool Success, string Message, StableId? FollowUpCommandId = null);
