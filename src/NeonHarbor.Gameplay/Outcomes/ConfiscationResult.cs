namespace NeonHarbor.Gameplay.Outcomes
{
    public sealed class ConfiscationResult
    {
        public ConfiscationResult(string hookId, int itemsConfiscated, string note = "")
        {
            HookId = hookId;
            ItemsConfiscated = itemsConfiscated;
            Note = note;
        }

        public string HookId { get; }

        public int ItemsConfiscated { get; }

        public string Note { get; }
    }
}
