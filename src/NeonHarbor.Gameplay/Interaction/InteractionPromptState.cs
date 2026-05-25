namespace NeonHarbor.Gameplay.Interaction
{
    public sealed class InteractionPromptState
    {
        public static readonly InteractionPromptState Hidden = new InteractionPromptState(false, string.Empty, null, 0.0f, null);

        public InteractionPromptState(
            bool isVisible,
            string label,
            string? targetStableId,
            float holdProgress01,
            string? inspectText)
        {
            IsVisible = isVisible;
            Label = label;
            TargetStableId = targetStableId;
            HoldProgress01 = holdProgress01;
            InspectText = inspectText;
        }

        public bool IsVisible { get; }
        public string Label { get; }
        public string? TargetStableId { get; }
        public float HoldProgress01 { get; }
        public string? InspectText { get; }
    }
}
