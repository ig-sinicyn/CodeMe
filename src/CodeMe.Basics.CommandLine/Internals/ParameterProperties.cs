namespace CodeMe.Basics.CommandLine.Internals;

/// <summary>
/// Describes the metadata for a command parameter.
/// </summary>
public record ParameterProperties(
    string Name,
    Type Type,
    int Order,
    bool IsArgument,
    bool IsOptional,
    string? Description = null,
    object? DefaultValue = null);