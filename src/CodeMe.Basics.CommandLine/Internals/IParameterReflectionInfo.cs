using System.Reflection;

namespace CodeMe.Basics.CommandLine.Internals;

internal interface IParameterReflectionInfo
{
    NullabilityInfoContext NullabilityContext { get; }

    bool IsRootParameter { get; }

    string Name { get; }

    Type ParameterType { get; }

    object? DefaultValue { get; }

    bool IsOptional { get; }

    TAttribute? GetCustomAttribute<TAttribute>(bool inherit = false) where TAttribute : Attribute;
}