using System.CommandLine;
using System.Reflection;
using CodeMe.Basics.CommandLine.ParameterBinders;

namespace CodeMe.Basics.CommandLine.Internals;

public static class CommandFactory
{
    public static Command CreateCommand(
        MethodInfo method,
        CommandInfo? commandInfo = null) => CreateCommandCore(method, commandInfo);

    public static RootCommand CreateRootCommand(
        MethodInfo method,
        CommandInfo? commandInfo = null) =>
        (RootCommand)CreateCommandCore(method, commandInfo, rootCommand: true);

    private static Command CreateCommandCore(MethodInfo method, CommandInfo? commandInfo, bool rootCommand = false)
    {
        ArgumentNullException.ThrowIfNull(method);
        if (method.IsGenericMethodDefinition || method.ContainsGenericParameters)
        {
            throw new ArgumentException("Generic methods cannot be used as commands.", nameof(method));
        }

        var command = CreateEmptyCommand(FillCommandInfo(method, commandInfo), rootCommand: rootCommand);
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

    private static Command CreateEmptyCommand(CommandInfo commandInfo, bool rootCommand = false)
    {
        var commandName = CommandNameExtensions.GetCommandName(commandInfo.Name);
        var command = rootCommand
            ? new RootCommand(commandName)
            : new Command(commandName);
        command.Description = commandInfo.Description;
        command.TreatUnmatchedTokensAsErrors = commandInfo.StrictMode;

        foreach (var alias in commandInfo.Aliases ?? [])
        {
            command.Aliases.Add(alias);
        }

        return command;
    }
}