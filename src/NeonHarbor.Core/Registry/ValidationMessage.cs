namespace NeonHarbor.Core.Registry;

public sealed class ValidationMessage
{
    public ValidationMessage(ValidationSeverity severity, string code, string path, string message)
    {
        Severity = severity;
        Code = code;
        Path = path;
        Message = message;
    }

    public ValidationSeverity Severity { get; }
    public string Code { get; }
    public string Path { get; }
    public string Message { get; }

    public override string ToString()
    {
        return $"{Severity.ToString().ToUpperInvariant()} {Code} at {Path}: {Message}";
    }
}
