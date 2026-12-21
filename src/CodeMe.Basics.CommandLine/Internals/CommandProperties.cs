namespace CodeMe.Basics.CommandLine.Internals;

/// <summary>
/// Describes the metadata for a command.
/// </summary>
public record CommandProperties(
    string Name,
    string? Description = null,
    bool StrictMode = false,
    string[]? Aliases = null);