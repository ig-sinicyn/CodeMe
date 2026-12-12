using System.Reflection;

namespace CodeMe.Basics.CommandLine.Internals;

internal class ParameterReflectionInfo(
    ParameterInfo parameter,
    NullabilityInfoContext nullabilityContext,
    IParameterReflectionInfo? parent = null) : IParameterReflectionInfo
{
    public ParameterReflectionInfo(
        ParameterInfo parameter,
        IParameterReflectionInfo parent)
        : this(parameter, parent.NullabilityContext, parent)
    {
    }

    public NullabilityInfoContext NullabilityContext => nullabilityContext;

    public bool IsRootParameter { get; } = parent == null;

    public string Name => parameter.Name!;

    public Type ParameterType => parameter.ParameterType;

    public object? DefaultValue => parameter.HasDefaultValue ? parameter.DefaultValue : null;

    public bool IsOptional { get; } =
        parent is { IsOptional: true }
        || parameter.IsOptional
        || nullabilityContext.Create(parameter).ReadState == NullabilityState.Nullable;

    public TAttribute? GetCustomAttribute<TAttribute>(bool inherit = false) where TAttribute : Attribute =>
        parameter.GetCustomAttribute<TAttribute>(inherit);

    public NullabilityInfo GetNullabilityInfo(NullabilityInfoContext context) =>
        context.Create(parameter);
}