namespace CodeMe.Basics.CommandLine;

/// <summary>
/// Provides command metadata.
/// </summary>
[AttributeUsage(AttributeTargets.Method)]
public sealed class CommandAttribute(string? name, string? description) : Attribute
{
    /// <summary>
    /// Creates command metadata using the method name.
    /// </summary>
    public CommandAttribute(string description) : this(null, description)
    {
    }

    /// <summary>
    /// Gets the command name.
    /// </summary>
    public string? Name { get; } = name;

    /// <summary>
    /// Gets the command description.
    /// </summary>
    public string? Description { get; } = description;

    /// <summary>
    /// Gets or sets aliases for the command.
    /// </summary>
    public string[]? Aliases { get; set; }

    /// <summary>
    /// Gets or sets whether unmatched tokens are treated as errors.
    /// </summary>
    public bool StrictMode { get; set; }
}