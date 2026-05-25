namespace NeonHarbor.Gameplay.Rivals
{
    public sealed class RivalDebugResult
    {
        private RivalDebugResult(bool success, string message)
        {
            Success = success;
            Message = message;
        }

        public bool Success { get; private set; }

        public string Message { get; private set; }

        public static RivalDebugResult Ok(string message)
        {
            return new RivalDebugResult(true, message);
        }

        public static RivalDebugResult Fail(string message)
        {
            return new RivalDebugResult(false, message);
        }
    }
}
