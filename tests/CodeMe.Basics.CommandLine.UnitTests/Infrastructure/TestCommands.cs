using System.CommandLine;
using System.Runtime.CompilerServices;
using CodeMe.Basics.CommandLine.Internals;

namespace CodeMe.Basics.CommandLine.UnitTests.Infrastructure;

internal static class TestCommands
{
    private static readonly AsyncLocal<string> _lastCommandResult = new();

    public static string? LastCommandResult => _lastCommandResult.Value;

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Command CreateCommand(string testCommandMethod) =>
        CommandFactory.CreateCommand(typeof(TestCommands).GetMethod(testCommandMethod)!);

    public static void NoArgs() => _lastCommandResult.Value = nameof(NoArgs);

    public static void StringArg(string arg) => _lastCommandResult.Value = arg;

    [Command("Returns passed value")]
    public static int ReturnInt32([CommandArgument("Value to return")] int arg)
    {
        _lastCommandResult.Value = arg.ToString();
        return arg;
    }

    public static void ArrayOption([CommandOption] string[]? args) =>
        _lastCommandResult.Value = string.Join("; ", args ?? ["(null)"]);

    public static void DtoOption(ArgDto arg) =>
        _lastCommandResult.Value = arg.IsEnabled?.ToString() ?? "(null)";

    public class ArgDto
    {
        public bool? IsEnabled { get; set; }
    }
}