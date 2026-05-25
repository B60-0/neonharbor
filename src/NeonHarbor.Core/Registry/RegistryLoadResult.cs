using NeonHarbor.Core.Validation;

namespace NeonHarbor.Core.Registry;

public sealed class RegistryLoadResult
{
    public RegistryLoadResult(RegistryCategory? category, ValidationReport validation)
    {
        Category = category;
        Validation = validation;
    }

    public RegistryCategory? Category { get; }

    public ValidationReport Validation { get; }

    public bool Success => Category is not null && !Validation.HasErrors;
}
