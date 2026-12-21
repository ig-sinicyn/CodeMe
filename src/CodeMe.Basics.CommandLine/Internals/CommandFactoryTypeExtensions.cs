using System.Reflection;

namespace CodeMe.Basics.CommandLine.Internals;

internal static class CommandFactoryTypeExtensions
{
    private const BindingFlags InstanceBindingFlags = BindingFlags.Public | BindingFlags.Instance;
    private const BindingFlags StaticBindingFlags = BindingFlags.Public | BindingFlags.Static;
    private const BindingFlags MethodBindingFlags = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static;

    public static MethodInfo GetCommandMethod(Type commandClass, string methodName)
    {
        ArgumentNullException.ThrowIfNull(commandClass);

        return commandClass.GetMethod(methodName, MethodBindingFlags)
            ?? throw new MissingMethodException(commandClass.FullName, methodName);
    }

    public static IReadOnlyCollection<MethodInfo> GetCommandMethods(Type commandClass)
    {
        ArgumentNullException.ThrowIfNull(commandClass);

        return commandClass.IsAbstract
            ? commandClass.GetMethods(StaticBindingFlags)
            : commandClass.GetMethods(InstanceBindingFlags);
    }
}