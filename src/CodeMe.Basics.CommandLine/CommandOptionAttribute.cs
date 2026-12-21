namespace CodeMe.Basics.CommandLine;

/// <summary>
/// Marks a parameter or property as a named command option.
/// </summary>
[AttributeUsage(AttributeTargets.Parameter | AttributeTargets.Property)]
public sealed class CommandOptionAttribute(string? name = null, string? description = null) :
    CommandParameterAttributeBase(name, description, isArgument: false)
{
    /// <summary>
    /// Creates an option attribute with a description and no explicit name.
    /// </summary>
    public CommandOptionAttribute(string description) : this(null, description)
    {
    }
}