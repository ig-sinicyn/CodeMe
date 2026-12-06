namespace CodeMe.Basics.CommandLine;

public abstract class CommandParameterAttributeBase(
    string? name,
    string? description,
    bool isArgument) : Attribute
{
    public string? Name { get; } = name;

    public string? Description { get; } = name;

    public bool IsArgument { get; } = isArgument;

    public object? DefaultValue { get; set; }
}