namespace NeonHarbor.Tests;

internal static class AssertEx
{
    public static void True(bool condition, string message)
    {
        TestAssert.True(condition, message);
    }

    public static void False(bool condition, string message)
    {
        TestAssert.False(condition, message);
    }

    public static void Equal<T>(T expected, T actual, string message)
    {
        TestAssert.Equal(expected, actual, message);
    }

    public static void NotNull(object? value, string message)
    {
        TestAssert.NotNull(value, message);
    }
}
