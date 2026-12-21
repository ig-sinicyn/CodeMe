namespace CodeMe.Basics.CommandLine;

/// <summary>
/// Provides shared metadata for command parameter attributes.
/// </summary>
public abstract class CommandParameterAttributeBase(
    string? name,
    string? description,
    bool isArgument) : Attribute
{
    /// <summary>
    /// Gets the parameter name.
    /// </summary>
    public string? Name { get; } = name;

    /// <summary>
    /// Gets the parameter description.
    /// </summary>
    public string? Description { get; } = description;

    /// <summary>
    /// Gets whether the parameter is a positional argument.
    /// </summary>
    public bool IsArgument { get; } = isArgument;

    /// <summary>
    /// Gets or sets the parameter order.
    /// </summary>
    public int Order { get; set; }

    /// <summary>
    /// Gets or sets the default parameter value.
    /// </summary>
    public object? DefaultValue { get; set; }
}