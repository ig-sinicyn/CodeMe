namespace CodeMe.Basics.CommandLine.Internals;

public record ParameterProperties(
    string Name,
    Type Type,
    int Order,
    bool IsArgument,
    bool IsOptional,
    string? Description = null,
    object? DefaultValue = null);