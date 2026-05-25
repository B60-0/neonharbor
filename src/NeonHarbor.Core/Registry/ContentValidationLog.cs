using System.Collections.Generic;
using System.Linq;

namespace NeonHarbor.Core.Registry;

public sealed class ContentValidationLog
{
    private readonly List<ValidationMessage> messages = new();

    public IReadOnlyList<ValidationMessage> Messages => messages;
    public bool HasErrors => messages.Any(message => message.Severity == ValidationSeverity.Error);

    public void Error(string code, string path, string message)
    {
        messages.Add(new ValidationMessage(ValidationSeverity.Error, code, path, message));
    }

    public void Warning(string code, string path, string message)
    {
        messages.Add(new ValidationMessage(ValidationSeverity.Warning, code, path, message));
    }

    public string Format()
    {
        return messages.Count == 0
            ? "Content registry validation completed with no messages."
            : string.Join(System.Environment.NewLine, messages.Select(message => message.ToString()));
    }
}
