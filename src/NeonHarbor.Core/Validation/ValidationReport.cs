namespace NeonHarbor.Core.Validation;

public sealed class ValidationReport
{
    private readonly List<ValidationIssue> issues = new();

    public IReadOnlyList<ValidationIssue> Issues => issues;

    public bool HasErrors => issues.Any(issue => issue.Severity == ValidationSeverity.Error);

    public void Add(ValidationIssue issue) => issues.Add(issue);

    public void AddError(string code, string message, string? stableId = null, string? source = null)
    {
        Add(new ValidationIssue(ValidationSeverity.Error, code, message, stableId, source));
    }
}
