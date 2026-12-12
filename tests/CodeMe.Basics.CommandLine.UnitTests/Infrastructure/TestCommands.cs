using System.CommandLine;
using System.Globalization;
using CodeMe.Basics.CommandLine.Internals;

namespace CodeMe.Basics.CommandLine.UnitTests.Infrastructure;

internal static class TestCommands
{
    private class Scope
    {
        public string Result { get; set; }
    }

    private static readonly AsyncLocal<Scope> _lastCommandResult = new();

    public static string? LastCommandResult
    {
        get => _lastCommandResult.Value?.Result;
        private set => _lastCommandResult.Value?.Result = value!;
    }

    public static RootCommand CreateRootCommand(string testCommandMethod)
    {
        _lastCommandResult.Value = new Scope();
        return CommandFactory.CreateRootCommand(typeof(TestCommands).GetMethod(testCommandMethod)!);
    }

    public static Command CreateCommand(string testCommandMethod)
    {
        _lastCommandResult.Value = new Scope();
        return CommandFactory.CreateCommand(typeof(TestCommands).GetMethod(testCommandMethod)!);
    }

    public static void NoArgs() => LastCommandResult = nameof(NoArgs);

    public static void StringArg(string arg) => LastCommandResult = arg;

    [Command("Returns passed value")]
    public static int ReturnInt32([CommandArgument("Value to return")] int arg)
    {
        LastCommandResult = arg.ToString();
        return arg;
    }

    public static void ArrayOption([CommandOption] string[]? args) =>
        LastCommandResult = string.Join("; ", args ?? ["(null)"]);

    public static void DtoOption(ArgDto arg) =>
        LastCommandResult = arg.IsEnabled?.ToString() ?? "(null)";

    public static void RecordOption(RecordDto arg) =>
        LastCommandResult = arg.Expire.ToString("s", CultureInfo.InvariantCulture);

    public static void Composite(CompositeDto arg) =>
        LastCommandResult =
            $"{arg.Value}: {arg.Nested.Expire:s} ({arg.Arg.IsEnabled})";

    public static async Task<int> ReturnTaskInt32(int arg)
    {
        await Task.Delay(1);
        LastCommandResult = arg.ToString();
        return arg;
    }

    public static async ValueTask ReturnValueTask(int arg)
    {
        await Task.Delay(1);
        LastCommandResult = arg.ToString();
    }

    public class ArgDto
    {
        public bool? IsEnabled { get; set; }
    }

    public record RecordDto(
        [CommandArgument(DefaultValue = "2022-12-11")]
        DateTime Expire)
    {
    }

    public record CompositeDto(RecordDto Nested, ArgDto Arg)
    {
        public string Value { get; set; }
    }
}