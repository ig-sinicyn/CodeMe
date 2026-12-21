using System.CommandLine;
using System.Reflection;
using CodeMe.Basics.CommandLine.Internals;

namespace CodeMe.Basics.CommandLine;

/// <summary>
/// Builds and configures a command-line application.
/// </summary>
public partial class CommandBuilder(string? appDescription = null)
{
    private readonly List<Func<Command>> _registrations = new();

    /// <summary>
    /// Builds the root command and its registered commands.
    /// </summary>
    public RootCommand Build()
    {
        var commands = _registrations.Select(x => x()).ToList();

        var root = commands.OfType<RootCommand>().SingleOrDefault()
            ?? new RootCommand(appDescription ?? "");
        foreach (var command in commands.Where(x => x != root))
        {
            root.Add(command);
        }

        return root;
    }

    /// <summary>
    /// Maps a method to a command.
    /// </summary>
    public CommandBuilder MapAll(Type type)
    {
        foreach (var commandMethod in CommandFactoryTypeExtensions.GetCommandMethods(type))
        {
            MapCore(commandMethod, properties: null);
        }

        return this;
    }

    /// <summary>
    /// Maps a method to a command.
    /// </summary>
    public CommandBuilder Map(Type type, string method, string? commandName = null, string? description = null) =>
        MapCore(
            CommandFactoryTypeExtensions.GetCommandMethod(type, method),
            new CommandProperties(method, description));

    /// <summary>
    /// Maps a method to the root command.
    /// </summary>
    public CommandBuilder MapRoot(Type type, string method, string? description = null) =>
        MapCore(
            CommandFactoryTypeExtensions.GetCommandMethod(type, method),
            new CommandProperties(method, description),
            isRoot: true);

    private CommandBuilder Map(MethodInfo method, CommandProperties? properties = null) =>
        MapCore(method, properties);

    private CommandBuilder MapRoot(MethodInfo method, CommandProperties? properties = null) =>
        MapCore(method, properties, isRoot: true);

    private CommandBuilder MapCore(Delegate callback, string name, string? description, bool isRoot = false) =>
        MapCore(callback.Method, new CommandProperties(name, description), isRoot, callback);

    private CommandBuilder MapCore(
        MethodInfo method,
        CommandProperties? properties,
        bool isRoot = false,
        Delegate? customInvoke = null)
    {
        _registrations.Add(
            () => CommandFactory.CreateCommand(method, properties, customInvoke: customInvoke, rootCommand: isRoot));
        return this;
    }
}