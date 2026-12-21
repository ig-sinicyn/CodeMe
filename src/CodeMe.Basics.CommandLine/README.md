# CodeMe.Basics.CommandLine

`CodeMe.Basics.CommandLine` provides a typed API for declaring command-line applications on top of `System.CommandLine`. You define commands and parameters in C# methods or delegates, then the library generates the command tree and binds parsed values to method arguments.

## Method-based commands

Methods can be declared as named commands and mapped by type:

```csharp
using CodeMe.Basics.CommandLine;

var root = new CommandBuilder("Manage application users")
    .Map(typeof(MyCommands), nameof(MyCommands.List))
    .MapRoot(typeof(MyCommands), nameof(MyCommands.Start))
    .Build();

await root.Parse(args).InvokeAsync();

public static class MyCommands
{
    [Command("Start the application")]
    public static async Task Start(
        [CommandOption("Host name", DefaultValue = "localhost")] string host,
        [CommandOption("Port number", DefaultValue = 8080)] int port,
        CancellationToken cancellationToken)
    {
        await RunAsync(host, port, cancellationToken);
    }

    public static void List([CommandArgument("Search text")] string? query)
    {
        // list users
    }
}
```

Method names become kebab-case command names. `[Command]` can provide an explicit name, description, aliases, and strict unmatched-token handling:

```csharp
[Command("copy", "Copy a file", Aliases = ["cp"], StrictMode = true)]
public static void Copy(
    [CommandArgument("Source file")] string source,
    [CommandArgument("Destination file")] string destination)
{
}
```

## Delegate-based commands

Use `Map` for named commands or `MapRoot` for a command configured as the root command:

```csharp
using CodeMe.Basics.CommandLine;

var root = new CommandBuilder("User tools")
    .MapRoot(([CommandOption("Output format")] string format) =>
        Console.WriteLine($"format={format}"))
    .Map("greet", ([CommandArgument("Name")] string name) =>
        Console.WriteLine($"Hello, {name}!"))
    .Build();

root.Parse(args).Invoke();
```

## Parameters and models

Use `[CommandArgument]` for positional values and `[CommandOption]` for named values. Parameter names become kebab-case and arrays can accept multiple values.

```csharp
[Command("deploy")]
public static void Deploy(DeployOptions options)
{
}

public record DeployOptions(
    [CommandArgument("Environment")] string Environment,
    [CommandOption("Dry run")] bool? DryRun);
```

The library also supports models with constructor parameters and writable properties. `ParseResult` and `CancellationToken` parameters are supplied by the framework automatically.

Integer return values and `Task<int>` or `ValueTask<int>` callbacks can provide the command exit code.

For more details and additional examples, see the full documentation:

https://github.com/ig-sinicyn/CodeMe/blob/master/docs/Basics/CommandLine/README.md
