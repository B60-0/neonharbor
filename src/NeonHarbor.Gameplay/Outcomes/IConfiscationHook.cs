namespace NeonHarbor.Gameplay.Outcomes
{
    public interface IConfiscationHook
    {
        string HookId { get; }

        ConfiscationResult Confiscate(ConfiscationContext context);
    }
}
