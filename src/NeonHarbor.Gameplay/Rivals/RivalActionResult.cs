using System;
using System.Collections.Generic;

namespace NeonHarbor.Gameplay.Rivals
{
    public sealed class RivalActionResult
    {
        private RivalActionResult(bool success, string error, IEnumerable<RivalEventInstance>? events)
        {
            Success = success;
            Error = error ?? string.Empty;
            Events = new List<RivalEventInstance>(events ?? Array.Empty<RivalEventInstance>()).AsReadOnly();
        }

        public bool Success { get; private set; }

        public string Error { get; private set; }

        public IReadOnlyList<RivalEventInstance> Events { get; private set; }

        public static RivalActionResult Ok(params RivalEventInstance[] events)
        {
            return new RivalActionResult(true, string.Empty, events);
        }

        public static RivalActionResult Ok(IEnumerable<RivalEventInstance> events)
        {
            return new RivalActionResult(true, string.Empty, events);
        }

        public static RivalActionResult Fail(string error)
        {
            if (string.IsNullOrWhiteSpace(error))
            {
                throw new ArgumentException("Failure results require an error.", "error");
            }

            return new RivalActionResult(false, error, null);
        }
    }
}
