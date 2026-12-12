namespace CodeMe.Basics.CommandLine.Internals;

public record CommandParameterInfo(
    string Name,
    Type Type,
    int Order,
    bool IsArgument,
    bool IsOptional,
    string? Description = null,
    object? DefaultValue = null);