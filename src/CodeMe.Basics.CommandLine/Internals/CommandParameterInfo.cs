namespace CodeMe.Basics.CommandLine.Internals;

public record CommandParameterInfo(
    string Name,
    bool IsArgument,
    bool IsOptional,
    string? Description = null,
    object? DefaultValue = null);