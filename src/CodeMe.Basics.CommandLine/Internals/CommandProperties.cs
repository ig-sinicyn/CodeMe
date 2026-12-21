namespace CodeMe.Basics.CommandLine.Internals;

public record CommandProperties(
    string Name,
    string? Description = null,
    bool StrictMode = false,
    string[]? Aliases = null);