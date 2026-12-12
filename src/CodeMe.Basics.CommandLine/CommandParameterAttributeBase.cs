namespace CodeMe.Basics.CommandLine;

public abstract class CommandParameterAttributeBase(
    string? name,
    string? description,
    bool isArgument) : Attribute
{
    public string? Name { get; } = name;

    public string? Description { get; } = description;

    public bool IsArgument { get; } = isArgument;

    public int Order { get; set; }

    public object? DefaultValue { get; set; }
}