namespace CodeMe.Basics.CommandLine.UnitTests.Infrastructure;

internal static class TestCollectionExtensions
{
    public static T[]? NullIfEmpty<T>(this T[]? array) =>
        array == null || array.Length == 0 ? null : array;
}