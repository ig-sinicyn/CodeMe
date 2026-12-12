using System.CommandLine;

namespace CodeMe.Basics.CommandLine.UnitTests.Infrastructure;

public record TestCommand(
    string Name,
    string? Description = null,
    string[]? Aliases = null,
    TestArg[]? Args = null,
    TestOption[]? Options = null)
{
    public TestCommand(Command command) : this(
        command.Name,
        command.Description,
        command.Aliases.ToArray().NullIfEmpty(),
        command.Arguments.Select(x => new TestArg(x)).ToArray().NullIfEmpty(),
        command.Options.Select(x => new TestOption(x)).ToArray().NullIfEmpty())
    {
    }
}