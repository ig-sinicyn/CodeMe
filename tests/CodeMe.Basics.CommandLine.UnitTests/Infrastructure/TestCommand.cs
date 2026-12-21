using System.CommandLine;
using System.CommandLine.Help;

namespace CodeMe.Basics.CommandLine.UnitTests.Infrastructure;

public record TestCommand(
    string Name,
    string? Description = null,
    string[]? Aliases = null,
    TestArg[]? Args = null,
    TestOption[]? Options = null)
{
    public TestCommand(Command command, bool includeRootOptions = false) : this(
        command.Name,
        command.Description,
        command.Aliases.ToArray().NullIfEmpty(),
        command.Arguments.Select(x => new TestArg(x)).ToArray().NullIfEmpty(),
        command.Options
            .Where(x => includeRootOptions || x is not VersionOption and not HelpOption)
            .Select(x => new TestOption(x)).ToArray().NullIfEmpty())
    {
    }
}