using System.CommandLine;
using System.Reflection;
using CodeMe.Basics.CommandLine.ParameterBinders;

namespace CodeMe.Basics.CommandLine.Internals;

public static class CommandFactory
{
    public static Command CreateCommand(
        MethodInfo method,
        CommandInfo? commandInfo = null)
    {
        ArgumentNullException.ThrowIfNull(method);
        if (method.IsGenericMethodDefinition || method.ContainsGenericParameters)
        {
            throw new ArgumentException("Generic methods cannot be used as commands.", nameof(method));
        }

        var command = CreateCommandCore(FillCommandInfo(method, commandInfo));

        var binders = new List<IParameterBinder>();
        CommandParameterFactory.SetCommandParameters(command, method, binders);
        CommandActionFactory.SetAction(command, method, binders);

        return command;
    }

    private static CommandInfo FillCommandInfo(MethodInfo method, CommandInfo? commandInfo)
    {
        var commandAttribute = method.GetCustomAttribute<CommandAttribute>();
        return commandAttribute == null
            ? commandInfo ?? new CommandInfo(method.Name)
            : new CommandInfo(commandAttribute.Name ?? method.Name)
            {
                Aliases = commandAttribute.Aliases,
                StrictMode = commandAttribute.StrictMode,
                Description = commandInfo?.Description ?? commandAttribute.Description
            };
    }

    private static Command CreateCommandCore(CommandInfo commandInfo)
    {
        var command = new Command(
            CommandNameExtensions.GetCommandName(commandInfo.Name),
            commandInfo.Description)
        {
            TreatUnmatchedTokensAsErrors = commandInfo.StrictMode
        };

        foreach (var alias in commandInfo.Aliases ?? [])
        {
            command.Aliases.Add(alias);
        }

        return command;
    }
}