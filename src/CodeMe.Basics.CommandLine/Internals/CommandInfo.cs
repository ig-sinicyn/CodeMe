namespace CodeMe.Basics.CommandLine.Internals;

public record CommandInfo(
    string Name,
    string? Description = null,
    bool StrictMode = false,
    string[]? Aliases = null);