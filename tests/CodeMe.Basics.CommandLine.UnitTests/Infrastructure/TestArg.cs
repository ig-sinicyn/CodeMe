using System.CommandLine;

namespace CodeMe.Basics.CommandLine.UnitTests.Infrastructure;

public record TestArg(string Name, Type ValueType, string? Description = null, bool IsOptional = false)
{
    public TestArg(Argument argument) : this(
        argument.Name,
        argument.ValueType,
        argument.Description,
        argument.Arity.MinimumNumberOfValues == 0)
    {
    }
}