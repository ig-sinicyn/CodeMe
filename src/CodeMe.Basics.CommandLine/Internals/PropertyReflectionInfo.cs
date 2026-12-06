using System.Reflection;
using System.Reflection.Metadata;

namespace CodeMe.Basics.CommandLine.Internals;

internal class PropertyReflectionInfo(
    PropertyInfo property,
    NullabilityInfoContext nullabilityContext,
    IParameterReflectionInfo? parent = null) : IParameterReflectionInfo
{
    public bool IsRootParameter { get; } = parent == null;

    public string Name => property.Name;

    public Type ParameterType => property.PropertyType;

    public object? DefaultValue => null;

    public bool IsOptional { get; } =
        parent is { IsOptional: true }
        || nullabilityContext.Create(property).ReadState == NullabilityState.Nullable;

    public TAttribute? GetCustomAttribute<TAttribute>(bool inherit = false) where TAttribute : Attribute =>
        property.GetCustomAttribute<TAttribute>(inherit);
}