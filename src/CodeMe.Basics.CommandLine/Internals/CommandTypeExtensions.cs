using System.Reflection;

namespace CodeMe.Basics.CommandLine.Internals;

internal static class CommandTypeExtensions
{
    public static bool IsSimpleParameter(Type type)
    {
        type = Nullable.GetUnderlyingType(type) ?? type;
        if (type.IsSZArray)
        {
            type = type.GetElementType()!;
        }

        return type.IsPrimitive
            || type.IsEnum
            || type == typeof(string)
            || type == typeof(decimal)
            || type == typeof(Guid)
            || type == typeof(DateTime)
            || type == typeof(DateTimeOffset)
            || type == typeof(TimeSpan)
            || type == typeof(DateOnly)
            || type == typeof(TimeOnly)
            || type == typeof(Uri)
            || type == typeof(FileInfo)
            || type == typeof(DirectoryInfo);
    }

    public static void AssertIsValidParameter(ParameterInfo parameter)
    {
        if (parameter.ParameterType.IsByRef || parameter.IsOut)
        {
            throw new ArgumentException(
                $"Parameter '{parameter.Name}' cannot be passed by reference.",
                nameof(parameter));
        }
    }

    public static void AssertIsValidProperty(PropertyInfo property)
    {
        if (property.PropertyType.IsByRef)
        {
            throw new ArgumentException(
                $"Property value '{property.Name}' cannot be passed by reference.",
                nameof(property));
        }
    }
}