namespace CodeMe.Basics.CommandLine;

[AttributeUsage(AttributeTargets.Parameter | AttributeTargets.Property)]
public sealed class CommandArgumentAttribute(string? name = null, string? description = null) :
    CommandParameterAttributeBase(name, description, isArgument: true)
{
    public CommandArgumentAttribute(string description) : this(null, description)
    {
    }
}