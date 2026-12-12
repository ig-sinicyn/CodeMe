using System.CommandLine;

namespace CodeMe.Basics.CommandLine.UnitTests.Infrastructure;

public record TestOption(
    string Name,
    Type ValueType,
    string? Description = null,
    bool IsOptional = false,
    object? DefaultValue = null)
{
    public TestOption(Option option) : this(
        option.Name,
        option.ValueType,
        option.Description,
        option.Arity.MinimumNumberOfValues == 0,
        option.HasDefaultValue ? option.GetDefaultValue() : null)
    {
    }
}