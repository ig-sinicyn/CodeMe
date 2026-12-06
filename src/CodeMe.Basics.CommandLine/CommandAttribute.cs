namespace CodeMe.Basics.CommandLine;

[AttributeUsage(AttributeTargets.Method)]
public sealed class CommandAttribute(string? name = null, string? description = null) : Attribute
{
    public string? Name { get; } = name;

    public string? Description { get; } = description;

    public string[]? Aliases { get; set; }

    public bool StrictMode { get; set; }
}