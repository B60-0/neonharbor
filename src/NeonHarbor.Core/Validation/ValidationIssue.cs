namespace NeonHarbor.Core.Validation;

public enum ValidationSeverity
{
    Info,
    Warning,
    Error
}

public sealed record ValidationIssue(
    ValidationSeverity Severity,
    string Code,
    string Message,
    string? StableId = null,
    string? Source = null);
