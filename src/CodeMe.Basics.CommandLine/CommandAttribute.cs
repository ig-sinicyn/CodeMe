namespace CodeMe.Basics.CommandLine;

/// <summary>
/// Provides command metadata.
/// </summary>
[AttributeUsage(AttributeTargets.Method)]
public sealed class CommandAttribute(string? name, string? description) : Attribute
{
    public CommandAttribute(string description) : this(null, description)
    {
    }

    public string? Name { get; } = name;

    public string? Description { get; } = description;

    public string[]? Aliases { get; set; }

    public bool StrictMode { get; set; }
}