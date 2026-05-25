namespace NeonHarbor.Core.Contracts;

public readonly record struct StableId
{
    public StableId(string value)
    {
        if (!IsValid(value))
        {
            throw new ArgumentException($"Invalid stable ID '{value}'.", nameof(value));
        }

        Value = value;
    }

    public string Value { get; }

    public override string ToString() => Value;

    public static bool IsValid(string? value)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Trim() != value)
        {
            return false;
        }

        foreach (char c in value)
        {
            bool valid =
                c is >= 'a' and <= 'z' ||
                c is >= '0' and <= '9' ||
                c is '.' or '_' or '-' or '/' or ':';

            if (!valid)
            {
                return false;
            }
        }

        return true;
    }

    public static bool TryCreate(string? value, out StableId stableId)
    {
        if (IsValid(value))
        {
            stableId = new StableId(value!);
            return true;
        }

        stableId = default;
        return false;
    }
}
