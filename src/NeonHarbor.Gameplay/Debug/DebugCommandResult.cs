namespace NeonHarbor.Gameplay.Debug
{
    public sealed class DebugCommandResult
    {
        public DebugCommandResult(bool success, string message)
        {
            Success = success;
            Message = message ?? string.Empty;
        }

        public bool Success { get; private set; }
        public string Message { get; private set; }

        public static DebugCommandResult Ok(string message)
        {
            return new DebugCommandResult(true, message);
        }

        public static DebugCommandResult Fail(string message)
        {
            return new DebugCommandResult(false, message);
        }
    }
}
