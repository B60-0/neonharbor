namespace NeonHarbor.Gameplay.Interaction
{
    public interface IInteractionMetadata
    {
        string StableId { get; }
        int InteractionPriority { get; }
        float InteractionRange { get; }
    }
}
