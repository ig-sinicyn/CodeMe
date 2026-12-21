namespace CodeMe.Basics.CommandLine;

/// <summary>
/// Marks a parameter or property as a positional command argument.
/// </summary>
[AttributeUsage(AttributeTargets.Parameter | AttributeTargets.Property)]
public sealed class CommandArgumentAttribute(string? name = null, string? description = null) :
    CommandParameterAttributeBase(name, description, isArgument: true)
{
    /// <summary>
    /// Marks a parameter or property as a positional command argument.
    /// </summary>
    public CommandArgumentAttribute(string description) : this(null, description)
    {
    }
}