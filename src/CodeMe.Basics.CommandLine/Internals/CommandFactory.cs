using System.CommandLine;
using System.Reflection;

namespace CodeMe.Basics.CommandLine.Internals;

/// <summary>
/// Creates commands from methods.
/// </summary>
public static class CommandFactory
{
    /// <summary>
    /// Creates a root command from a method.
    /// </summary>
    public static RootCommand CreateRootCommand(
        MethodInfo method,
        CommandProperties? baseProperties = null,
        Delegate? customInvoke = null) =>
        (RootCommand)CreateCommand(method, baseProperties, customInvoke, rootCommand: true);

    /// <summary>
    /// Creates a command from a method.
    /// </summary>
    public static Command CreateCommand(
        MethodInfo method,
        CommandProperties? baseProperties = null,
        Delegate? customInvoke = null,
        bool rootCommand = false)
    {
        ArgumentNullException.ThrowIfNull(method);
        if (method.IsGenericMethodDefinition || method.ContainsGenericParameters)
        {
            throw new ArgumentException("Generic methods cannot be used as commands.", nameof(method));
        }

        var command = CreateEmptyCommand(FillCommandProperties(method, baseProperties), rootCommand: rootCommand);
        var binders = CommandParameterFactory.SetCommandParameters(command, method);
        CommandActionFactory.SetAction(command, method, customInvoke, binders);

        return command;
    }

    private static Command CreateEmptyCommand(CommandProperties commandProperties, bool rootCommand = false)
    {
        var command = rootCommand
            ? new RootCommand()
            : new Command(CommandNameExtensions.GetCommandName(commandProperties.Name));
        command.Description = commandProperties.Description;
        command.TreatUnmatchedTokensAsErrors = commandProperties.StrictMode;

        foreach (var alias in commandProperties.Aliases ?? [])
        {
            command.Aliases.Add(alias);
        }

        return command;
    }

    private static CommandProperties FillCommandProperties(MethodInfo method, CommandProperties? baseProperties)
    {
        var commandAttribute = method.GetCustomAttribute<CommandAttribute>();
        return commandAttribute == null
            ? baseProperties ?? new CommandProperties(method.Name)
            : new CommandProperties(commandAttribute.Name ?? method.Name)
            {
                Aliases = commandAttribute.Aliases,
                StrictMode = commandAttribute.StrictMode,
                Description = baseProperties?.Description ?? commandAttribute.Description
            };
    }
}