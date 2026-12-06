namespace CodeMe.Basics.CommandLine;

[AttributeUsage(AttributeTargets.Parameter | AttributeTargets.Property)]
public sealed class CommandOptionAttribute(string? name = null, string? description = null) :
    CommandParameterAttributeBase(name, description, isArgument: false);