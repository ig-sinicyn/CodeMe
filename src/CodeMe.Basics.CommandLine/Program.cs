using System.CommandLine;
using System.Diagnostics;
using System.Reflection;

namespace CodeMe.Basics.CommandLine;

internal class Program
{
    static void Main(string[] args)
    {
        var sw = Stopwatch.StartNew();
        Console.WriteLine("Hello, World!");
        Console.WriteLine(sw.Elapsed);
    }
}

public class CommandLineBuilder(string? appName)
{
    private readonly RootCommand _rootCommand = new RootCommand(appName ?? "");

    public void 

    public void Init()
    {
       

        // 2. Define the first command: "add"
        Argument<string> taskArg = new("task") { Description = "The task description" };
        Option<int> priorityOption = new("--priority", "-p")
        {
            Description = "Task priority (1-5)",
            DefaultValueFactory = _ => 3
        };

        Command addCommand = new("add", "Add a new task")
        {
            taskArg,
            priorityOption
        };

        addCommand.SetAction(
            parseResult =>
            {
                string? task = parseResult.GetValue(taskArg);
                int priority = parseResult.GetValue(priorityOption);
                Console.WriteLine($"Added task: '{task}' with priority {priority}");
            });

        // 3. Define the second command: "delete"
        Option<int> idOption = new("--id")
        {
            Description = "ID of the task to delete",
            Required = true
        };

        Command deleteCommand = new("delete", "Delete an existing task")
        {
            idOption
        };

        deleteCommand.SetAction(
            parseResult =>
            {
                int id = parseResult.GetValue(idOption);
                Console.WriteLine($"Deleted task #{id}");
            });

        // 4. Register all commands on the RootCommand
        rootCommand.Subcommands.Add(addCommand);
        rootCommand.Subcommands.Add(deleteCommand);

        // 5. Parse and invoke
        return rootCommand.Parse(args).Invoke();
    }
}

public static class CommandBuilder
{
    public static Command BuildCommand(CommandInfo? metadata, MethodInfo method)
    {
        var result = new Command(method.Name, metadata?.Description);
        result.Action

    }
}

public class CommandInvoker(MethodInfo method, IReadOnlyCollection<Symbol> args)
{
    public void Handle(ParseResult parseResult)
    {
        var argValues = new List<object>();
        foreach (var arg in args)
        {
            argValues.Add(parseResult.GetValue(arg));
        }
    }
}

public abstract class SymbolBinder
{
    public void Bind(ParseResult parseResult, BindingContext bindingContext);
}

public class BindingContext
{
    public object[] BoundArgs { get; } = [];
}

public abstract class ValueBind
{
    public abstract void FillValue(ref object value);
}

public abstract class BindAccessor
{
    public object Parent { get; }

    public string Name { get; }

    public void SetValue(object? value);
}

public class ArgumentBinder<T>(Argument<T> arg, BindAccessor target) : IBinder
{
    public void Bind(ParseResult parseResult)
    {
        target.SetValue(parseResult.GetValue(arg));
    }
}

public class OptionBinder<T>(Option<T> arg, BindAccessor target): IBinder
{
    public void Bind(ParseResult parseResult)
    {
        target.SetValue(parseResult.GetValue(arg));
    }
}

public delegate void MemberBinder(object? value);

public interface IBinder
{
    public void Bind(ParseResult parseResult);
}

public class CompositeBinder(IReadOnlyCollection<IBinder> binders): IBinder
{
    public void Bind(ParseResult parseResult)
    {
        foreach (var binder in binders)
        {
            binder.Bind(parseResult);
        }
    }
}

public class MemberBinderFactory
{
    public MemberBinder BindToArrayItem(Func<object?[]> arrayAccessor, int index)=>
        x => arrayAccessor()[index] = x;

    public MemberBinder BindToMember(Func<object?> objectAccessor, PropertyInfo property) =>
        x => property.SetValue(objectAccessor(), x);
}